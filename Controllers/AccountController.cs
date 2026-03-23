using Microsoft.AspNetCore.Mvc;
using AppX.Models.ViewModels;
using AppX.Services;
using AppX.Data.Repositories;
using AppX.Filters;

namespace AppX.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _auth;
    private readonly IConfiguration _config;
    private readonly IUsuarioRepository _repo;

    private const string SESSION_USUARIO_ID   = "UsuarioId";
    private const string SESSION_NOMBRE       = "UsuarioNombre";
    private const string SESSION_EMAIL        = "UsuarioEmail";
    private const string SESSION_ROL          = "UsuarioRol";
    private const string SESSION_DOCUMENTO    = "UsuarioDocumento";
    private const string SESSION_LAST_ACTIVITY= "LastActivity";
    private const string SESSION_BLOQUEO_HASTA= "BloqueoHasta";

    public AccountController(IAuthService auth, IConfiguration config, IUsuarioRepository repo)
    {
        _auth   = auth;
        _config = config;
        _repo   = repo;
    }

    // ─────────────────────────────────────────────────────────────
    // GET /Account/Login
    // ─────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        // Si ya hay sesión activa, ir directo al perfil
        if (HttpContext.Session.GetInt32(SESSION_USUARIO_ID) != null)
            return RedirectToAction("Index", "Profile");

        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    // ─────────────────────────────────────────────────────────────
    // POST /Account/Login
    // ─────────────────────────────────────────────────────────────
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _auth.ValidarCredenciales(
            model.TipoDocumento,
            model.NumeroDocumento,
            model.Password);

        // ── Cuenta ya estaba bloqueada (bloqueo previo vigente) ───
        if (result.EstaBloqueada)
        {
            var desbloqueo = DateTime.UtcNow.Add(result.TiempoRestante);
            HttpContext.Session.SetString(SESSION_BLOQUEO_HASTA, desbloqueo.ToString("o"));
            return RedirectToAction(nameof(Blocked));
        }

        // ── Este intento acaba de causar el bloqueo (5.° fallo) ───
        if (result.RecienBloqueada)
        {
            var desbloqueo = DateTime.UtcNow.AddMinutes(
                _config.GetValue<int>("AppSettings:LockoutMinutes", 15));
            HttpContext.Session.SetString(SESSION_BLOQUEO_HASTA, desbloqueo.ToString("o"));
            return RedirectToAction(nameof(Blocked));
        }

        // ── Credenciales inválidas: devolver vista con CVF ─────────
        if (!result.Exitoso)
        {
            ViewBag.Error = result.Mensaje;
            ViewBag.CVF   = result.CVF;
            return View(model);
        }

        // ── Login exitoso: iniciar sesión ──────────────────────────
        var u = result.Usuario!;

        HttpContext.Session.SetInt32(SESSION_USUARIO_ID, u.Id);
        HttpContext.Session.SetString(SESSION_NOMBRE,
            $"{u.Nombres} {u.PrimerApellido} {u.SegundoApellido}".TrimEnd());
        HttpContext.Session.SetString(SESSION_EMAIL,     u.Email);
        HttpContext.Session.SetString(SESSION_ROL,       u.Rol);
        HttpContext.Session.SetString(SESSION_DOCUMENTO, u.NumeroDocumento);
        HttpContext.Session.SetString(SESSION_LAST_ACTIVITY, DateTime.UtcNow.ToString("o"));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Profile");
    }

    // ─────────────────────────────────────────────────────────────
    // GET /Account/Blocked  — pantalla de cuenta bloqueada
    // ─────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Blocked()
    {
        var bloqueoStr = HttpContext.Session.GetString(SESSION_BLOQUEO_HASTA);

        if (string.IsNullOrEmpty(bloqueoStr) ||
            !DateTime.TryParse(bloqueoStr, null,
                System.Globalization.DateTimeStyles.RoundtripKind,
                out var fechaDesbloqueo))
        {
            // Sin datos de bloqueo en sesión → volver al login
            return RedirectToAction(nameof(Login));
        }

        var restante = fechaDesbloqueo - DateTime.UtcNow;

        if (restante <= TimeSpan.Zero)
        {
            // El bloqueo ya expiró → limpiar y volver al login
            HttpContext.Session.Remove(SESSION_BLOQUEO_HASTA);
            TempData["Info"] = "Su cuenta ha sido desbloqueada. Ya puede ingresar.";
            return RedirectToAction(nameof(Login));
        }

        ViewBag.SegundosRestantes = (int)Math.Ceiling(restante.TotalSeconds);
        ViewBag.HoraDesbloqueo    = fechaDesbloqueo.ToLocalTime().ToString("HH:mm");
        return View();
    }

    // ─────────────────────────────────────────────────────────────
    // POST /Account/ExtendSession  — keepalive de sesión (AJAX)
    // ─────────────────────────────────────────────────────────────
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ExtendSession()
    {
        if (HttpContext.Session.GetInt32(SESSION_USUARIO_ID) == null)
            return Json(new { success = false, message = "Sesion expirada" });

        HttpContext.Session.SetString(SESSION_LAST_ACTIVITY, DateTime.UtcNow.ToString("o"));
        return Json(new { success = true });
    }

    // ─────────────────────────────────────────────────────────────
    // GET /Account/Logout  — cierre de sesión
    // ─────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Info"] = "Ha cerrado sesion correctamente.";
        return RedirectToAction(nameof(Login));
    }

    // ─────────────────────────────────────────────────────────────
    // Flujos secundarios: registro, recuperacion de contrasena
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (exito, mensaje) = await _auth.RegisterAsync(model);
        if (!exito) { ModelState.AddModelError(string.Empty, mensaje); return View(model); }

        TempData["Exito"] = mensaje;
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (_, mensaje) = await _auth.ForgotPasswordAsync(model.Email);
        TempData["Exito"] = mensaje;
        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    [HttpGet]
    public IActionResult ForgotPasswordConfirmation() => View();

    [HttpGet]
    public IActionResult ResetPassword(string? token, string? email)
    {
        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            return RedirectToAction(nameof(Login));
        return View(new ResetPasswordViewModel { Token = token, Email = email });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (exito, mensaje) = await _auth.ResetPasswordAsync(model);
        if (!exito) { ModelState.AddModelError(string.Empty, mensaje); return View(model); }

        TempData["Exito"] = mensaje;
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmarEmail(string token, string email)
    {
        var (exito, mensaje) = await _auth.ConfirmarEmailAsync(token, email);
        ViewBag.Exito   = exito;
        ViewBag.Mensaje = mensaje;
        return View();
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    // ─────────────────────────────────────────────────────────────
    // GET /Account/LoginHistory  — historial de intentos
    // ─────────────────────────────────────────────────────────────
    [HttpGet, SessionAuthorize]
    public async Task<IActionResult> LoginHistory()
    {
        var numDoc = HttpContext.Session.GetString(SESSION_DOCUMENTO);
        if (string.IsNullOrEmpty(numDoc))
            return RedirectToAction(nameof(Login));

        var intentos = await _repo.GetUltimosIntentosAsync(numDoc, 10);
        return View(intentos);
    }

    // ─────────────────────────────────────────────────────────────
    // GET /Account/ExportLoginHistory  — descarga CSV
    // ─────────────────────────────────────────────────────────────
    [HttpGet, SessionAuthorize]
    public async Task<IActionResult> ExportLoginHistory()
    {
        var numDoc = HttpContext.Session.GetString(SESSION_DOCUMENTO);
        if (string.IsNullOrEmpty(numDoc))
            return RedirectToAction(nameof(Login));

        var intentos = await _repo.GetTodosIntentosAsync(numDoc);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Fecha y Hora,Numero Documento,Resultado,Direccion IP,Navegador");

        foreach (var i in intentos)
        {
            var fecha     = i.FechaIntento.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
            var resultado = i.Exitoso ? "Exitoso" : "Fallido";
            var ip        = EscapeCsv(i.IpAddress ?? "-");
            var ua        = EscapeCsv(i.UserAgent  ?? "-");

            sb.AppendLine($"{fecha},{i.NumeroDocumento},{resultado},{ip},{ua}");
        }

        var bytes    = System.Text.Encoding.UTF8.GetPreamble()
                       .Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString()))
                       .ToArray();
        var nombre   = $"historial_{numDoc}_{DateTime.Now:yyyyMMdd_HHmm}.csv";

        return File(bytes, "text/csv; charset=utf-8", nombre);
    }

    private static string EscapeCsv(string valor)
    {
        if (valor.Contains(',') || valor.Contains('"') || valor.Contains('\n'))
            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        return valor;
    }
}
