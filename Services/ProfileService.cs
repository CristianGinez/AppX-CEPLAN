using AppX.Data.Repositories;
using AppX.Models.ViewModels;

namespace AppX.Services;

public class ProfileService : IProfileService
{
    private readonly IUsuarioRepository _repo;
    private readonly IWebHostEnvironment _env;

    public ProfileService(IUsuarioRepository repo, IWebHostEnvironment env)
    {
        _repo = repo;
        _env  = env;
    }

    public async Task<ProfileViewModel?> GetProfileAsync(int usuarioId)
    {
        var usuario = await _repo.GetByIdAsync(usuarioId);
        if (usuario == null) return null;

        return new ProfileViewModel
        {
            Id                  = usuario.Id,
            Nombres             = usuario.Nombres,
            PrimerApellido      = usuario.PrimerApellido,
            SegundoApellido     = usuario.SegundoApellido,
            TipoDocumento       = usuario.TipoDocumento,
            NumeroDocumento     = usuario.NumeroDocumento,
            FechaNacimiento     = usuario.FechaNacimiento,
            Sexo                = usuario.Sexo,
            Email               = usuario.Email,
            EmailSecundario     = usuario.EmailSecundario,
            Telefono            = usuario.Telefono,
            TelefonoSecundario  = usuario.TelefonoSecundario,
            FotoUrl             = usuario.FotoUrl,
            Rol                 = usuario.Rol,
            Estado              = usuario.Estado,
            Entidad             = usuario.Entidad?.Nombre,
            ValidadoPide        = usuario.ValidadoPide,
            TipoContratacion    = usuario.TipoContratacion,
            FechaContratacion   = usuario.FechaContratacion,
            CreadoEn            = usuario.CreadoEn,
            UltimoAcceso        = usuario.UltimoAcceso
        };
    }

    public async Task<(bool Exito, string Mensaje)> UpdateProfileAsync(
        ProfileViewModel model, int usuarioId)
    {
        var usuario = await _repo.GetByIdAsync(usuarioId);
        if (usuario == null) return (false, "Usuario no encontrado.");

        usuario.Nombres            = model.Nombres;
        usuario.PrimerApellido     = model.PrimerApellido;
        usuario.SegundoApellido    = model.SegundoApellido;
        usuario.EmailSecundario    = model.EmailSecundario;
        usuario.Telefono           = model.Telefono;
        usuario.TelefonoSecundario = model.TelefonoSecundario;

        if (model.Foto != null && model.Foto.Length > 0)
        {
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(model.Foto.FileName).ToLower();

            if (!extensionesPermitidas.Contains(ext))
                return (false, "Solo se permiten imágenes JPG o PNG.");

            if (model.Foto.Length > 2 * 1024 * 1024)
                return (false, "La imagen no debe superar los 2 MB.");

            var carpeta = Path.Combine(_env.WebRootPath, "uploads", "fotos");
            Directory.CreateDirectory(carpeta);

            var nombreArchivo = $"user_{usuarioId}_{DateTime.UtcNow.Ticks}{ext}";
            var ruta = Path.Combine(carpeta, nombreArchivo);

            using var stream = new FileStream(ruta, FileMode.Create);
            await model.Foto.CopyToAsync(stream);

            if (!string.IsNullOrEmpty(usuario.FotoUrl))
            {
                var anteriorRuta = Path.Combine(_env.WebRootPath, usuario.FotoUrl.TrimStart('/'));
                if (File.Exists(anteriorRuta)) File.Delete(anteriorRuta);
            }

            usuario.FotoUrl = $"/uploads/fotos/{nombreArchivo}";
        }

        await _repo.UpdateAsync(usuario);
        return (true, "Perfil actualizado correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> ChangePasswordAsync(
        ChangePasswordViewModel model, int usuarioId)
    {
        var usuario = await _repo.GetByIdAsync(usuarioId);
        if (usuario == null) return (false, "Usuario no encontrado.");

        if (!BCrypt.Net.BCrypt.Verify(model.PasswordActual, usuario.PasswordHash))
            return (false, "La contraseña actual no es correcta.");

        usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NuevaPassword);
        await _repo.UpdateAsync(usuario);

        return (true, "Contraseña actualizada correctamente.");
    }
}
