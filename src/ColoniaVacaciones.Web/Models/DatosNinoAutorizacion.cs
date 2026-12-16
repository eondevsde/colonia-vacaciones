namespace ColoniaVacaciones.Web.Models;

/// <summary>Identidad mínima de un niño para solicitar/validar autorizaciones de edad.</summary>
public class DatosNinoAutorizacion
{
    public int? NinoId { get; set; }

    public string Apellido { get; set; } = "";

    public string Nombre { get; set; } = "";

    public string? Dni { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    /// <summary>Condición de la inscripción: true = Socio, false = Particular.</summary>
    public bool EsSocio { get; set; }

    /// <summary>Condición del padre/tutor: true = Socio, false = Particular.</summary>
    public bool EsSocioTitular { get; set; }

    public string NombreCompleto => string.IsNullOrWhiteSpace(Apellido) && string.IsNullOrWhiteSpace(Nombre)
        ? ""
        : $"{Apellido.Trim()}, {Nombre.Trim()}";
}
