namespace ColoniaVacaciones.Web.Domain;

/// <summary>ABM de enfermedades infantiles.</summary>
public class Enfermedad
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;
}
