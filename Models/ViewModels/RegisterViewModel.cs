using System.ComponentModel.DataAnnotations;
using AppX.Models.Entities;

namespace AppX.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Los nombres son requeridos.")]
    [MaxLength(100)]
    [Display(Name = "Nombres")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "El primer apellido es requerido.")]
    [MaxLength(100)]
    [Display(Name = "Primer Apellido")]
    public string PrimerApellido { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Segundo Apellido")]
    public string? SegundoApellido { get; set; }

    [Required(ErrorMessage = "El tipo de documento es requerido.")]
    [Display(Name = "Tipo de Documento")]
    public TipoDocumento TipoDocumento { get; set; } = TipoDocumento.DNI;

    [Required(ErrorMessage = "El número de documento es requerido.")]
    [MaxLength(20)]
    [Display(Name = "Número de Documento")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo institucional es requerido.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [Display(Name = "Correo Institucional")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es requerida.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme su contraseña.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar Contraseña")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
