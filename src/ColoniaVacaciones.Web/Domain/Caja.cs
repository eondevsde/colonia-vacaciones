namespace ColoniaVacaciones.Web.Domain;

public enum EstadoCaja { Cerrada = 0, Abierta = 1 }

public enum FormaPago { Efectivo = 0, Transferencia = 1 }

/// <summary>Caja diaria de un usuario (apertura y cierre para rendir al final del día).</summary>
public class Caja
{
    public int Id { get; set; }

    public string UsuarioId { get; set; } = "";

    public string UsuarioNombre { get; set; } = "";

    public DateTime FechaApertura { get; set; } = DateTime.Now;

    public decimal MontoInicial { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal? MontoFinal { get; set; }

    public EstadoCaja Estado { get; set; } = EstadoCaja.Abierta;

    public string? Observaciones { get; set; }

    public List<MovimientoCaja> Movimientos { get; set; } = new();
}

/// <summary>Cobro registrado en una caja, con su recibo.</summary>
public class MovimientoCaja
{
    public int Id { get; set; }

    public int CajaId { get; set; }

    public Caja Caja { get; set; } = null!;

    public DateTime FechaHora { get; set; } = DateTime.Now;

    public string NumeroRecibo { get; set; } = "";

    public string Concepto { get; set; } = "";

    public decimal Monto { get; set; }

    /// <summary>Forma de pago con la que se cobró (efectivo o transferencia).</summary>
    public FormaPago FormaPago { get; set; } = FormaPago.Efectivo;

    public string? TitularNombre { get; set; }

    /// <summary>DNI del socio titular (para el recibo).</summary>
    public string? TitularDni { get; set; }

    /// <summary>Número de socio del titular (para el recibo).</summary>
    public string? TitularNroSocio { get; set; }

    public string? NinoNombre { get; set; }

    public int? InscripcionId { get; set; }

    /// <summary>Contingente al que se imputa el cobro (para estadísticas).</summary>
    public int? ContingenteId { get; set; }

    /// <summary>Evento al que pertenece el cobro (para estadísticas).</summary>
    public int? EventoId { get; set; }

    /// <summary>Comprobante de transferencia que respalda el cobro (si corresponde).</summary>
    public int? ComprobantePagoId { get; set; }

    public ComprobantePago? ComprobantePago { get; set; }

    /// <summary>Marca los movimientos originados por una excepción económica.</summary>
    public bool EsExcepcionEconomica { get; set; }

    /// <summary>Parte bonificada, que no representa dinero cobrado.</summary>
    public decimal MontoBonificado { get; set; }

    /// <summary>Precio de lista del movimiento cuando corresponde a una excepción.</summary>
    public decimal? PrecioLista { get; set; }
}
