namespace ColoniaVacaciones.Web.Domain;

/// <summary>
/// Solicitud y autorización excepcional de edad para inscribir a un niño fuera del rango
/// estándar. La autorización es por niño, evento y contingente; la otorga un Admin.
/// </summary>
public class AutorizacionEdad
{
    public int Id { get; set; }

    public int EventoId { get; set; }

    public Evento? Evento { get; set; }

    public int ContingenteId { get; set; }

    public Contingente? Contingente { get; set; }

    public int? NinoId { get; set; }

    public Nino? Nino { get; set; }

    public string NinoApellido { get; set; } = "";

    public string NinoNombre { get; set; } = "";

    public string? NinoDni { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    /// <summary>Edad en años cumplidos al inicio del contingente.</summary>
    public int EdadAlInicio { get; set; }

    /// <summary>Condición al solicitar la excepción: true = Socio, false = Particular.</summary>
    public bool EsSocio { get; set; }

    /// <summary>Condición del padre/tutor al solicitar: true = Socio, false = Particular.</summary>
    public bool EsSocioTitular { get; set; }

    public TipoExcepcionEdad Tipo { get; set; }

    public EstadoAutorizacionEdad Estado { get; set; } = EstadoAutorizacionEdad.Pendiente;

    public string SolicitadoPorUserId { get; set; } = "";

    public string SolicitadoPorNombre { get; set; } = "";

    public DateTime FechaSolicitud { get; set; } = DateTime.Now;

    public string? ResueltoPorUserId { get; set; }

    public string? ResueltoPorNombre { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public string? Observaciones { get; set; }
}
