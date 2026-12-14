namespace ColoniaVacaciones.Web.Services;

public static class EdadHelper
{
    /// <summary>Edad en años cumplidos a la fecha de referencia.</summary>
    public static int Calcular(DateTime nacimiento, DateTime referencia)
    {
        var edad = referencia.Year - nacimiento.Year;
        if (referencia < nacimiento.AddYears(edad))
            edad--;
        return edad;
    }
}
