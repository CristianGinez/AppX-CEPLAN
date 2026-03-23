using AppX.Models.ViewModels;

namespace AppX.Services;

public interface IProfileService
{
    Task<ProfileViewModel?> GetProfileAsync(int usuarioId);
    Task<(bool Exito, string Mensaje)> UpdateProfileAsync(ProfileViewModel model, int usuarioId);
    Task<(bool Exito, string Mensaje)> ChangePasswordAsync(ChangePasswordViewModel model, int usuarioId);
}
