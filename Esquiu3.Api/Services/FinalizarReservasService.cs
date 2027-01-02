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
        using var timer = new PeriodicTimer(Intervalo);

        do   // corre una vez al arrancar y después cada 5 minutos
        {
            try
            {
                await FinalizarAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogError(ex, "Error al finalizar reservas");
            }
        } while (await timer.WaitForNextTickAsync(ct));
    }

    private async Task FinalizarAsync(CancellationToken ct)
    {
        var ahora = HoraArgentina.Ahora();
        var hoy = DateOnly.FromDateTime(ahora);
        var hora = TimeOnly.FromDateTime(ahora);

        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var cantidad = await db.Reservas
            .Where(r => r.Estado == EstadoReserva.Confirmada &&
                        (r.Fecha < hoy || (r.Fecha == hoy && r.HoraFin <= hora)))
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Estado, EstadoReserva.Finalizada), ct);

        if (cantidad > 0)
            log.LogInformation("{Cantidad} reservas pasaron a finalizada", cantidad);
    }
}