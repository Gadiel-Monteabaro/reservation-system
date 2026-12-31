using Esquiu3.Api.Models;

namespace Esquiu3.Api.Dtos;

public record CanchaDto
(
    int Id,
    string Nombre,
    string Superficiem,
    string Descripcion,
    EstadoCancha Estado,
    int Tipo,
    string TipoNombre,
    int CantidadJugadores
);

public record BloqueOcupadoDto(TimeOnly HoraInicio, TimeOnly HoraFin, EstadoReserva Estado);
public record DisponibilidadDto
(
    int IdCancha,
    DateOnly Fecha,
    EstadoCancha EstadoCancha,
    List<BloqueOcupadoDto> Ocupados
);
