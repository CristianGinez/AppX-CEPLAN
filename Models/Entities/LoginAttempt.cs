using System.ComponentModel.DataAnnotations;

namespace AppX.Models.Entities;

/// <summary>
/// Registro de cada intento de autenticación (exitoso o fallido).
/// Usa NumeroDocumento en lugar de FK para capturar intentos con documentos inexistentes.
/// </summary>
public class LoginAttempt
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string NumeroDocumento { get; set; } = string.Empty;

    public DateTime FechaIntento { get; set; } = DateTime.UtcNow;

    public bool Exitoso { get; set; }

    [MaxLength(45)]
    public string? IpAddress { get; set; }

    [MaxLength(500)]
    public string? UserAgent { get; set; }
}
