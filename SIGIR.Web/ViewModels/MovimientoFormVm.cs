using System.ComponentModel.DataAnnotations;
using SIGIR.Web.Models;

namespace SIGIR.Web.ViewModels;
public class MovimientoFormVm
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un producto.")]
    public int ProductoId { get; set; }
    public TipoMovimiento Tipo { get; set; } = TipoMovimiento.Entrada;
    [Range(1, 1000000, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int Cantidad { get; set; } = 1;
    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "El precio no puede ser negativo.")]
    public decimal PrecioUnitario { get; set; }
    [StringLength(250)]
    public string? Nota { get; set; }
}
