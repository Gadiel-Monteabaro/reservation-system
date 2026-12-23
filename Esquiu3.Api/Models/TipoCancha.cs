namespace Esquiu3.Api.Models;

public class TipoCancha
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public int CantidadJugadores { get; set; }
    public string Descripcion { get; set; } = "";
    public ICollection<Cancha> Canchas { get; set; } = new List<Cancha>();
}
