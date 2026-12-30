using Esquiu3.Api.Data;
using Esquiu3.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Esquiu3.Api.Services;

public class FinalizarReservasService(
    IServiceScopeFactory scopes, ILogger<FinalizarReservasService> log) : BackgroundService
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromMinutes(5);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var tz = ZonaHoraria();
        using var timer = new PeriodicTimer(Intervalo);

        do   // corre una vez al arrancar y después cada 5 minutos
        {
            try
            {
                await FinalizarAsync(tz, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogError(ex, "Error al finalizar reservas");
            }
        } while (await timer.WaitForNextTickAsync(ct));
    }

    private async Task FinalizarAsync(TimeZoneInfo tz, CancellationToken ct)
    {
        // La hora de las reservas es la de Argentina, no la UTC del servidor
        var ahora = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz).DateTime;
        var hoy = DateOnly.FromDateTime(ahora);
        var hora = TimeOnly.FromDateTime(ahora);

        // Un servicio en segundo plano vive siempre, pero el DbContext no: cada pasada
        // necesita su propio "scope"
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var cantidad = await db.Reservas
            .Where(r => r.Estado == EstadoReserva.Confirmada &&
                        (r.Fecha < hoy || (r.Fecha == hoy && r.HoraFin <= hora)))
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Estado, EstadoReserva.Finalizada), ct);

        if (cantidad > 0)
            log.LogInformation("{Cantidad} reservas pasaron a finalizada", cantidad);
    }

    private static TimeZoneInfo ZonaHoraria()
    {
        // El nombre de la zona depende del sistema operativo
        foreach (var id in new[] { "America/Argentina/Cordoba", "Argentina Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
        }
        return TimeZoneInfo.CreateCustomTimeZone("ART", TimeSpan.FromHours(-3), "ART", "ART");
    }
}