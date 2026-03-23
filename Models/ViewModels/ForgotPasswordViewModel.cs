using System.ComponentModel.DataAnnotations;

namespace AppX.Models.ViewModels;

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "El correo electrónico es requerido.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    [Display(Name = "Correo Electrónico Institucional")]
    public string Email { get; set; } = string.Empty;
}
