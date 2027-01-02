using System.Linq.Expressions;
using System.Security.Claims;
using Esquiu3.Api.Data;
using Esquiu3.Api.Dtos;
using Esquiu3.Api.Models;
using Esquiu3.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Esquiu3.Api.Controllers;


[ApiController]
[Authorize]
[Route("api/v1/reservas")]
public class ReservasController(AppDbContext db) : ControllerBase
{

    private const string Admin = "Administrador";
    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static readonly Expression<Func<Reserva, ReservaDto>> ToDto = r =>
        new ReservaDto(r.Id, r.UsuarioId, r.Usuario.FirstName, r.CanchaId, r.Fecha, r.HoraInicio, r.HoraFin, r.Estado);
    private Task<ReservaDto> Dto(int id) => db.Reservas.AsNoTracking().Where(r => r.Id == id).Select(ToDto).FirstAsync();
    private BadRequestObjectResult Invalido(string msg) =>
            BadRequest(new { non_field_errors = new[] { msg } });

    // GET /api/v1/reservas
    [HttpGet]
    public async Task<List<ReservaDto>> Listar()
    {
        var q = db.Reservas.AsNoTracking().AsQueryable();
        if (!User.IsInRole(Admin)) q = q.Where(r => r.UsuarioId == UsuarioId);

        return await q.OrderByDescending(r => r.Fecha).ThenByDescending(r => r.HoraInicio).Select(ToDto).ToListAsync();
    }

    // POST /api/v1/reservas
    [HttpPost]
    public async Task<IActionResult> Crear(CrearReservaDto dto)
    {
        var (canchaId, fecha, inicio, fin) =
            (
                dto.IdCancha!.Value,
                dto.Fecha!.Value,
                dto.HoraInicio!.Value,
                dto.HoraFin!.Value
            );

        if (fin <= inicio) return Invalido("La hora de fin debe ser posterior a la de inicio");

        if (fin <= inicio)
            return Invalido("La hora de fin debe ser posterior a la de inicio.");

        // No se puede reservar en el pasado (hora de Argentina, no la del servidor)
        if (fecha.ToDateTime(inicio) <= HoraArgentina.Ahora())
            return Invalido("No se puede reservar en una fecha u horario que ya pasó.");

        var cancha = await db.Canchas.FindAsync(canchaId);
        if (cancha is null) return BadRequest(new { id_cancha = new[] { $"Clave primaria \"{canchaId}\" inválida - el objeto no existe." } });

        if (cancha.Estado != EstadoCancha.Disponible) return Invalido("La cancha no está disponible");

        var haySolapamiento = await db.Reservas.AnyAsync(r =>
            r.CanchaId == canchaId && r.Fecha == fecha &&
            r.Estado != EstadoReserva.Cancelada &&
            r.HoraInicio < fin && r.HoraFin > inicio
        );
        if (haySolapamiento) return Invalido("La cancha ya está reservada en ese horario");

        var reserva = new Reserva
        {
            UsuarioId = UsuarioId,
            CanchaId = canchaId,
            Fecha = fecha,
            HoraInicio = inicio,
            HoraFin = fin,
        };
        db.Reservas.Add(reserva);
        await db.SaveChangesAsync();

        return StatusCode(201, await Dto(reserva.Id));
    }

    // PATCH /api/v1/reservas/1/cancelar
    [HttpPatch("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var reserva = await db.Reservas.FindAsync(id);

        if (reserva is null) return NotFound();
        if (reserva.UsuarioId != UsuarioId && !User.IsInRole(Admin))
            return StatusCode(403, new { error = "No tienes permiso para cancelar esta reserva" });
        if (reserva.Estado is EstadoReserva.Cancelada or EstadoReserva.Finalizada)
            return BadRequest(new { error = $"No se puede cancelar una reserva {reserva.Estado.ToString().ToLowerInvariant()}" });

        reserva.Estado = EstadoReserva.Cancelada;
        await db.SaveChangesAsync();
        return Ok(await Dto(id));
    }

    // GET /api/v1/reservas/pendientes
    [HttpGet("pendientes")]
    [Authorize(Roles = Admin)]
    public async Task<List<ReservaDto>> Pendientes() =>
        await db.Reservas.AsNoTracking()
            .Where(r => r.Estado == EstadoReserva.Pendiente)
            .OrderBy(r => r.Fecha).ThenBy(r => r.HoraInicio)
            .Select(ToDto).ToListAsync();


    // PATCH /api/v1/reservas/2/confirmar
    [HttpPatch("{id:int}/confirmar")]
    [Authorize(Roles = Admin)]
    public async Task<IActionResult> Confirmar(int id)
    {
        var reserva = await db.Reservas.Include(r => r.Cancha).FirstOrDefaultAsync(r => r.Id == id);
        if (reserva is null) return NotFound();
        if (reserva.Estado != EstadoReserva.Pendiente)
            return BadRequest(new { error = "Solo se pueden confirmar reservas pendientes" });
        if (reserva.Cancha.Estado != EstadoCancha.Disponible)
            return Invalido("La cancha no está disponible");

        reserva.Estado = EstadoReserva.Confirmada;
        await db.SaveChangesAsync();
        return Ok(await Dto(id));
    }
}
