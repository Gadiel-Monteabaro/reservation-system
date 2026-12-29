using System.Linq.Expressions;
using System.Security.Claims;
using Esquiu3.Api.Data;
using Esquiu3.Api.Dtos;
using Esquiu3.Api.Models;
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

        return await q.OrderByDescending(r => r.Fecha).ThenByDescending(r => r.HoraInicio).Select(ToDto).ToListAsync();
    }

    // GET /api/v1/reservas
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
}
