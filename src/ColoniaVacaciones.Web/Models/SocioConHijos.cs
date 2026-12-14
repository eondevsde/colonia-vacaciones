using ColoniaVacaciones.Web.Data.Sindicato;

namespace ColoniaVacaciones.Web.Models;

/// <summary>Un socio (titular) con sus hijos, para mostrar el árbol titular → hijos.</summary>
public class SocioConHijos
{
    public MaeSoc Socio { get; set; } = new();
    public bool EsSocio { get; set; }
    public bool SocioActivo { get; set; }
    public List<HijoDto> Hijos { get; set; } = new();
}
