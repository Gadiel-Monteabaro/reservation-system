using Esquiu3.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Esquiu3.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<Usuario, Rol, int>(options)
{
    public DbSet<TipoCancha> TiposCancha => Set<TipoCancha>();
    public DbSet<Cancha> Canchas => Set<Cancha>();

    protected override void OnModelCreating(ModelBuilder b)
    {

        base.OnModelCreating(b);

        b.Entity<Usuario>(e =>
           {
               e.Property(u => u.FirstName).HasMaxLength(150);
               e.Property(u => u.LastName).HasMaxLength(150);
           });

        b.Entity<TipoCancha>(e =>
        {
            e.Property(t => t.Nombre).HasMaxLength(45).IsRequired();
            e.HasIndex(t => t.Nombre).IsUnique();
            e.Property(t => t.Descripcion).HasMaxLength(100);
        });

        b.Entity<Cancha>(e =>
        {
            e.Property(c => c.Nombre).HasMaxLength(45).IsRequired();
            e.Property(c => c.Superficie).HasMaxLength(45);
            e.Property(c => c.Descripcion).HasMaxLength(100);

            // Guarda "disponible" / "mantenimiento", igual que TextChoices
            e.Property(c => c.Estado).HasMaxLength(45)
            .HasConversion(
                 v => v.ToString().ToLowerInvariant(),
                 v => Enum.Parse<EstadoCancha>(v, true));

            // on_delete=PROTECT
            e.HasOne(c => c.Tipo).WithMany(t => t.Canchas)
                .HasForeignKey(c => c.TipoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
