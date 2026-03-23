using AppX.Models.Entities;

namespace AppX.Models;

/// <summary>
/// DTO que devuelve ValidarCredenciales con el resultado
/// completo de un intento de autenticación (HU-TEST).
/// </summary>
public class AuthResult
{
    // ── Resultado principal ────────────────────────────────────────
    /// <summary>True cuando las credenciales son válidas y la sesión puede iniciarse.</summary>
    public bool Exitoso { get; init; }

    // ── Estados de bloqueo ─────────────────────────────────────────
    /// <summary>
    /// True cuando existe un AccountLock vigente ANTES del intento.
    /// El usuario debe esperar TiempoRestante.
    /// </summary>
    public bool EstaBloqueada { get; init; }

    /// <summary>
    /// True cuando este intento específico provocó el quinto fallo
    /// y se acaba de crear un AccountLock nuevo.
    /// </summary>
    public bool RecienBloqueada { get; init; }

    // ── Contador de fallos ─────────────────────────────────────────
    /// <summary>
    /// Cantidad de fallos consecutivos (últimos 15 min).
    /// Útil para mostrar advertencias progresivas en la UI.
    /// </summary>
    public int CVF { get; init; }

    // ── Datos auxiliares ───────────────────────────────────────────
    public string Mensaje { get; init; } = string.Empty;

    /// <summary>Populated on Exitoso = true.</summary>
    public Usuario? Usuario { get; init; }

    /// <summary>Populated on EstaBloqueada = true.</summary>
    public TimeSpan TiempoRestante { get; init; }

    // ── Factories ─────────────────────────────────────────────────
    public static AuthResult Bloqueada(TimeSpan restante) => new()
    {
        EstaBloqueada  = true,
        TiempoRestante = restante,
        Mensaje        = $"Cuenta bloqueada. Intente nuevamente en {(int)restante.TotalMinutes + 1} minuto(s)."
    };

    public static AuthResult RecienBloqueadaResult(int cvf) => new()
    {
        RecienBloqueada = true,
        CVF             = cvf,
        Mensaje         = "Su cuenta ha sido bloqueada por 15 minutos por múltiples intentos fallidos."
    };

    public static AuthResult Fallido(int cvf) => new()
    {
        Exitoso = false,
        CVF     = cvf,
        Mensaje = cvf == 4
            ? "Credenciales incorrectas. Este es su último intento antes del bloqueo."
            : $"Credenciales incorrectas. Intento fallido {cvf} de 5."
    };

    public static AuthResult Ok(Usuario usuario) => new()
    {
        Exitoso  = true,
        Usuario  = usuario,
        Mensaje  = "Acceso correcto."
    };

    public static AuthResult CredencialesInvalidas() => new()
    {
        Exitoso = false,
        Mensaje = "Credenciales incorrectas."
    };
}
