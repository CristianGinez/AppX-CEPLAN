using System.ComponentModel.DataAnnotations;
using AppX.Models.Entities;

namespace AppX.Models.ViewModels;

public class ProfileViewModel
{
    public int Id { get; set; }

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

    [Display(Name = "Tipo de Documento")]
    public TipoDocumento TipoDocumento { get; set; }

    [Display(Name = "Número de Documento")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Display(Name = "Correo Electrónico")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(150), EmailAddress]
    [Display(Name = "Correo Secundario")]
    public string? EmailSecundario { get; set; }

    [MaxLength(20)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [MaxLength(20)]
    [Display(Name = "Teléfono Secundario")]
    public string? TelefonoSecundario { get; set; }

    [Display(Name = "Fecha de Nacimiento")]
    public DateTime? FechaNacimiento { get; set; }

    [Display(Name = "Sexo")]
    public Sexo? Sexo { get; set; }

    [Display(Name = "Foto de Perfil")]
    public IFormFile? Foto { get; set; }

    public string? FotoUrl { get; set; }
    public string Rol { get; set; } = string.Empty;
    public EstadoUsuario Estado { get; set; }
    public string? Entidad { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime? UltimoAcceso { get; set; }
    public bool ValidadoPide { get; set; }
    public TipoContratacion? TipoContratacion { get; set; }
    public DateTime? FechaContratacion { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "La contraseña actual es requerida.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña Actual")]
    public string PasswordActual { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva contraseña es requerida.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva Contraseña")]
    public string NuevaPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme su contraseña.")]
    [DataType(DataType.Password)]
    [Compare("NuevaPassword", ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar Nueva Contraseña")]
    public string ConfirmarPassword { get; set; } = string.Empty;
}
