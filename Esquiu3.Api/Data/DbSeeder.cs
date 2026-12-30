using Esquiu3.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Esquiu3.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync();

        await SeedRolesYUsuariosAsync(sp);
        await SeedCanchasAsync(db);
        await SeedReservasAsync(db);
    }

    private static async Task SeedRolesYUsuariosAsync(IServiceProvider sp)
    {
        var roles = sp.GetRequiredService<RoleManager<Rol>>();
        var users = sp.GetRequiredService<UserManager<Usuario>>();

        // ---------- Roles ----------
        foreach (var (nombre, desc) in new[]
        {
        ("Administrador", "Gestiona el sistema"),
        ("Cliente", "Realiza las reservas"),
    })
        {
            if (!await roles.RoleExistsAsync(nombre))
                await roles.CreateAsync(new Rol { Name = nombre, Descripcion = desc });
        }

        // ---------- Usuarios ----------
        foreach (var (username, nombre, apellido, email, rol) in new[]
        {
        ("victor",   "Victor",   "Oviedo",  "victor@gmail.com",   "Administrador"),
        ("gadiel",   "Gadiel",   "Silva",   "gadiel@gmail.com",   "Cliente"),
        ("maribel",  "Maribel",  "Riesgo",  "maribel@gmail.com",  "Cliente"),
        ("agustin",  "Agustin",  "Tanno",   "agustin@gmail.com",  "Cliente"),
        ("fabricio", "Fabricio", "Cocconi", "fabricio@gmail.com", "Cliente"),
        ("marcos",   "Marcos",   "Reinoso", "marcos@gmail.com",   "Cliente"),
    })
        {
            if (await users.FindByNameAsync(username) is not null) continue;

            var user = new Usuario
            {
                UserName = username,
                FirstName = nombre,
                LastName = apellido,
                Email = email,
            };
            var result = await users.CreateAsync(user, "prueba1234");
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(e => e.Description)));

            await users.AddToRoleAsync(user, rol);
        }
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

    private static async Task SeedReservasAsync(AppDbContext db)
    {
        // Con fechas relativas no sirve comprobar "cancha + fecha + hora": si el seeder
        // corre otro día, duplicaría. Si ya hay reservas, no hacemos nada.
        if (await db.Reservas.AnyAsync()) return;

        var hoy = DateOnly.FromDateTime(DateTime.Today);

        foreach (var (fecha, inicio, fin, estado, username, nombreCancha) in new[]
        {
        (hoy.AddDays(-14), new TimeOnly(22, 0), new TimeOnly(23, 0),  EstadoReserva.Finalizada, "gadiel",  "Cancha 1"),
        (hoy.AddDays(7),   new TimeOnly(22, 0), new TimeOnly(23, 0),  EstadoReserva.Confirmada, "gadiel",  "Cancha 1"),
        (hoy.AddDays(14),  new TimeOnly(22, 0), new TimeOnly(23, 0),  EstadoReserva.Confirmada, "gadiel",  "Cancha 1"),
        (hoy.AddDays(-14), new TimeOnly(22, 0), new TimeOnly(23, 0),  EstadoReserva.Finalizada, "maribel", "Cancha 2"),
        (hoy.AddDays(7),   new TimeOnly(22, 0), new TimeOnly(23, 0),  EstadoReserva.Pendiente,  "maribel", "Cancha 5"),
        (hoy.AddDays(-14), new TimeOnly(19, 0), new TimeOnly(20, 30), EstadoReserva.Finalizada, "agustin", "Cancha 1"),
    })
        {
            var usuario = await db.Users.FirstAsync(u => u.UserName == username);
            var cancha = await db.Canchas.FirstAsync(c => c.Nombre == nombreCancha);

            db.Reservas.Add(new Reserva
            {
                UsuarioId = usuario.Id,
                CanchaId = cancha.Id,
                Fecha = fecha,
                HoraInicio = inicio,
                HoraFin = fin,
                Estado = estado,
            });
        }
        await db.SaveChangesAsync();
    }
}
