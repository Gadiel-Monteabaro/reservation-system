using System.Linq.Expressions;
using Esquiu3.Api.Data;
using Esquiu3.Api.Dtos;
using Esquiu3.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Esquiu3.Api.Controllers;

[ApiController]
[Route("api/v1/canchas")]
public class CanchasController(AppDbContext db) : ControllerBase
{
    private static readonly Expression<Func<Cancha, CanchaDto>> ToDto = c => new CanchaDto(
        c.Id,
        c.Nombre,
        c.Superficie,
        c.Descripcion,
        c.Estado,
        c.TipoId,
        c.Tipo.Nombre,
        c.Tipo.CantidadJugadores);

    [HttpGet]
    public async Task<List<CanchaDto>> GetAll() =>
        await db.Canchas.AsNoTracking().OrderBy(c => c.Id).Select(ToDto).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CanchaDto>> GetById(int id)
    {
        var cancha = await db.Canchas.AsNoTracking()
            .Where(c => c.Id == id).Select(ToDto).FirstOrDefaultAsync();
        return cancha is null ? NotFound() : cancha;
    }

    [HttpGet("{id:int}/disponibilidad")]
    public async Task<ActionResult<DisponibilidadDto>> Disponibilidad(int id, [FromQuery] DateOnly? fecha)
    {
        if (fecha is null)
            return BadRequest(new { fecha = new[] { "Este campo es requerido" } });

        var cancha = await db.Canchas.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (cancha is null) return NotFound();

        var ocupados = await db.Reservas.AsNoTracking()
            .Where(r => r.CanchaId == id && r.Fecha == fecha && r.Estado != EstadoReserva.Cancelada)
            .OrderBy(r => r.HoraInicio)
            .Select(r => new BloqueOcupadoDto(r.HoraInicio, r.HoraFin, r.Estado))
            .ToListAsync();

        return new DisponibilidadDto(cancha.Id, fecha.Value, cancha.Estado, ocupados);
    }
}
