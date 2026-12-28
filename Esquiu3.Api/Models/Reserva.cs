namespace Esquiu3.Api.Models;

public enum EstadoReserva { Pendiente, Confirmada, Cancelada, Finalizada }

public class Reserva
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public int CanchaId { get; set; }
    public Cancha Cancha { get; set; } = null!;
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public EstadoReserva Estado { get; set; } = EstadoReserva.Pendiente;
}
