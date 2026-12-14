using ColoniaVacaciones.Web.Data.Sindicato;

namespace ColoniaVacaciones.Web.Models;

/// <summary>Resultado de buscar un niño por DNI: el hijo, el socio titular y si está activo.</summary>
public class HijoBusqueda
{
    public HijoDto Hijo { get; set; } = new();
    public MaeSoc Socio { get; set; } = new();

    /// <summary>Es socio según soccen (estado 1 y no despedido).</summary>
    public bool EsSocio { get; set; }

    /// <summary>Socio activo = es socio y tiene número de socio.</summary>
    public bool SocioActivo { get; set; }
}
