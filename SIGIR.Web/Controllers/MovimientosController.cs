using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIGIR.Web.Data;
using SIGIR.Web.Models;
using SIGIR.Web.ViewModels;

namespace SIGIR.Web.Controllers;

[Authorize(Roles = "Administrador,Vendedor")]
public class MovimientosController(SigirDbContext db) : Controller
{
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Index()
    {
        var movimientos = await db.Movimientos.AsNoTracking().Include(m => m.Producto)
            .OrderByDescending(m => m.FechaUtc).ThenByDescending(m => m.Id)
            .Take(100).ToListAsync();
        return View(movimientos);
    }

    public async Task<IActionResult> Registrar(int? productoId, TipoMovimiento tipo = TipoMovimiento.Entrada)
    {
        if (!User.IsInRole("Administrador") && tipo != TipoMovimiento.Venta)
            return Forbid();
        await CargarProductos();
        var form = new MovimientoFormVm { ProductoId = productoId ?? 0, Tipo = tipo };
        if (productoId.HasValue)
        {
            var p = await db.Productos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == productoId.Value);
            if (p is not null)
                form.PrecioUnitario = tipo == TipoMovimiento.Venta ? p.PrecioVenta : p.Costo;
        }
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(MovimientoFormVm form)
    {
        // Política obligatoria del servidor: un vendedor no puede registrar entradas.
        if (!User.IsInRole("Administrador") && form.Tipo != TipoMovimiento.Venta)
            return Forbid();
        if (!Enum.IsDefined(form.Tipo))
            ModelState.AddModelError(nameof(form.Tipo), "Tipo de movimiento inválido.");

        var producto = await db.Productos.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == form.ProductoId);
        if (producto is null)
            ModelState.AddModelError(nameof(form.ProductoId), "Seleccioná un producto válido.");
        if (form.Tipo == TipoMovimiento.Venta && form.PrecioUnitario <= 0)
            ModelState.AddModelError(nameof(form.PrecioUnitario), "Indicá un precio de venta mayor que cero.");

        if (!ModelState.IsValid)
        {
            await CargarProductos();
            return View(form);
        }

        // Se actualiza la cantidad por SQL con condición de stock y se registra
        // el movimiento dentro de la MISMA transacción. Evita stock negativo en
        // ventas simultáneas (el acceso se restringe mediante cookie y roles de demostración).
        await using var transaccion = await db.Database.BeginTransactionAsync();
        int actualizados;
        if (form.Tipo == TipoMovimiento.Entrada)
        {
            actualizados = await db.Productos
                .Where(p => p.Id == form.ProductoId && p.Cantidad <= 1000000 - form.Cantidad)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Cantidad, p => p.Cantidad + form.Cantidad));
        }
        else
        {
            actualizados = await db.Productos
                .Where(p => p.Id == form.ProductoId && p.Cantidad >= form.Cantidad)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Cantidad, p => p.Cantidad - form.Cantidad));
        }

        if (actualizados != 1)
        {
            await transaccion.RollbackAsync();
            ModelState.AddModelError(nameof(form.Cantidad),
                "No se pudo actualizar el stock: comprobá la cantidad disponible y volvé a intentar.");
            await CargarProductos();
            return View(form);
        }

        db.Movimientos.Add(new Movimiento
        {
            ProductoId = form.ProductoId,
            Tipo = form.Tipo,
            Cantidad = form.Cantidad,
            PrecioUnitario = form.PrecioUnitario,
            Nota = form.Nota?.Trim(),
            FechaUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        await transaccion.CommitAsync();

        var stockActual = await db.Productos.AsNoTracking()
            .Where(p => p.Id == form.ProductoId)
            .Select(p => p.Cantidad).SingleAsync();
        TempData["Ok"] = $"{(form.Tipo == TipoMovimiento.Venta ? "Venta" : "Entrada")} registrada. Nuevo stock: {stockActual}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarProductos()
    {
        var productos = await db.Productos.AsNoTracking().OrderBy(p => p.Nombre).ToListAsync();
        ViewBag.Productos = new SelectList(productos.Select(p => new
        {
            p.Id, Texto = $"{p.Codigo} · {p.Nombre} · Stock: {p.Cantidad}"
        }), "Id", "Texto");
    }
}
