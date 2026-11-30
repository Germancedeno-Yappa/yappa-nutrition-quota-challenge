namespace ConsultasPlan.Helpers;

public static class DateTimeExtensions
{
    private static readonly TimeZoneInfo Argentina = ResolverArgentina();

    public static DateTime AhoraEnArgentina()
    {
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Argentina);
    }

    public static bool IsInYear(this DateTime fecha, DateTime referencia)
    {
        return fecha.Year == referencia.Year;
    }

    private static TimeZoneInfo ResolverArgentina()
    {
        if (TimeZoneInfo.TryFindSystemTimeZoneById("America/Argentina/Buenos_Aires", out var zona))
            return zona;

        return TimeZoneInfo.FindSystemTimeZoneById("Argentina Standard Time");
    }
}
