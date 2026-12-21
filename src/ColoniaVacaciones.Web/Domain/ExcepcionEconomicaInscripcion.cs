namespace ColoniaVacaciones.Web.Domain;

/// <summary>
/// Autorización económica individual para una inscripción. El monto final se fija
/// entre $0 y el precio máximo vigente y queda auditado con su historial.
/// </summary>
public class ExcepcionEconomicaInscripcion
{
    public int Id { get; set; }

    public int InscripcionId { get; set; }

    public Inscripcion Inscripcion { get; set; } = null!;

    /// <summary>Precio de lista/máximo vigente al momento de autorizar.</summary>
    public decimal PrecioLista { get; set; }

    /// <summary>Importe final autorizado para la inscripción.</summary>
    public decimal MontoAutorizado { get; set; }

    /// <summary>Diferencia entre el precio de lista y el monto autorizado.</summary>
    public decimal MontoBonificado { get; set; }

    public string Motivo { get; set; } = "";

    public string UsuarioAutorizanteId { get; set; } = "";

    public string NombreAutorizante { get; set; } = "";

    public DateTime FechaAutorizacion { get; set; } = DateTime.Now;

    /// <summary>Solo una excepción puede estar vigente por inscripción.</summary>
    public bool Vigente { get; set; } = true;

    public decimal? MontoCobrado { get; set; }

    public DateTime? FechaCobro { get; set; }

    public FormaPago? FormaPago { get; set; }

    public int? MovimientoCajaId { get; set; }

    public MovimientoCaja? MovimientoCaja { get; set; }

    public int? TipoExcepcionId { get; set; }

    public TipoExcepcionCatalogo? TipoExcepcion { get; set; }
}
