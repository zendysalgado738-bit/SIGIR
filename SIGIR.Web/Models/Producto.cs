using System.ComponentModel.DataAnnotations;

namespace SIGIR.Web.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingresá un código.")]
    [StringLength(40)]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Ingresá el nombre del repuesto.")]
    [StringLength(120)]
    [Display(Name = "Repuesto")]
    public string Nombre { get; set; } = "";

    [Required]
    [StringLength(60)]
    [Display(Name = "Categoría")]
    public string Categoria { get; set; } = "";

    [Required]
    [StringLength(60)]
    public string Marca { get; set; } = "";

    [Required]
    [StringLength(80)]
    public string Modelo { get; set; } = "";

    [Range(1950, 2100)]
    [Display(Name = "Año inicial")]
    public int AnioDesde { get; set; } = 2011;

    [Range(1950, 2100)]
    [Display(Name = "Año final")]
    public int AnioHasta { get; set; } = 2015;

    [Range(typeof(decimal), "0", "999999999")]
    [Display(Name = "Costo unitario (L)")]
    public decimal Costo { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    [Display(Name = "Precio de venta (L)")]
    public decimal PrecioVenta { get; set; }

    [Range(0, 1000000)]
    [Display(Name = "Cantidad inicial")]
    public int Cantidad { get; set; }

    public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}
