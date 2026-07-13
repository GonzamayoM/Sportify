using Microsoft.EntityFrameworkCore;
using Sportify.Server.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Sportify.Server.Context;

public class SportifyDB : IdentityDbContext<Usuario, IdentityRole<int>, int>
{

    public SportifyDB(DbContextOptions<SportifyDB> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<ClaseReal> ClaseReales { get; set; }
    public DbSet<ClaseCronograma> ClaseCronogramas { get; set; }
    public DbSet<Resenia> Resenias { get; set; }
    public DbSet<Anotado> Anotados { get; set; }
    public DbSet<Membresia> Membresias { get; set; }
    public DbSet<ClaseHistorial> ClaseHistorial { get; set; }
    public DbSet<Acreditacion> Acreditaciones { get; set; }

    public DbSet<RefreshToken> RefreshTokens { get; set; }
    
    public DbSet<Tarjeta> Tarjetas { get; set; }
    // Le dice a Identity que las tablas se llamen "Usuarios", "Roles", etc. en lugar de "AspNetUsers", "AspNetRoles", etc.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Usuario>().ToTable("Usuarios");
        builder.Entity<IdentityRole<int>>().ToTable("Roles");
        builder.Entity<IdentityUserRole<int>>().ToTable("UsuariosRoles");
        builder.Entity<IdentityUserClaim<int>>().ToTable("UsuariosClaims");
        builder.Entity<IdentityUserLogin<int>>().ToTable("UsuariosLogins");
        builder.Entity<IdentityUserToken<int>>().ToTable("UsuariosTokens");
        builder.Entity<IdentityRoleClaim<int>>().ToTable("RolesClaims");

        // Respaldo en la db para que un mismo usuario no pueda reseniar más de una vez la misma clase cronograma.
        builder.Entity<Resenia>()
            .HasIndex(r => new { r.UsuarioId, r.IdClaseCronograma }) // Esta combinación de columnas (el usuario y la claseCronograma)
            .IsUnique(); // Es una combinación que no se puede repetir
    }      




}