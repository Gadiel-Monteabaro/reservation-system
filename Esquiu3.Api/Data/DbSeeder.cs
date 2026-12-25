using Esquiu3.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Esquiu3.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync();               // crea la base y aplica migraciones

        await SeedCanchasAsync(db);
    }

    private static async Task SeedCanchasAsync(AppDbContext db)
    {
        // ---------- Tipos de cancha ----------
        var tipos = new Dictionary<string, TipoCancha>();
        foreach (var (nombre, jugadores, desc) in new[]
        {
            ("Futbol 8", 16, "Cancha chica de 8vs8"),
            ("Futbol 11", 22, "Cancha grande de 11vs11"),
        })
        {
            var tipo = await db.TiposCancha.FirstOrDefaultAsync(t => t.Nombre == nombre);
            if (tipo is null)
            {
                tipo = new TipoCancha { Nombre = nombre, CantidadJugadores = jugadores, Descripcion = desc };
                db.TiposCancha.Add(tipo);
            }
            tipos[nombre] = tipo;
        }
        await db.SaveChangesAsync();

        // ---------- Canchas ----------
        for (var i = 1; i <= 13; i++)
        {
            var (tipoNombre, superficie) = i switch
            {
                <= 10 => ("Futbol 11", "Cesped natural"),
                11 => ("Futbol 11", "Cesped sintetico"),
                _ => ("Futbol 8", "Cesped sintetico"),
            };

            var nombre = $"Cancha {i}";
            if (await db.Canchas.AnyAsync(c => c.Nombre == nombre)) continue;

            db.Canchas.Add(new Cancha
            {
                Nombre = nombre,
                Tipo = tipos[tipoNombre],
                Superficie = superficie,
                Descripcion = $"Cancha de {tipoNombre.ToLowerInvariant()} de {superficie.ToLowerInvariant()}",
                Estado = EstadoCancha.Disponible,
            });
        }
        await db.SaveChangesAsync();
    }
}
