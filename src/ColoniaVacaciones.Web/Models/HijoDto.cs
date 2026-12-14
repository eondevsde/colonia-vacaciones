namespace ColoniaVacaciones.Web.Models;

/// <summary>Hijo de socio leído del sindicato (para listar e inscribir).</summary>
public class HijoDto
{
    public long CodFamiliar { get; set; }
    public string Apellido { get; set; } = "";
    public string Nombre { get; set; } = "";
    public DateTime? FechaNacimiento { get; set; }
    public string? Sexo { get; set; }
    public string NumDoc { get; set; } = "";
    public int Parent { get; set; }

    public int Edad => FechaNacimiento is null
        ? -1
        : DateTime.Today.Year - FechaNacimiento.Value.Year - (DateTime.Today.DayOfYear < FechaNacimiento.Value.DayOfYear ? 1 : 0);

    public string NombreCompleto => $"{Apellido}, {Nombre}";
}
