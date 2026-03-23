using AppX.Models;
using AppX.Models.Entities;
using AppX.Models.ViewModels;

namespace AppX.Services;

public interface IAuthService
{
    // ── HU-TEST: autenticación principal ──────────────────────────

    /// <summary>
    /// Valida credenciales siguiendo la lógica HU-TEST:
    /// bloqueo → usuario → BCrypt → CVF → AccountLock.
    /// </summary>
    Task<AuthResult> ValidarCredenciales(string tipoDoc, string numeroDoc, string password);

    /// <summary>
    /// Cuenta los LoginAttempts fallidos del número de documento
    /// en los últimos 15 minutos (ventana CVF).
    /// </summary>
    int ObtenerCVF(string numeroDoc);

    /// <summary>Email N1: bienvenida / acceso exitoso.</summary>
    Task EnviarEmailBienvenida(Usuario usuario);

    /// <summary>Email N2: cuenta bloqueada con hora de desbloqueo.</summary>
    Task EnviarEmailBloqueo(Usuario usuario);

    /// <summary>
    /// Verifica si el AccountLock activo ya expiró y lo desactiva.
    /// Devuelve true si se desactivó un lock, false si no había ninguno expirado.
    /// </summary>
    bool DesbloquearSiExpiro(string numeroDoc);

    // ── Flujos de registro y recuperación ─────────────────────────
    Task<(bool Exito, string Mensaje)> RegisterAsync(RegisterViewModel model);
    Task<(bool Exito, string Mensaje)> ForgotPasswordAsync(string email);
    Task<(bool Exito, string Mensaje)> ResetPasswordAsync(ResetPasswordViewModel model);
    Task<(bool Exito, string Mensaje)> ConfirmarEmailAsync(string token, string email);
}
