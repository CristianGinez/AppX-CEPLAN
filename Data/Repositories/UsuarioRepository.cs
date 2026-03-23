using Microsoft.EntityFrameworkCore;
using AppX.Models.Entities;

namespace AppX.Data.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> GetByEmailAsync(string email) =>
        await _context.Usuarios
            .Include(u => u.Entidad)
            .FirstOrDefaultAsync(u => u.Email == email.ToLower());

    public async Task<Usuario?> GetByIdAsync(int id) =>
        await _context.Usuarios
            .Include(u => u.Entidad)
            .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<Usuario?> GetByNumeroDocumentoAsync(string numeroDocumento) =>
        await _context.Usuarios
            .Include(u => u.Entidad)
            .FirstOrDefaultAsync(u => u.NumeroDocumento == numeroDocumento);

    public async Task<Usuario?> GetByTipoDocAndNumeroDocAsync(
        TipoDocumento tipoDoc, string numeroDocumento) =>
        await _context.Usuarios
            .Include(u => u.Entidad)
            .FirstOrDefaultAsync(u => u.TipoDocumento    == tipoDoc
                                   && u.NumeroDocumento == numeroDocumento);

    public async Task<Usuario?> GetByTokenRecuperacionAsync(string token) =>
        await _context.Usuarios.FirstOrDefaultAsync(u => u.TokenRecuperacion == token);

    public async Task<Usuario?> GetByTokenConfirmacionAsync(string token) =>
        await _context.Usuarios.FirstOrDefaultAsync(u => u.TokenConfirmacion == token);

    public async Task<bool> ExisteEmailAsync(string email) =>
        await _context.Usuarios.AnyAsync(u => u.Email == email.ToLower());

    public async Task<bool> ExisteNumeroDocumentoAsync(string numeroDocumento) =>
        await _context.Usuarios.AnyAsync(u => u.NumeroDocumento == numeroDocumento);

    public async Task AddAsync(Usuario usuario)
    {
        usuario.Email = usuario.Email.ToLower();
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task RegistrarSesionAsync(SesionLog log)
    {
        await _context.SesionesLog.AddAsync(log);
        await _context.SaveChangesAsync();
    }

    public async Task RegistrarLoginAttemptAsync(LoginAttempt attempt)
    {
        await _context.LoginAttempts.AddAsync(attempt);
        await _context.SaveChangesAsync();
    }

    public async Task<AccountLock?> GetActiveLockAsync(string numeroDocumento) =>
        await _context.AccountLocks
            .Where(l => l.NumeroDocumento == numeroDocumento && l.Activo)
            .OrderByDescending(l => l.FechaBloqueo)
            .FirstOrDefaultAsync();

    public async Task AddAccountLockAsync(AccountLock lockEntry)
    {
        await _context.AccountLocks.AddAsync(lockEntry);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAccountLockAsync(AccountLock lockEntry)
    {
        _context.AccountLocks.Update(lockEntry);
        await _context.SaveChangesAsync();
    }

    public async Task<int> ContarIntentosFallidosRecientesAsync(
        string numeroDocumento, int ventanaMinutos)
    {
        var desde = DateTime.UtcNow.AddMinutes(-ventanaMinutos);
        return await _context.LoginAttempts
            .CountAsync(a => a.NumeroDocumento == numeroDocumento
                          && !a.Exitoso
                          && a.FechaIntento >= desde);
    }

    public async Task<List<LoginAttempt>> GetUltimosIntentosAsync(
        string numeroDocumento, int cantidad) =>
        await _context.LoginAttempts
            .Where(a => a.NumeroDocumento == numeroDocumento)
            .OrderByDescending(a => a.FechaIntento)
            .Take(cantidad)
            .ToListAsync();

    public async Task<List<LoginAttempt>> GetTodosIntentosAsync(string numeroDocumento) =>
        await _context.LoginAttempts
            .Where(a => a.NumeroDocumento == numeroDocumento)
            .OrderByDescending(a => a.FechaIntento)
            .ToListAsync();
}
