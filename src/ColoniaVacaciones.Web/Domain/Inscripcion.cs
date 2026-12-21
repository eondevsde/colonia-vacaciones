namespace ColoniaVacaciones.Web.Domain;

/// <summary>Inscripción concreta de un niño en un contingente (el Evento se deduce del contingente).</summary>
public class Inscripcion
{
    public int Id { get; set; }

    public int ContingenteId { get; set; }

    public Contingente Contingente { get; set; } = null!;

    public int NinoId { get; set; }

    public Nino Nino { get; set; } = null!;

    public bool EsSocio { get; set; }

    public decimal? PrecioFinal { get; set; }

    public EstadoInscripcion Estado { get; set; } = EstadoInscripcion.Pendiente;

    /// <summary>Si la inscripción ya fue abonada. Una inscripción puede existir sin pago.</summary>
    public EstadoPago EstadoPago { get; set; } = EstadoPago.Pendiente;

    /// <summary>Fecha en que se registró el pago (si está pagada).</summary>
    public DateTime? FechaPago { get; set; }

    /// <summary>
    /// El precio no es el de lista: se aplicó una excepción (beca, sin costo, descuento o precio especial).
    /// Sirve para distinguir un importe $0 legítimo de una inscripción que aún no tiene precio.
    /// </summary>
    public bool EsExcepcion { get; set; }

    /// <summary>Detalle de la excepción aplicada (motivo y porcentaje).</summary>
    public string? MotivoExcepcion { get; set; }

    /// <summary>Tipo parametrizado de la excepción (para estadísticas de recaudación).</summary>
    public int? TipoExcepcionId { get; set; }

    public TipoExcepcionCatalogo? TipoExcepcion { get; set; }

    /// <summary>Comprobante de transferencia adjunto por el socio (si subió uno).</summary>
    public int? ComprobantePagoId { get; set; }

    public ComprobantePago? ComprobantePago { get; set; }

    /// <summary>Autorización excepcional de edad usada al inscribir (solo Admin/Cargador).</summary>
    public int? AutorizacionEdadId { get; set; }

    public AutorizacionEdad? AutorizacionEdad { get; set; }

    public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;

    public bool EstaMedicado { get; set; }

    public string? MedicacionIndicaciones { get; set; }

    public bool EstaLastimado { get; set; }

    public string? LastimadoDetalle { get; set; }

    public string? Observaciones { get; set; }

    public int? MinibusId { get; set; }

    public Minibus? Minibus { get; set; }

    public int? OrdenSubida { get; set; }

    public DateTime? FechaAsignacionMinibus { get; set; }

    public int? GrupoEdadId { get; set; }

    public GrupoEdad? GrupoEdad { get; set; }

    public List<ExcepcionEconomicaInscripcion> ExcepcionesEconomicas { get; set; } = new();
}
