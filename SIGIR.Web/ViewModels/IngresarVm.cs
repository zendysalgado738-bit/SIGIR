using System.ComponentModel.DataAnnotations;
namespace SIGIR.Web.ViewModels;
public class IngresarVm
{
    [Required(ErrorMessage = "Ingresá tu usuario.")]
    public string Usuario { get; set; } = "";
    [Required(ErrorMessage = "Ingresá tu contraseña.")]
    [DataType(DataType.Password)]
    public string Clave { get; set; } = "";
}
