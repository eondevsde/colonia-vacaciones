namespace ColoniaVacaciones.Web.Domain;

/// <summary>Configuración de un año/contingencia de la Colonia (p. ej. 2027).</summary>
public class Evento
{
    public int Id { get; set; }

    public int Anio { get; set; }

    public bool AceptaParticulares { get; set; }

    public int CantidadContingentes { get; set; }

    public DateTime? FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    public EstadoEvento Estado { get; set; } = EstadoEvento.Borrador;

    public string? Observaciones { get; set; }

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public DateTime? ModificadoEn { get; set; }

    public string? ModificadoPor { get; set; }

    public List<Contingente> Contingentes { get; set; } = new();

    public List<ExcepcionPrecio> Excepciones { get; set; } = new();
}
