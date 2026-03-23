using AppX.Models.Entities;

namespace AppX.Services;

public interface IEmailService
{
    /// <summary>N1 — Notificación de acceso exitoso (bienvenida).</summary>
    Task EnviarEmailBienvenidaAsync(Usuario usuario);

    /// <summary>N2 — Notificación de cuenta bloqueada con hora de desbloqueo.</summary>
    Task EnviarEmailBloqueoAsync(Usuario usuario, DateTime fechaDesbloqueo);

    /// <summary>Confirmación de registro (activación de cuenta).</summary>
    Task EnviarConfirmacionAsync(string email, string nombre, string token);

    /// <summary>Enlace de recuperación de contraseña (expira en 2h).</summary>
    Task EnviarRecuperacionAsync(string email, string nombre, string token);
}
