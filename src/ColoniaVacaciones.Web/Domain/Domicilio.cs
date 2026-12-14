namespace ColoniaVacaciones.Web.Domain;

/// <summary>Dirección parametrizada: barrio, calle, número, manzana, lote, piso, dpto, edificio.</summary>
public class Domicilio
{
    public int Id { get; set; }

    public int BarrioId { get; set; }

    public Barrio Barrio { get; set; } = null!;

    public string Calle { get; set; } = "";

    public string? Numero { get; set; }

    public string? Manzana { get; set; }

    public string? Lote { get; set; }

    public string? Piso { get; set; }

    public string? Dpto { get; set; }

    public string? Edificio { get; set; }

    public string? Referencia { get; set; }
}
