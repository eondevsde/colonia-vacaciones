using ColoniaVacaciones.Web.Domain;

namespace ColoniaVacaciones.Web.Models;

/// <summary>Datos que captura el diálogo de inscripción (observaciones + contingente + enfermedades).</summary>
public class InscripcionDatos
{
    public int ContingenteId { get; set; }

    /// <summary>Autorización de excepción de edad usada (solo si corresponde).</summary>
    public int? AutorizacionEdadId { get; set; }

    public EstadoInscripcion Estado { get; set; } = EstadoInscripcion.Pendiente;

    // Persistentes del niño.
    public bool NoSabeNadar { get; set; }
    public string? Alergias { get; set; }
    public string? ObservacionesMedicas { get; set; }

    // Del momento (inscripción).
    public bool EstaMedicado { get; set; }
    public string? MedicacionIndicaciones { get; set; }
    public bool EstaLastimado { get; set; }
    public string? LastimadoDetalle { get; set; }
    public string? Observaciones { get; set; }

    public IReadOnlyCollection<int> EnfermedadIds { get; set; } = new HashSet<int>();
}
