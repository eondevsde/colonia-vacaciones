namespace ColoniaVacaciones.Web.Services;

/// <summary>
/// Etiquetas cortas de contingentes ("1º", "2º", ...) según el orden de fecha de inicio,
/// para armar textos compactos en recibos y caja.
/// </summary>
public static class ContingenteEtiquetas
{
    public static string Numero(IReadOnlyList<int> idsOrdenados, int id)
    {
        for (var i = 0; i < idsOrdenados.Count; i++)
            if (idsOrdenados[i] == id)
                return $"{i + 1}º";

        return "?";
    }

    public static string Lista(IReadOnlyList<int> idsOrdenados, IEnumerable<int> ids)
    {
        var numeros = idsOrdenados
            .Where(ids.Contains)
            .Select(id => Numero(idsOrdenados, id))
            .Distinct()
            .ToList();

        if (numeros.Count == 0) return "";
        if (numeros.Count == 1) return numeros[0];
        if (numeros.Count == 2) return $"{numeros[0]} y {numeros[1]}";

        // Tres o más: "1º, 2º y 3º"
        return string.Join(", ", numeros.Take(numeros.Count - 1)) + " y " + numeros[^1];
    }
}
