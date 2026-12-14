using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Data.Sindicato;

/// <summary>Registro de socio activo/pasivo (vista de solo lectura de fotos_.soccen).</summary>
[Table("soccen", Schema = "fotos_")]
[Keyless]
public class Soccen
{
    [Column("SOCCEN_CUIL")] public double Cuil { get; set; }
    [Column("SOCCEN_ESTADO")] public byte Estado { get; set; }
    [Column("SOCCEN_DESPEDIDO")] public byte? Despedido { get; set; }
    [Column("SOCCEN_FEBAJA")] public DateTime? FeBaja { get; set; }
    [Column("SOCCEN_FEBAJACARENCIA")] public DateTime? FeBajaCarencia { get; set; }
}
