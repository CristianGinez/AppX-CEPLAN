using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using AppX.Models.Entities;

namespace AppX.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    // =========================================================
    // Infraestructura SMTP
    // =========================================================

    private async Task EnviarAsync(string dest, string nombre, string asunto, string html)
    {
        var s = _config.GetSection("EmailSettings");
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress("Sistema AppX - CEPLAN/PCM", s["FromEmail"] ?? ""));
        msg.To.Add(new MailboxAddress(nombre, dest));
        msg.Subject = asunto;
        msg.Body = new BodyBuilder { HtmlBody = html }.ToMessageBody();

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(s["Host"], int.Parse(s["Port"] ?? "587"), SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(s["Username"], s["Password"]);
            await client.SendAsync(msg);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar email '{Asunto}' a {Dest}", asunto, dest);
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }

    // =========================================================
    // Cabecera y pie comunes
    // =========================================================

    private static string Cabecera(string bgColor, string titulo, string subtitulo) =>
        "<table width='100%' cellpadding='0' cellspacing='0'>" +
        "<tr><td align='center' style='padding:30px 10px'>" +
        "<table width='600' cellpadding='0' cellspacing='0' " +
        "style='background:#fff;border-radius:8px;overflow:hidden;box-shadow:0 2px 12px rgba(0,0,0,.1)'>" +
        "<tr><td style='background:" + bgColor + ";padding:24px 32px'>" +
        "<p style='color:#fff;font-size:18px;font-weight:bold;margin:0'>" + titulo + "</p>" +
        "<p style='color:#dde;font-size:12px;margin:4px 0 0'>" + subtitulo + "</p>" +
        "</td></tr>" +
        "<tr><td style='background:#c8a415;height:4px'></td></tr>";

    private static string Pie(int anio) =>
        "<tr><td style='background:#f5f5f5;padding:14px 32px;border-top:1px solid #e0e0e0'>" +
        "<p style='color:#999;font-size:11px;margin:0;text-align:center'>" +
        "&copy; " + anio + " CEPLAN / PCM &mdash; Gobierno del Peru | Sistema AppX | Correo automatico." +
        "</p></td></tr>" +
        "</table></td></tr></table>";

    // =========================================================
    // N1 - Bienvenida / acceso exitoso
    // =========================================================

    public Task EnviarEmailBienvenidaAsync(Usuario usuario)
    {
        var nombre   = usuario.Nombres + " " + usuario.PrimerApellido;
        var fecha    = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        var entidad  = usuario.Entidad?.Nombre ?? "---";
        var numDoc   = usuario.NumeroDocumento;

        var cuerpo =
            "<!DOCTYPE html><html lang='es'><body style='margin:0;padding:0;" +
            "background:#f0f2f5;font-family:Arial,sans-serif'>" +
            Cabecera("#003366", "CEPLAN / PCM", "Centro Nacional de Planeamiento Estrategico") +
            "<tr><td style='padding:32px'>" +
            "<p style='color:#003366;font-size:20px;font-weight:bold;margin:0 0 16px'>Acceso exitoso</p>" +
            "<p style='color:#444;font-size:14px;line-height:1.6;margin:0 0 12px'>Estimado(a) <strong>" + nombre + "</strong>,</p>" +
            "<p style='color:#444;font-size:14px;line-height:1.6;margin:0 0 24px'>" +
            "Se ha registrado un acceso a su cuenta institucional en el sistema AppX.</p>" +
            "<table width='100%' cellpadding='0' cellspacing='0' " +
            "style='background:#f4f7fb;border-left:4px solid #003366;border-radius:4px;margin-bottom:24px'>" +
            "<tr><td style='padding:16px 20px'>" +
            "<p style='margin:0 0 6px;font-size:12px;color:#888'>Detalles del acceso</p>" +
            "<p style='margin:0;font-size:14px;color:#222'>" +
            "<strong>Fecha y hora:</strong> " + fecha + "<br>" +
            "<strong>Usuario:</strong> " + numDoc + "<br>" +
            "<strong>Entidad:</strong> " + entidad +
            "</p></td></tr></table>" +
            "<p style='color:#666;font-size:12px;line-height:1.5;margin:0'>" +
            "Si usted no realizo este acceso, cambie su contrasena de inmediato.</p>" +
            "</td></tr>" +
            Pie(DateTime.Now.Year) +
            "</body></html>";

        return EnviarAsync(usuario.Email, nombre, "[AppX] Acceso exitoso a su cuenta", cuerpo);
    }

    // =========================================================
    // N2 - Cuenta bloqueada con hora de desbloqueo
    // =========================================================

    public Task EnviarEmailBloqueoAsync(Usuario usuario, DateTime fechaDesbloqueo)
    {
        var nombre   = usuario.Nombres + " " + usuario.PrimerApellido;
        var horaDesbloq = fechaDesbloqueo.ToLocalTime().ToString("HH:mm");
        var fechaDesbloq = fechaDesbloqueo.ToLocalTime().ToString("dd/MM/yyyy HH:mm");

        var cuerpo =
            "<!DOCTYPE html><html lang='es'><body style='margin:0;padding:0;" +
            "background:#f0f2f5;font-family:Arial,sans-serif'>" +
            Cabecera("#c0392b", "CEPLAN / PCM - Alerta de Seguridad", "Centro Nacional de Planeamiento Estrategico") +
            "<tr><td style='padding:32px'>" +
            "<p style='color:#c0392b;font-size:20px;font-weight:bold;margin:0 0 16px'>" +
            "Cuenta bloqueada temporalmente</p>" +
            "<p style='color:#444;font-size:14px;line-height:1.6;margin:0 0 12px'>" +
            "Estimado(a) <strong>" + nombre + "</strong>,</p>" +
            "<p style='color:#444;font-size:14px;line-height:1.6;margin:0 0 24px'>" +
            "Su cuenta ha sido <strong>bloqueada temporalmente</strong> por multiples intentos fallidos.</p>" +

            // Caja con hora de desbloqueo
            "<table width='100%' cellpadding='0' cellspacing='0' " +
            "style='background:#fff5f5;border:1px solid #f5c6cb;border-radius:6px;margin-bottom:24px'>" +
            "<tr><td style='padding:20px;text-align:center'>" +
            "<p style='margin:0 0 8px;font-size:12px;color:#c0392b;font-weight:bold'>Podra acceder nuevamente a las</p>" +
            "<p style='margin:0;font-size:42px;font-weight:bold;color:#c0392b;letter-spacing:3px'>" + horaDesbloq + "</p>" +
            "<p style='margin:6px 0 0;font-size:12px;color:#888'>" + fechaDesbloq + "</p>" +
            "</td></tr></table>" +

            "<p style='color:#444;font-size:14px;line-height:1.6;margin:0 0 16px'>" +
            "Tambien puede recuperar el acceso usando la opcion <strong>Olvide mi contrasena</strong>.</p>" +

            "<p style='color:#c0392b;font-size:12px;line-height:1.5;margin:0;" +
            "background:#fff5f5;border-left:3px solid #c0392b;padding:12px 16px;border-radius:0 4px 4px 0'>" +
            "Si usted no realizo estos intentos, cambie su contrasena de inmediato.</p>" +
            "</td></tr>" +
            Pie(DateTime.Now.Year) +
            "</body></html>";

        return EnviarAsync(usuario.Email, nombre, "[AppX] Su cuenta ha sido bloqueada - CEPLAN", cuerpo);
    }

    // =========================================================
    // Confirmacion de registro
    // =========================================================

    public Task EnviarConfirmacionAsync(string email, string nombre, string token)
    {
        var url = "/Account/ConfirmarEmail?token=" + token + "&email=" + Uri.EscapeDataString(email);

        var cuerpo =
            "<!DOCTYPE html><html lang='es'><body style='margin:0;padding:0;" +
            "background:#f0f2f5;font-family:Arial,sans-serif'>" +
            Cabecera("#003366", "CEPLAN / PCM - AppX", "Centro Nacional de Planeamiento Estrategico") +
            "<tr><td style='padding:32px;text-align:center'>" +
            "<p style='color:#003366;font-size:20px;font-weight:bold;margin:0 0 16px'>Confirme su cuenta</p>" +
            "<p style='color:#444;font-size:14px;line-height:1.6;margin:0 0 28px'>" +
            "Estimado(a) <strong>" + nombre + "</strong>, haga clic para activar su cuenta.</p>" +
            "<a href='" + url + "' style='display:inline-block;background:#003366;color:#fff;" +
            "padding:14px 36px;border-radius:6px;text-decoration:none;font-weight:bold;font-size:15px'>" +
            "Confirmar mi cuenta</a>" +
            "<p style='color:#999;font-size:11px;margin:24px 0 0'>" +
            "Este enlace expira en 24 horas.</p>" +
            "</td></tr>" +
            Pie(DateTime.Now.Year) +
            "</body></html>";

        return EnviarAsync(email, nombre, "[AppX] Confirme su cuenta institucional", cuerpo);
    }

    // =========================================================
    // Recuperacion de contrasena
    // =========================================================

    public Task EnviarRecuperacionAsync(string email, string nombre, string token)
    {
        var url = "/Account/ResetPassword?token=" + token + "&email=" + Uri.EscapeDataString(email);

        var cuerpo =
            "<!DOCTYPE html><html lang='es'><body style='margin:0;padding:0;" +
            "background:#f0f2f5;font-family:Arial,sans-serif'>" +
            Cabecera("#003366", "CEPLAN / PCM - AppX", "Centro Nacional de Planeamiento Estrategico") +
            "<tr><td style='padding:32px;text-align:center'>" +
            "<p style='color:#003366;font-size:20px;font-weight:bold;margin:0 0 16px'>Restablecer contrasena</p>" +
            "<p style='color:#444;font-size:14px;line-height:1.6;margin:0 0 8px'>" +
            "Estimado(a) <strong>" + nombre + "</strong>, haga clic para crear una nueva contrasena.</p>" +
            "<p style='color:#888;font-size:12px;margin:0 0 28px'>Este enlace expira en 2 horas.</p>" +
            "<a href='" + url + "' style='display:inline-block;background:#c0392b;color:#fff;" +
            "padding:14px 36px;border-radius:6px;text-decoration:none;font-weight:bold;font-size:15px'>" +
            "Restablecer contrasena</a>" +
            "<p style='color:#999;font-size:11px;margin:24px 0 0'>" +
            "Si no solicito este cambio, ignore este mensaje.</p>" +
            "</td></tr>" +
            Pie(DateTime.Now.Year) +
            "</body></html>";

        return EnviarAsync(email, nombre, "[AppX] Recuperacion de contrasena", cuerpo);
    }
}
