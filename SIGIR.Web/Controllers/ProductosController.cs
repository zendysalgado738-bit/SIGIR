using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SIGIR.Web.Data;
using SIGIR.Web.Models;

namespace SIGIR.Web.Controllers;

[Authorize(Roles = "Administrador,Vendedor")]
public class ProductosController(SigirDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? buscar)
    {
        var consulta = db.Productos.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var q = buscar.Trim();
            consulta = consulta.Where(p => p.Codigo.Contains(q) || p.Nombre.Contains(q)
                || p.Marca.Contains(q) || p.Modelo.Contains(q));
        }
        ViewBag.Buscar = buscar;
        return View(await consulta.OrderBy(p => p.Nombre).ToListAsync());
    }

    [Authorize(Roles = "Administrador")]
    public IActionResult Crear() => View(new Producto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Crear(Producto producto)
    {
        ValidarAnios(producto);
        producto.Codigo = (producto.Codigo ?? "").Trim().ToUpperInvariant();
        if (await db.Productos.AnyAsync(p => p.Codigo == producto.Codigo))
            ModelState.AddModelError(nameof(producto.Codigo), "Ese código ya existe.");
        if (!ModelState.IsValid) return View(producto);

        db.Productos.Add(producto);
        if (producto.Cantidad > 0)
        {
            db.Movimientos.Add(new Movimiento
            {
                Producto = producto, Tipo = TipoMovimiento.Entrada,
                Cantidad = producto.Cantidad, PrecioUnitario = producto.Costo,
                Nota = "Registro inicial"
            });
        }
        await db.SaveChangesAsync();
        TempData["Ok"] = "Repuesto registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(int id)
    {
        var producto = await db.Productos.FindAsync(id);
        return producto is null ? NotFound() : View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(int id, Producto datos)
    {
        if (id != datos.Id) return BadRequest();
        var original = await db.Productos.FindAsync(id);
        if (original is null) return NotFound();
        ValidarAnios(datos);
        datos.Codigo = (datos.Codigo ?? "").Trim().ToUpperInvariant();
        if (await db.Productos.AnyAsync(p => p.Id != id && p.Codigo == datos.Codigo))
            ModelState.AddModelError(nameof(datos.Codigo), "Ese código ya existe.");
        // La cantidad NO se modifica en esta pantalla: se modifica solo por movimientos.
        if (!ModelState.IsValid)
        {
            datos.Cantidad = original.Cantidad;
            return View(datos);
        }
        original.Codigo = datos.Codigo;
        original.Nombre = datos.Nombre;
        original.Categoria = datos.Categoria;
        original.Marca = datos.Marca;
        original.Modelo = datos.Modelo;
        original.AnioDesde = datos.AnioDesde;
        original.AnioHasta = datos.AnioHasta;
        original.Costo = datos.Costo;
        original.PrecioVenta = datos.PrecioVenta;
        await db.SaveChangesAsync();
        TempData["Ok"] = "Datos actualizados. Las existencias no cambiaron.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidarAnios(Producto p)
    {
        if (p.AnioHasta < p.AnioDesde)
            ModelState.AddModelError(nameof(p.AnioHasta), "El año final debe ser igual o posterior al inicial.");
    }
}
