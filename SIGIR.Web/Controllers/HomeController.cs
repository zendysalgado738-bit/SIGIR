using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SIGIR.Web.Data;
using SIGIR.Web.Models;
using SIGIR.Web.ViewModels;

namespace SIGIR.Web.Controllers;

public class HomeController(SigirDbContext db) : Controller
{
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Index()
    {
        var productos = await db.Productos.AsNoTracking().ToListAsync();
        var movimientos = await db.Movimientos.AsNoTracking()
            .Include(m => m.Producto).ToListAsync();
        var ventas = movimientos.Where(m => m.Tipo == TipoMovimiento.Venta).ToList();
        var ultimos = movimientos.OrderByDescending(m => m.FechaUtc)
            .ThenByDescending(m => m.Id).Take(8).ToList();
        var masVendidos = ventas.GroupBy(m => m.ProductoId)
            .Select(g => new TopVentaVm
            {
                Codigo = g.First().Producto.Codigo,
                Nombre = g.First().Producto.Nombre,
                Unidades = g.Sum(m => m.Cantidad)
            })
            .OrderByDescending(x => x.Unidades).Take(5).ToList();
        return View(new InicioVm
        {
            TiposDeRepuestos = productos.Count,
            UnidadesEnStock = productos.Sum(p => p.Cantidad),
            ProductosStockBajo = productos.Count(p => p.Cantidad <= 2),
            MovimientosRegistrados = movimientos.Count,
            ValorPotencialVenta = productos.Sum(p => p.Cantidad * p.PrecioVenta),
            GananciaBrutaEstimada = productos.Sum(p => p.Cantidad * p.PrecioVenta) - CalcularCostoInventario(productos, movimientos),
            VentasRegistradas = ventas.Sum(m => m.Cantidad * m.PrecioUnitario),
            UltimosMovimientos = ultimos,
            MasVendidos = masVendidos
        });
    }
    // Calcula el valor del inventario con costo promedio móvil por producto.
    // Las entradas incorporan su costo de compra; las ventas descuentan unidades
    // al costo promedio vigente, NO al precio de venta.
    private static decimal CalcularCostoInventario(
        IEnumerable<Producto> productos, IEnumerable<Movimiento> movimientos)
    {
        var porProducto = movimientos.ToLookup(m => m.ProductoId);
        decimal costoTotal = 0m;

        foreach (var producto in productos)
        {
            int unidades = 0;
            decimal valorAcumulado = 0m;

            foreach (var movimiento in porProducto[producto.Id]
                .OrderBy(m => m.FechaUtc).ThenBy(m => m.Id))
            {
                if (movimiento.Tipo == TipoMovimiento.Entrada)
                {
                    unidades += movimiento.Cantidad;
                    valorAcumulado += movimiento.Cantidad * movimiento.PrecioUnitario;
                }
                else if (movimiento.Tipo == TipoMovimiento.Venta && unidades > 0)
                {
                    // La venta retira existencias al costo promedio anterior.
                    var retiradas = Math.Min(movimiento.Cantidad, unidades);
                    var costoPromedio = valorAcumulado / unidades;
                    valorAcumulado -= retiradas * costoPromedio;
                    unidades -= retiradas;

                    if (unidades == 0)
                        valorAcumulado = 0m;
                }
            }

            // Producto.Cantidad es el stock real guardado en la BD.
            // Si no hay movimientos previos, usar el costo de la ficha.
            decimal costoUnitario = unidades > 0
                ? valorAcumulado / unidades
                : producto.Costo;
            costoTotal += producto.Cantidad * costoUnitario;
        }

        return costoTotal;
    }

    public IActionResult Error() => View();
}
