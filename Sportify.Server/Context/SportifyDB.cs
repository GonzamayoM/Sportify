using Microsoft.EntityFrameworkCore;
using Sportify.Server.Models;

namespace Sportify.Server.Context;

public class SportifyDB : DbContext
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

}