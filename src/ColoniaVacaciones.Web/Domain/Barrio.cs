namespace ColoniaVacaciones.Web.Domain;

/// <summary>ABM de barrios (se usan para domicilio y para agrupar transporte).</summary>
public class Barrio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    public string? Zona { get; set; }

    public bool Activo { get; set; } = true;
}
