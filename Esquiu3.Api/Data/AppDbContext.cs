using Esquiu3.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Esquiu3.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<Usuario, Rol, int>(options)
{
    public DbSet<TipoCancha> TiposCancha => Set<TipoCancha>();
    public DbSet<Cancha> Canchas => Set<Cancha>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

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

            // Guarda "disponible" / "mantenimiento"
            e.Property(c => c.Estado).HasMaxLength(45)
            .HasConversion(
                 v => v.ToString().ToLowerInvariant(),
                 v => Enum.Parse<EstadoCancha>(v, true));

            // on_delete=PROTECT
            e.HasOne(c => c.Tipo).WithMany(t => t.Canchas)
                .HasForeignKey(c => c.TipoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Reserva>(e =>
        {
            e.Property(r => r.Estado).HasMaxLength(45)
             .HasConversion(new MinusculasConverter<EstadoReserva>());

            // on_delete=PROTECT
            e.HasOne(r => r.Usuario).WithMany()
             .HasForeignKey(r => r.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Cancha).WithMany()
             .HasForeignKey(r => r.CanchaId).OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(r => new { r.CanchaId, r.Fecha });   // acelera la búsqueda de solapamientos
        });
    }
}
