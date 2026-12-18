using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Models;

namespace PrimeVideoApp.Data;

// Contexto INDEPENDIENTE del generado por Database First (PrimeVideoDbContext).
public class AppIdentityContext : IdentityDbContext<IdentityUser>
{
    public AppIdentityContext(DbContextOptions<AppIdentityContext> options) : base(options) { }

    public DbSet<Favorito> Favoritos { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Evita duplicar el mismo contenido como favorito del mismo usuario
        builder.Entity<Favorito>().HasIndex(f => new { f.UserId, f.IdContenido }).IsUnique();
    }
}
