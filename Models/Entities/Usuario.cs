using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppX.Models.Entities;

public class Usuario
{
    public int Id { get; set; }

    // ── Datos personales ──────────────────────────────────────────
    [Required, MaxLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string PrimerApellido { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? SegundoApellido { get; set; }

    public TipoDocumento TipoDocumento { get; set; } = TipoDocumento.DNI;

    [Required, MaxLength(20)]
    public string NumeroDocumento { get; set; } = string.Empty;

    public DateTime? FechaNacimiento { get; set; }

    public Sexo? Sexo { get; set; }

    // ── Contacto ──────────────────────────────────────────────────
    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(150), EmailAddress]
    public string? EmailSecundario { get; set; }

    [MaxLength(20)]
    public string? Telefono { get; set; }

    [MaxLength(20)]
    public string? TelefonoSecundario { get; set; }

    // ── Autenticación ─────────────────────────────────────────────
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public string? TokenRecuperacion { get; set; }
    public DateTime? TokenExpiracion { get; set; }
    public string? TokenConfirmacion { get; set; }
    public bool EmailConfirmado { get; set; } = false;

    // ── Laboral ───────────────────────────────────────────────────
    [Required, MaxLength(100)]
    public string Rol { get; set; } = "Usuario";

    public EstadoUsuario Estado { get; set; } = EstadoUsuario.Activo;

    public int EntidadId { get; set; }

    [ForeignKey(nameof(EntidadId))]
    public Entidad? Entidad { get; set; }

    public DateTime? FechaContratacion { get; set; }

    public TipoContratacion? TipoContratacion { get; set; }

    // ── PIDE / Validación ─────────────────────────────────────────
    /// <summary>Indica si el documento fue validado contra RENIEC/PIDE</summary>
    public bool ValidadoPide { get; set; } = false;

    // ── Auditoría ─────────────────────────────────────────────────
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    public DateTime? UltimoAcceso { get; set; }
    public string? FotoUrl { get; set; }
}
