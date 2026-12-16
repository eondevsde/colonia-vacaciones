using System.Globalization;

namespace ColoniaVacaciones.Web;

/// <summary>
/// Formato argentino de montos: separador de miles con espacio y sin decimales,
/// por ejemplo "$ 100 000" o "$ 1 000 000".
/// </summary>
public static class Formatos
{
    public static readonly CultureInfo Cultura = CrearCultura();

    private static CultureInfo CrearCultura()
    {
        var cultura = new CultureInfo("es-AR");
        var nfi = (NumberFormatInfo)cultura.NumberFormat.Clone();
        nfi.NumberGroupSeparator = " ";
        nfi.CurrencyGroupSeparator = " ";
        nfi.NumberGroupSizes = new[] { 3 };
        nfi.NumberDecimalDigits = 0;
        cultura.NumberFormat = nfi;
        return cultura;
    }

    /// <summary>Devuelve el monto con separador de miles espaciado: "$ 100 000".</summary>
    // El formato visible usa espacios duros: los importes no deben partirse en dos
    // líneas en tablas ni en tarjetas angostas. La cultura para inputs no se altera.
    public static string Monto(decimal valor) => ("$ " + valor.ToString("N0", Cultura)).Replace(" ", "\u00A0");

    public static string Monto(decimal? valor) => valor.HasValue ? Monto(valor.Value) : "";
}
