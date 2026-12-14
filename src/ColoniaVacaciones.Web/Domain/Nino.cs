namespace ColoniaVacaciones.Web.Domain;

/// <summary>El menor inscripto. Puede ser hijo de socio (datos desde sindicato) o de particular.</summary>
public class Nino
{
    public int Id { get; set; }

    public OrigenNino Origen { get; set; }

    /// <summary>CUIL del socio titular (cuando Origen == Socio).</summary>
    public string? SocioCuil { get; set; }

    /// <summary>MAEFLIA_CODFLIAR del hijo en el sindicato (cuando Origen == Socio). Sirve para la foto.</summary>
    public long? SocioCodFamiliar { get; set; }

    public int? ParticularId { get; set; }

    public Particular? Particular { get; set; }

    public string Apellido { get; set; } = "";

    public string Nombre { get; set; } = "";

    public string? TipoDoc { get; set; }

    public string? NumDoc { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public string? Sexo { get; set; }

    /// <summary>Barrio del domicilio (snapshot al inscribir; se usa para agrupar el transporte).</summary>
    public string? Barrio { get; set; }

    /// <summary>Barrio normalizado de la tabla Barrios (para agrupar transporte de forma confiable).</summary>
    public int? BarrioId { get; set; }

    /// <summary>Localidad del domicilio (La Banda, Santiago del Estero, etc.).</summary>
    public string? Localidad { get; set; }

    /// <summary>Talla de remera del niño/a.</summary>
    public string? TallaRemera { get; set; }

    /// <summary>Domicilio detallado del niño.</summary>
    public string? Calle { get; set; }

    public string? Numero { get; set; }

    public string? Manzana { get; set; }

    public string? Lote { get; set; }

    public string? Piso { get; set; }

    public string? Dpto { get; set; }

    public string? Edificio { get; set; }

    public string? Referencia { get; set; }

    /// <summary>Teléfonos de contacto de los padres.</summary>
    public string? TelefonoPadre { get; set; }

    public string? TelefonoMadre { get; set; }

    /// <summary>Coordenadas del domicilio (para transporte y mapa).</summary>
    public double? Latitud { get; set; }

    public double? Longitud { get; set; }

    /// <summary>Ficha personal del Sindicato: diabético / asmático / alérgico / otra enfermedad / medicado.</summary>
    public bool EsDiabetico { get; set; }

    public bool EsAsmatico { get; set; }

    public bool EsAlergico { get; set; }

    public bool TieneOtraEnfermedad { get; set; }

    public string? OtraEnfermedadDetalle { get; set; }

    public bool EstaMedicado { get; set; }

    public string? MedicacionDetalle { get; set; }

    /// <summary>Horario de la dosis del medicamento (ej. "12:00" o "cada 8 horas").</summary>
    public string? MedicacionHorario { get; set; }

    /// <summary>Cantidad de dosis indicada (ej. "1 comprimido", "5 ml").</summary>
    public string? MedicacionDosis { get; set; }

    /// <summary>Si el niño/a usa anteojos.</summary>
    public bool UsaAnteojos { get; set; }

    /// <summary>Firma digital de la ficha (imagen PNG) y metadatos.</summary>
    public byte[]? Firma { get; set; }

    public DateTime? FirmadoEn { get; set; }

    public string? FirmadoPor { get; set; }

    /// <summary>Foto solo para particulares (los socios se traen del file server por codFamiliar).</summary>
    public byte[]? Foto { get; set; }

    public bool NoSabeNadar { get; set; }

    public string? Alergias { get; set; }

    public string? ObservacionesMedicas { get; set; }

    /// <summary>Ficha médica ampliada.</summary>
    public string? GrupoSanguineo { get; set; }

    public string? ObraSocial { get; set; }

    /// <summary>¿Tiene alguna capacidad diferente / discapacidad? (para estadísticas y cuidados).</summary>
    public bool TieneDiscapacidad { get; set; }

    /// <summary>Detalle de la discapacidad o capacidad diferente.</summary>
    public string? DiscapacidadDetalle { get; set; }

    /// <summary>¿Posee certificado de discapacidad?</summary>
    public bool CertificadoDiscapacidad { get; set; }

    /// <summary>Certificado médico / autorización subida (imagen o PDF).</summary>
    public byte[]? CertificadoMedico { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public List<Inscripcion> Inscripciones { get; set; } = new();

    public List<NinoEnfermedad> Enfermedades { get; set; } = new();
}
