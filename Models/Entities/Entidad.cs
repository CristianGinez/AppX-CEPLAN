using System.ComponentModel.DataAnnotations;

namespace AppX.Models.Entities;

public class Entidad
{
    public int Id { get; set; }

    /// <summary>Código SIAF de la entidad (ej: "011")</summary>
    [Required, MaxLength(10)]
    public string Codigo { get; set; } = string.Empty;

    /// <summary>Nombre oficial (ej: "Ministerio de Salud")</summary>
    [Required, MaxLength(200)]
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
