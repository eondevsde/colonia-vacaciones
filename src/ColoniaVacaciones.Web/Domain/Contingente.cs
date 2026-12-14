namespace ColoniaVacaciones.Web.Domain;

/// <summary>Un turno/contingente dentro de un Evento, con su cupo máximo.</summary>
public class Contingente
{
    public int Id { get; set; }

    public int EventoId { get; set; }

    public Evento Evento { get; set; } = null!;

    public string Nombre { get; set; } = "";

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public int CupoMaximo { get; set; }

    /// <summary>Precio base de la inscripción en este contingente (socios).</summary>
    public decimal Precio { get; set; }

    /// <summary>
    /// Precio para inscripciones de particulares (no socios) en este contingente.
    /// Si es <c>null</c> o 0, se usa <see cref="Precio"/>.
    /// </summary>
    public decimal? PrecioParticular { get; set; }

    public EstadoContingente Estado { get; set; } = EstadoContingente.Activo;

    public List<Inscripcion> Inscripciones { get; set; } = new();
}
