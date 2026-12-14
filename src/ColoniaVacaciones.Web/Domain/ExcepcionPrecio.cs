namespace ColoniaVacaciones.Web.Domain;

/// <summary>Rebaja de precio (hasta el 100%) para un usuario puntual, por evento.</summary>
public class ExcepcionPrecio
{
    public int Id { get; set; }

    public int EventoId { get; set; }

    public Evento Evento { get; set; } = null!;

    public TipoSujetoExcepcion TipoSujeto { get; set; }

    /// <summary>CUIL del socio titular (cuando TipoSujeto == Socio).</summary>
    public string? SocioCuil { get; set; }

    /// <summary>Particular beneficiario (cuando TipoSujeto == Particular).</summary>
    public int? ParticularId { get; set; }

    public Particular? Particular { get; set; }

    /// <summary>0 a 100. 100 = totalidad.</summary>
    public decimal PorcentajeDescuento { get; set; }

    /// <summary>Tipo parametrizado de la excepción (para estadísticas).</summary>
    public int? TipoExcepcionId { get; set; }

    public TipoExcepcionCatalogo? TipoExcepcion { get; set; }

    public string? Motivo { get; set; }

    public bool Activo { get; set; } = true;
}
