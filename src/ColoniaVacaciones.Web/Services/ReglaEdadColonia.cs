using ColoniaVacaciones.Web.Domain;

namespace ColoniaVacaciones.Web.Services;

public enum ResultadoEdadColonia
{
    EnRango,
    RequiereAutorizacion,
    FueraDeRango,
    SinFecha
}

public sealed record EvaluacionEdadColonia(
    ResultadoEdadColonia Resultado,
    int Edad,
    int EdadMinima,
    int EdadMaxima,
    GrupoEdad? Grupo,
    TipoExcepcionEdad? TipoExcepcion,
    DateTime? CumpleEdadMinima);

/// <summary>
/// Regla de edad para inscripciones internas (Admin/Cargador). La edad se calcula
/// al inicio del contingente elegido. Existen dos casos excepcionales autorizables:
/// niño con la edad mínima menos uno que cumple la edad mínima dentro del período
/// del contingente, y niño con la edad máxima más uno que se asigna al último grupo.
/// </summary>
public static class ReglaEdadColonia
{
    public static EvaluacionEdadColonia Evaluar(
        DateTime? fechaNacimiento,
        Contingente contingente,
        IReadOnlyList<GrupoEdad> grupos)
    {
        var activos = grupos.Where(g => g.Activo).OrderBy(g => g.Orden).ToList();
        var min = activos.Count > 0 ? activos.Min(g => g.EdadMin) : 4;
        var max = activos.Count > 0 ? activos.Max(g => g.EdadMax) : 12;

        if (fechaNacimiento is null)
            return new EvaluacionEdadColonia(ResultadoEdadColonia.SinFecha, 0, min, max, null, null, null);

        var edad = EdadHelper.Calcular(fechaNacimiento.Value, contingente.FechaInicio);

        if (edad >= min && edad <= max)
        {
            var grupo = activos.FirstOrDefault(g => edad >= g.EdadMin && edad <= g.EdadMax);
            if (grupo is not null)
                return new EvaluacionEdadColonia(ResultadoEdadColonia.EnRango, edad, min, max, grupo, null, null);
        }

        // Caso 1: tiene la edad mínima menos uno al inicio y cumple la edad mínima
        // dentro del período del contingente (desde el inicio hasta el fin, inclusive).
        if (edad == min - 1)
        {
            var cumpleMinimo = fechaNacimiento.Value.Date.AddYears(min);
            if (cumpleMinimo >= contingente.FechaInicio.Date && cumpleMinimo <= contingente.FechaFin.Date)
            {
                var grupo = activos.Where(g => g.EdadMin == min).OrderBy(g => g.Orden).FirstOrDefault();
                if (grupo is not null)
                    return new EvaluacionEdadColonia(
                        ResultadoEdadColonia.RequiereAutorizacion,
                        edad,
                        min,
                        max,
                        grupo,
                        TipoExcepcionEdad.TresCumpleCuatroEnContingente,
                        cumpleMinimo);
            }
        }

        // Caso 2: tiene la edad máxima más uno al inicio y se asigna al último grupo.
        if (edad == max + 1)
        {
            var grupo = activos.Where(g => g.EdadMax == max).OrderBy(g => g.Orden).FirstOrDefault();
            if (grupo is not null)
                return new EvaluacionEdadColonia(
                    ResultadoEdadColonia.RequiereAutorizacion,
                    edad,
                    min,
                    max,
                    grupo,
                    TipoExcepcionEdad.TreceAniosEnGrupoDoce,
                    null);
        }

        return new EvaluacionEdadColonia(ResultadoEdadColonia.FueraDeRango, edad, min, max, null, null, null);
    }
}
