using Microsoft.EntityFrameworkCore;
using AppX.Models.Entities;

namespace AppX.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── DbSets ────────────────────────────────────────────────────
    public DbSet<Entidad>      Entidades      { get; set; }
    public DbSet<Usuario>      Usuarios       { get; set; }
    public DbSet<LoginAttempt> LoginAttempts  { get; set; }
    public DbSet<AccountLock>  AccountLocks   { get; set; }
    public DbSet<SesionLog>    SesionesLog    { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Entidad ───────────────────────────────────────────────
        modelBuilder.Entity<Entidad>(e =>
        {
            e.HasIndex(x => x.Codigo).IsUnique();
            e.Property(x => x.Codigo).HasMaxLength(10);
            e.Property(x => x.Nombre).HasMaxLength(200);

            // Datos semilla
            e.HasData(new Entidad
            {
                Id     = 1,
                Codigo = "011",
                Nombre = "Ministerio de Salud"
            });
        });

        // ── Usuario ───────────────────────────────────────────────
        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasIndex(u => u.NumeroDocumento).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();

            e.Property(u => u.NumeroDocumento).HasMaxLength(20);
            e.Property(u => u.Email).HasMaxLength(150);

            // Enums almacenados como string para legibilidad en BD
            e.Property(u => u.TipoDocumento)
             .HasConversion<string>()
             .HasMaxLength(10);

            e.Property(u => u.Estado)
             .HasConversion<string>()
             .HasMaxLength(10);

            e.Property(u => u.Sexo)
             .HasConversion<string>()
             .HasMaxLength(12);

            e.Property(u => u.TipoContratacion)
             .HasConversion<string>()
             .HasMaxLength(15);

            e.HasOne(u => u.Entidad)
             .WithMany(en => en.Usuarios)
             .HasForeignKey(u => u.EntidadId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── LoginAttempt ──────────────────────────────────────────
        modelBuilder.Entity<LoginAttempt>(e =>
        {
            e.HasIndex(x => x.NumeroDocumento);
            e.HasIndex(x => x.FechaIntento);
        });

        // ── AccountLock ───────────────────────────────────────────
        modelBuilder.Entity<AccountLock>(e =>
        {
            e.HasIndex(x => new { x.NumeroDocumento, x.Activo });
        });

        // ── SesionLog ─────────────────────────────────────────────
        modelBuilder.Entity<SesionLog>(e =>
        {
            e.HasOne(s => s.Usuario)
             .WithMany()
             .HasForeignKey(s => s.UsuarioId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
