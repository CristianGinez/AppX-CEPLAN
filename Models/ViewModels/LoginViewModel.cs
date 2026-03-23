using System.ComponentModel.DataAnnotations;
using AppX.Models.Entities;

namespace AppX.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Seleccione el tipo de documento.")]
    [Display(Name = "Tipo de Documento")]
    public string TipoDocumento { get; set; } = "DNI";

    [Required(ErrorMessage = "Ingrese su número de documento.")]
    [MaxLength(20)]
    [Display(Name = "Número de Documento")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese su contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Recordarme")]
    public bool RecordarMe { get; set; }
}
