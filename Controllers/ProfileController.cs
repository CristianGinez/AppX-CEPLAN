using Microsoft.AspNetCore.Mvc;
using AppX.Models.ViewModels;
using AppX.Services;
using AppX.Filters;

namespace AppX.Controllers;

[SessionAuthorize]
public class ProfileController : Controller
{
    private readonly IProfileService _profile;

    public ProfileController(IProfileService profile)
    {
        _profile = profile;
    }

    private int UserId => HttpContext.Session.GetInt32("UsuarioId")!.Value;

    // GET: /Profile
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _profile.GetProfileAsync(UserId);
        if (model == null) return RedirectToAction("Login", "Account");
        return View(model);
    }

    // GET: /Profile/Edit
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var model = await _profile.GetProfileAsync(UserId);
        if (model == null) return RedirectToAction("Login", "Account");
        return View(model);
    }

    // POST: /Profile/Edit
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileViewModel model)
    {
        ModelState.Remove("FechaNacimiento");
        ModelState.Remove("Sexo");
        ModelState.Remove("Email");
        ModelState.Remove("Rol");

        if (!ModelState.IsValid) return View(model);

        var (exito, mensaje) = await _profile.UpdateProfileAsync(model, UserId);

        if (!exito)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            return View(model);
        }

        HttpContext.Session.SetString("UsuarioNombre",
            $"{model.Nombres} {model.PrimerApellido} {model.SegundoApellido}".TrimEnd());
        TempData["Exito"] = mensaje;
        return RedirectToAction(nameof(Index));
    }

    // GET: /Profile/ChangePassword
    [HttpGet]
    public IActionResult ChangePassword() => View();

    // POST: /Profile/ChangePassword
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {

        if (!ModelState.IsValid) return View(model);

        var (exito, mensaje) = await _profile.ChangePasswordAsync(model, UserId);

        if (!exito)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            return View(model);
        }

        TempData["Exito"] = mensaje;
        return RedirectToAction(nameof(Index));
    }
}
