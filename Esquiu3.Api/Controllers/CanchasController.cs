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
}
