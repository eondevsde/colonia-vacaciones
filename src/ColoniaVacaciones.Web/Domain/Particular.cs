namespace ColoniaVacaciones.Web.Domain;

/// <summary>No socio (padre/tutor/familia). Reutilizable entre contingencias (baja lógica).</summary>
public class Particular
{
    public int Id { get; set; }

    public string Apellido { get; set; } = "";

    public string Nombre { get; set; } = "";

    public string? TipoDoc { get; set; }

    public string? NumDoc { get; set; }

    /// <summary>CUIL del adulto responsable (si se conoce).</summary>
    public string? Cuil { get; set; }

    /// <summary>Número de socio que tuvo antes de quedar como particular (referencia).</summary>
    public string? NroSocioAnterior { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public string? Sexo { get; set; }

    public int? DomicilioId { get; set; }

    public Domicilio? Domicilio { get; set; }

    public string? TelefonoPadre { get; set; }

    public string? TelefonoMadre { get; set; }

    public string? TelefonoOtro { get; set; }

    public string? NombreContactoOtro { get; set; }

    public string? Email { get; set; }

    public string? Observaciones { get; set; }

    public byte[]? Foto { get; set; }

    public bool Activo { get; set; } = true;

    /// <summary>
    /// true cuando este Particular se usa como tutor de niños particulares
    /// pertenecientes a un socio activo (por ejemplo, nietos).
    /// </summary>
    public bool TutorEsSocio { get; set; }

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public List<Nino> Ninos { get; set; } = new();
}
