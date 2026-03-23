using System.ComponentModel.DataAnnotations;

namespace AppX.Models.Entities;

/// <summary>
/// Auditoría de sesiones activas (inicio / cierre).
/// </summary>
public class SesionLog
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    [MaxLength(45)]
    public string? IpAddress { get; set; }

    [MaxLength(500)]
    public string? UserAgent { get; set; }

    public DateTime FechaInicio { get; set; } = DateTime.UtcNow;
    public DateTime? FechaCierre { get; set; }
    public bool Exitoso { get; set; }

    [MaxLength(200)]
    public string? Observacion { get; set; }
}
