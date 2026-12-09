using System.ComponentModel.DataAnnotations;

namespace SIGIR.Web.Models;

public enum TipoMovimiento { Entrada = 1, Venta = 2 }

public class Movimiento
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public TipoMovimiento Tipo { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public DateTime FechaUtc { get; set; } = DateTime.UtcNow;
    [StringLength(250)]
    public string? Nota { get; set; }
}
