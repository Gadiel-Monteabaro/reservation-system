namespace Esquiu3.Api.Models;

public enum EstadoCancha { Disponible, Mantenimiento }

public class Cancha
{
    public int Id { get; set; }
    public int TipoId { get; set; }
    public TipoCancha Tipo { get; set; } = null!;
    public string Nombre { get; set; } = "";
    public string Superficie { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public EstadoCancha Estado { get; set; } = EstadoCancha.Disponible;
}
