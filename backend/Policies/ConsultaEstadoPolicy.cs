using ConsultasPlan.Helpers;
using ConsultasPlan.Models;

namespace ConsultasPlan.Policies;

public static class ConsultaEstadoPolicy
{
    public const int HorasMinimasParaCancelar = 24;

    private static readonly IReadOnlyDictionary<EstadoConsulta, EstadoConsulta[]> TransicionesPermitidas =
        new Dictionary<EstadoConsulta, EstadoConsulta[]>
        {
            [EstadoConsulta.Pendiente] = new[]
            {
                EstadoConsulta.Confirmado,
                EstadoConsulta.Cancelado,
                EstadoConsulta.Atendido,
                EstadoConsulta.Inasistencia
            },
            [EstadoConsulta.Confirmado] = new[]
            {
                EstadoConsulta.Cancelado,
                EstadoConsulta.Atendido,
                EstadoConsulta.Inasistencia
            },
            [EstadoConsulta.Cancelado] = Array.Empty<EstadoConsulta>(),
            [EstadoConsulta.Atendido] = Array.Empty<EstadoConsulta>(),
            [EstadoConsulta.Inasistencia] = Array.Empty<EstadoConsulta>()
        };

    public static string? Validar(Consulta consulta, EstadoConsulta destino, DateTime ahora)
    {
        if (consulta.Estado == destino)
            return "La consulta ya se encuentra en ese estado.";

        if (!TransicionesPermitidas[consulta.Estado].Contains(destino))
            return $"No se puede pasar una consulta de {consulta.Estado} a {destino}.";

        if (destino == EstadoConsulta.Cancelado &&
            consulta.FechaHora - ahora < TimeSpan.FromHours(HorasMinimasParaCancelar))
            return "No se puede cancelar con menos de 24 horas de anticipación.";

        if (destino == EstadoConsulta.Inasistencia && consulta.FechaHora > ahora)
            return "No se puede registrar una inasistencia sobre una consulta futura.";

        if (destino == EstadoConsulta.Atendido && consulta.FechaHora > ahora)
            return "No se puede registrar la atención de una consulta futura.";

        if (destino == EstadoConsulta.Atendido && !consulta.FechaHora.IsInCurrentYear())
            return "Solo se pueden registrar atenciones de consultas del año en curso.";

        return null;
    }
}
