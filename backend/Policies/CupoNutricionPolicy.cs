using ConsultasPlan.Data;
using ConsultasPlan.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsultasPlan.Policies;

public static class CupoNutricionPolicy
{
    public const int ConsultasPresencialesPorAnio = 6;
    public const int ConsultasPresencialesPorMes = 1;
    public const string Especialidad = "Nutrición";

    private static readonly EstadoConsulta[] EstadosQueConsumenCupo =
    {
        EstadoConsulta.Pendiente,
        EstadoConsulta.Confirmado,
        EstadoConsulta.Atendido,
        EstadoConsulta.Inasistencia
    };

    public static async Task<string?> ValidarAlta(AppDbContext db, Consulta consulta, Profesional profesional)
    {
        if (!Aplica(consulta, profesional) || consulta.AfiliadoId is not int afiliadoId)
            return null;

        var anio = consulta.FechaHora.Year;
        var mes = consulta.FechaHora.Month;

        var enElAnio = await Contar(db, afiliadoId, anio, mes: null);
        if (enElAnio >= ConsultasPresencialesPorAnio)
            return $"El plan incluye {ConsultasPresencialesPorAnio} consultas presenciales de nutrición por año. Las no usadas no se acumulan.";

        var enElMes = await Contar(db, afiliadoId, anio, mes);
        if (enElMes >= ConsultasPresencialesPorMes)
            return "El plan permite como máximo una consulta presencial de nutrición por mes.";

        return null;
    }

    public static async Task<Dictionary<int, int>> ContarPorAfiliado(AppDbContext db, int anio)
    {
        return await ConsumenCupo(db.Consultas, anio, mes: null)
            .GroupBy(c => c.AfiliadoId!.Value)
            .Select(g => new { AfiliadoId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.AfiliadoId, x => x.Total);
    }

    private static bool Aplica(Consulta consulta, Profesional profesional)
    {
        return profesional.Especialidad == Especialidad &&
               consulta.Modalidad == ModalidadConsulta.Presencial;
    }

    private static Task<int> Contar(AppDbContext db, int afiliadoId, int anio, int? mes)
    {
        return ConsumenCupo(db.Consultas, anio, mes)
            .Where(c => c.AfiliadoId == afiliadoId)
            .CountAsync();
    }

    private static IQueryable<Consulta> ConsumenCupo(IQueryable<Consulta> consultas, int anio, int? mes)
    {
        var estados = EstadosQueConsumenCupo;
        var query = consultas.Where(c =>
            c.AfiliadoId != null &&
            c.Modalidad == ModalidadConsulta.Presencial &&
            estados.Contains(c.Estado) &&
            c.Profesional!.Especialidad == Especialidad &&
            c.FechaHora.Year == anio);

        if (mes is int mesFiltro)
            query = query.Where(c => c.FechaHora.Month == mesFiltro);

        return query;
    }
}
