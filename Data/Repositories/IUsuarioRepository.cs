using AppX.Models.Entities;

namespace AppX.Data.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByEmailAsync(string email);
    Task<Usuario?> GetByIdAsync(int id);
    Task<Usuario?> GetByNumeroDocumentoAsync(string numeroDocumento);
    Task<Usuario?> GetByTipoDocAndNumeroDocAsync(TipoDocumento tipoDoc, string numeroDocumento);
    Task<Usuario?> GetByTokenRecuperacionAsync(string token);
    Task<Usuario?> GetByTokenConfirmacionAsync(string token);
    Task<bool> ExisteEmailAsync(string email);
    Task<bool> ExisteNumeroDocumentoAsync(string numeroDocumento);
    Task AddAsync(Usuario usuario);
    Task UpdateAsync(Usuario usuario);
    Task RegistrarSesionAsync(SesionLog log);
    Task RegistrarLoginAttemptAsync(LoginAttempt attempt);
    Task<AccountLock?> GetActiveLockAsync(string numeroDocumento);
    Task AddAccountLockAsync(AccountLock lockEntry);
    Task UpdateAccountLockAsync(AccountLock lockEntry);
    Task<int> ContarIntentosFallidosRecientesAsync(string numeroDocumento, int ventanaMinutos);
    Task<List<LoginAttempt>> GetUltimosIntentosAsync(string numeroDocumento, int cantidad);
    Task<List<LoginAttempt>> GetTodosIntentosAsync(string numeroDocumento);
}
