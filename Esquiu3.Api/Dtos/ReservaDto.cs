using System.ComponentModel.DataAnnotations;
using Esquiu3.Api.Models;

namespace Esquiu3.Api.Dtos;

public record ReservaDto(
    int Id,
    int IdUsuario,
    string NombreUsuario,
    int IdCancha,
    DateOnly Fecha,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    EstadoReserva Estado
);

public record CrearReservaDto(
    [Required] int? IdCancha,
    [Required] DateOnly? Fecha,
    [Required] TimeOnly? HoraInicio,
    [Required] TimeOnly? HoraFin
);
