namespace ColoniaVacaciones.Web.Domain;

/// <summary>Relación niño ↔ enfermedad (muchos a muchos) con observación por caso.</summary>
public class NinoEnfermedad
{
    public int NinoId { get; set; }

    public Nino Nino { get; set; } = null!;

    public int EnfermedadId { get; set; }

    public Enfermedad Enfermedad { get; set; } = null!;

    public string? Observaciones { get; set; }
}
