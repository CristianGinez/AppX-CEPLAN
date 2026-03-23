using AppX.Data.Repositories;
using AppX.Models;
using AppX.Models.Entities;
using AppX.Models.ViewModels;

namespace AppX.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repo;
    private readonly IEmailService _email;
    private readonly IConfiguration _config;
    private readonly IHttpContextAccessor _http;

    // Constantes HU-TEST
    private const int VentanaCVFMinutos = 15;
    private const int UmbralBloqueo     = 5;   // CVF == 5  → lock
    private const int UmbralAdvertencia = 4;   // CVF == 4  → último aviso
    private const int MinutosBloqueo    = 15;

    public AuthService(IUsuarioRepository repo, IEmailService email,
                       IConfiguration config, IHttpContextAccessor http)
    {
        _repo   = repo;
        _email  = email;
        _config = config;
        _http   = http;
    }

    private string? ObtenerIp() =>
        _http.HttpContext?.Connection.RemoteIpAddress?.ToString();

    private string? ObtenerUserAgent() =>
        _http.HttpContext?.Request.Headers["User-Agent"].ToString();

    // ═══════════════════════════════════════════════════════════════
    // HU-TEST: flujo principal de autenticación
    // ═══════════════════════════════════════════════════════════════

    /// <inheritdoc/>
    public async Task<AuthResult> ValidarCredenciales(
        string tipoDoc, string numeroDoc, string password)
    {
        // ── 1. Auto-expirar locks vencidos ─────────────────────────
        DesbloquearSiExpiro(numeroDoc);

        // ── 2. Verificar bloqueo vigente ───────────────────────────
        var lockActivo = await _repo.GetActiveLockAsync(numeroDoc);
        if (lockActivo != null)
        {
            var restante = lockActivo.FechaDesbloqueo - DateTime.UtcNow;
            return AuthResult.Bloqueada(restante > TimeSpan.Zero ? restante : TimeSpan.Zero);
        }

        // ── 3. Buscar usuario por TipoDoc + NumeroDoc ──────────────
        if (!Enum.TryParse<TipoDocumento>(tipoDoc, ignoreCase: true, out var tipoDocEnum))
            return AuthResult.CredencialesInvalidas();

        var usuario = await _repo.GetByTipoDocAndNumeroDocAsync(tipoDocEnum, numeroDoc);
        if (usuario == null)
            return AuthResult.CredencialesInvalidas();

        // ── 4. Verificar contraseña con BCrypt ─────────────────────
        if (BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
        {
            // ✅ Login exitoso — registrar intento, actualizar acceso y enviar N1
            await _repo.RegistrarLoginAttemptAsync(new LoginAttempt
            {
                NumeroDocumento = numeroDoc,
                FechaIntento    = DateTime.UtcNow,
                Exitoso         = true,
                IpAddress       = ObtenerIp(),
                UserAgent       = ObtenerUserAgent()
            });

            usuario.UltimoAcceso = DateTime.UtcNow;
            await _repo.UpdateAsync(usuario);

            _ = EnviarEmailBienvenida(usuario);

            return AuthResult.Ok(usuario);
        }

        // ── 5. Contraseña incorrecta — registrar intento fallido ───
        await _repo.RegistrarLoginAttemptAsync(new LoginAttempt
        {
            NumeroDocumento = numeroDoc,
            FechaIntento    = DateTime.UtcNow,
            Exitoso         = false,
            IpAddress       = ObtenerIp(),
            UserAgent       = ObtenerUserAgent()
        });

        // ── 6. Contar CVF (incluye el intento recién registrado) ───
        int cvf = ObtenerCVF(numeroDoc);

        // ── 7. CVF == 5 → BLOQUEAR 15 min y enviar email N2 ────────
        if (cvf >= UmbralBloqueo)
        {
            var fechaDesbloqueo = DateTime.UtcNow.AddMinutes(MinutosBloqueo);

            await _repo.AddAccountLockAsync(new AccountLock
            {
                NumeroDocumento = numeroDoc,
                FechaBloqueo    = DateTime.UtcNow,
                FechaDesbloqueo = fechaDesbloqueo,
                Activo          = true
            });

            // Fire-and-forget: no retrasar la respuesta por el email
            _ = EnviarEmailBloqueo(usuario);

            return AuthResult.RecienBloqueadaResult(cvf);
        }

        // ── 8. CVF < 3 o CVF == 4 → error con contador ────────────
        //      (CVF == 3 también entra aquí por no ser 5)
        return AuthResult.Fallido(cvf);
    }

    // ═══════════════════════════════════════════════════════════════
    // ObtenerCVF — sincrónico según spec HU-TEST
    // ═══════════════════════════════════════════════════════════════

    /// <inheritdoc/>
    /// <remarks>
    /// Bloquea el hilo deliberadamente para cumplir la firma sync del HU-TEST.
    /// Seguro desde contextos async de ASP.NET Core (sin SynchronizationContext).
    /// </remarks>
    public int ObtenerCVF(string numeroDoc) =>
        _repo.ContarIntentosFallidosRecientesAsync(numeroDoc, VentanaCVFMinutos)
             .GetAwaiter().GetResult();

    // ═══════════════════════════════════════════════════════════════
    // DesbloquearSiExpiro — sincrónico según spec HU-TEST
    // ═══════════════════════════════════════════════════════════════

    /// <inheritdoc/>
    public bool DesbloquearSiExpiro(string numeroDoc)
    {
        var lockEntry = _repo.GetActiveLockAsync(numeroDoc).GetAwaiter().GetResult();

        if (lockEntry == null)
            return false;                                   // sin lock activo

        if (lockEntry.FechaDesbloqueo > DateTime.UtcNow)
            return false;                                   // lock aún vigente

        // El bloqueo ya expiró → desactivar
        lockEntry.Activo = false;
        _repo.UpdateAccountLockAsync(lockEntry).GetAwaiter().GetResult();
        return true;
    }

    // ═══════════════════════════════════════════════════════════════
    // Emails N1 / N2
    // ═══════════════════════════════════════════════════════════════

    /// <inheritdoc/>
    public Task EnviarEmailBienvenida(Usuario usuario) =>
        _email.EnviarEmailBienvenidaAsync(usuario);

    /// <inheritdoc/>
    public Task EnviarEmailBloqueo(Usuario usuario)
    {
        var fechaDesbloqueo = DateTime.UtcNow.AddMinutes(MinutosBloqueo);
        return _email.EnviarEmailBloqueoAsync(usuario, fechaDesbloqueo);
    }

    // ═══════════════════════════════════════════════════════════════
    // Flujos de registro y recuperación (sin cambios de lógica)
    // ═══════════════════════════════════════════════════════════════

    public async Task<(bool Exito, string Mensaje)> RegisterAsync(RegisterViewModel model)
    {
        if (await _repo.ExisteEmailAsync(model.Email))
            return (false, "El correo electrónico ya está registrado.");

        if (await _repo.ExisteNumeroDocumentoAsync(model.NumeroDocumento))
            return (false, "El número de documento ya está registrado.");

        var token = Guid.NewGuid().ToString("N");

        var usuario = new Usuario
        {
            Nombres           = model.Nombres,
            PrimerApellido    = model.PrimerApellido,
            SegundoApellido   = model.SegundoApellido,
            TipoDocumento     = model.TipoDocumento,
            NumeroDocumento   = model.NumeroDocumento,
            Email             = model.Email.ToLower(),
            PasswordHash      = BCrypt.Net.BCrypt.HashPassword(model.Password),
            TokenConfirmacion = token,
            Estado            = EstadoUsuario.Activo,
            CreadoEn          = DateTime.UtcNow
        };

        await _repo.AddAsync(usuario);
        await _email.EnviarConfirmacionAsync(usuario.Email, usuario.Nombres, token);

        return (true, "Registro exitoso. Revise su correo institucional para confirmar su cuenta.");
    }

    public async Task<(bool Exito, string Mensaje)> ForgotPasswordAsync(string email)
    {
        var usuario = await _repo.GetByEmailAsync(email);

        // Respuesta genérica para no revelar si el email existe
        if (usuario == null || usuario.Estado == EstadoUsuario.Inactivo)
            return (true, "Si el correo está registrado, recibirá un enlace de recuperación.");

        var token = Guid.NewGuid().ToString("N");
        usuario.TokenRecuperacion = token;
        usuario.TokenExpiracion   = DateTime.UtcNow.AddHours(2);
        await _repo.UpdateAsync(usuario);

        await _email.EnviarRecuperacionAsync(usuario.Email, usuario.Nombres, token);

        return (true, "Si el correo está registrado, recibirá un enlace de recuperación.");
    }

    public async Task<(bool Exito, string Mensaje)> ResetPasswordAsync(ResetPasswordViewModel model)
    {
        var usuario = await _repo.GetByTokenRecuperacionAsync(model.Token);

        if (usuario == null || usuario.Email != model.Email.ToLower())
            return (false, "El enlace de recuperación no es válido.");

        if (usuario.TokenExpiracion < DateTime.UtcNow)
            return (false, "El enlace ha expirado. Solicite uno nuevo.");

        usuario.PasswordHash      = BCrypt.Net.BCrypt.HashPassword(model.Password);
        usuario.TokenRecuperacion = null;
        usuario.TokenExpiracion   = null;

        // Al restablecer contraseña, también se desactiva el bloqueo activo si lo hubiera
        var bloqueo = await _repo.GetActiveLockAsync(usuario.NumeroDocumento);
        if (bloqueo != null)
        {
            bloqueo.Activo = false;
            await _repo.UpdateAccountLockAsync(bloqueo);
        }

        await _repo.UpdateAsync(usuario);
        return (true, "Contraseña restablecida exitosamente.");
    }

    public async Task<(bool Exito, string Mensaje)> ConfirmarEmailAsync(string token, string email)
    {
        var usuario = await _repo.GetByTokenConfirmacionAsync(token);

        if (usuario == null || usuario.Email != email.ToLower())
            return (false, "El enlace de confirmación no es válido o ya fue utilizado.");

        usuario.EmailConfirmado   = true;
        usuario.TokenConfirmacion = null;
        await _repo.UpdateAsync(usuario);

        return (true, "Correo confirmado. Ya puede iniciar sesión.");
    }
}
