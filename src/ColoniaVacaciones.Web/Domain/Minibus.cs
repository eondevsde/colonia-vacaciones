namespace ColoniaVacaciones.Web.Domain;

/// <summary>Transporte: patente, marca, modelo, capacidad, chofer y ayudante.</summary>
public class Minibus
{
    public int Id { get; set; }

    public string Patente { get; set; } = "";

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public int Capacidad { get; set; }

    public int? ChoferId { get; set; }

    public PersonalTransporte? Chofer { get; set; }

    public int? AyudanteId { get; set; }

    public PersonalTransporte? Ayudante { get; set; }

    public string? Observaciones { get; set; }

    public bool Activo { get; set; } = true;

    public List<Inscripcion> Inscripciones { get; set; } = new();
}
