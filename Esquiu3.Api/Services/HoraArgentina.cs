namespace Esquiu3.Api.Services;

public static class HoraArgentina
{
    private static readonly TimeZoneInfo Zona = BuscarZona();

    public static DateTime Ahora() =>
        TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, Zona).DateTime;

    private static TimeZoneInfo BuscarZona()
    {
        // El nombre de la zona depende del sistema operativo
        foreach (var id in new[] { "America/Argentina/Cordoba", "Argentina Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException) { }
        }
        // Argentina no tiene horario de verano: UTC-3 todo el año
        return TimeZoneInfo.CreateCustomTimeZone("ART", TimeSpan.FromHours(-3), "ART", "ART");
    }
}