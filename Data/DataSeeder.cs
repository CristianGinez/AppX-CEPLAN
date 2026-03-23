using Microsoft.EntityFrameworkCore;
using AppX.Models.Entities;

namespace AppX.Data;

/// <summary>
/// Siembra datos iniciales que requieren cómputo en runtime (BCrypt).
/// Se ejecuta una sola vez al iniciar la aplicación si no existen los registros.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // La Entidad ya la maneja HasData en la migración.
        // Solo sembramos el usuario administrador si no existe.

        const string numeroDocumento = "46844596";

        bool existe = await db.Usuarios
            .AnyAsync(u => u.NumeroDocumento == numeroDocumento);

        if (existe) return;

        var usuario = new Usuario
        {
            Nombres          = "July Camila",
            PrimerApellido   = "Mendoza",
            SegundoApellido  = "Quispe",
            TipoDocumento    = TipoDocumento.DNI,
            NumeroDocumento  = numeroDocumento,
            PasswordHash     = BCrypt.Net.BCrypt.HashPassword("Admin2024!"),
            Email            = "test@minsa.gob.pe",
            EmailSecundario  = null,
            Rol              = "Administrador de Recursos",
            Estado           = EstadoUsuario.Activo,
            EntidadId        = 1,
            FechaNacimiento  = new DateTime(1994, 4, 15),
            Sexo             = Sexo.Femenino,
            TipoContratacion = TipoContratacion.CAS,
            FechaContratacion= new DateTime(2015, 3, 9),
            Telefono         = "+51 999 999 999",
            TelefonoSecundario = null,
            ValidadoPide     = true,
            EmailConfirmado  = true,
            CreadoEn         = new DateTime(2015, 3, 9, 0, 0, 0, DateTimeKind.Utc)
        };

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
    }
}
