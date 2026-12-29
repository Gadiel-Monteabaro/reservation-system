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
}
