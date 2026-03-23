using System.ComponentModel.DataAnnotations;

namespace AppX.Models.Entities;

/// <summary>
/// Registro de bloqueos de cuenta por exceso de intentos fallidos.
/// </summary>
public class AccountLock
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string NumeroDocumento { get; set; } = string.Empty;

    public DateTime FechaBloqueo { get; set; } = DateTime.UtcNow;

    public DateTime FechaDesbloqueo { get; set; }

    /// <summary>True si el bloqueo sigue vigente.</summary>
    public bool Activo { get; set; } = true;
}
