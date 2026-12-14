namespace ColoniaVacaciones.Web.Domain;

/// <summary>
/// Comprobante de transferencia que sube el socio para acreditar el pago.
/// Se guarda en la base y el cajero lo puede ver antes de confirmar el cobro.
/// </summary>
public class ComprobantePago
{
    public int Id { get; set; }

    public int EventoId { get; set; }

    public Evento Evento { get; set; } = null!;

    public string? TitularNombre { get; set; }

    public string? TitularDni { get; set; }

    public string? ArchivoNombre { get; set; }

    public string? ContentType { get; set; }

    public byte[] Archivo { get; set; } = Array.Empty<byte>();

    public DateTime SubidoEn { get; set; } = DateTime.Now;

    public List<Inscripcion> Inscripciones { get; set; } = new();
}
