using SIGIR.Web.Models;
namespace SIGIR.Web.ViewModels;
public class InicioVm
{
    public int TiposDeRepuestos { get; set; }
    public int UnidadesEnStock { get; set; }
    public int ProductosStockBajo { get; set; }
    public int MovimientosRegistrados { get; set; }
    public decimal ValorPotencialVenta { get; set; }
    public decimal GananciaBrutaEstimada { get; set; }
    public decimal VentasRegistradas { get; set; }
    public List<Movimiento> UltimosMovimientos { get; set; } = new();
    public List<TopVentaVm> MasVendidos { get; set; } = new();
}
public class TopVentaVm
{
    public string Nombre { get; set; } = "";
    public string Codigo { get; set; } = "";
    public int Unidades { get; set; }
}
