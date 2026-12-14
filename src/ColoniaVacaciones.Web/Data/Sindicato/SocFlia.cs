using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Data.Sindicato;

/// <summary>Vínculo socio → familiar (vista de solo lectura de fotos_.socflia).</summary>
[Table("socflia", Schema = "fotos_")]
[Keyless]
public class SocFlia
{
    [Column("SOCFLIA_CUIL")] public double Cuil { get; set; }
    [Column("CUIL_STR")] public string? CuilStr { get; set; }
    [Column("SOCFLIA_CODFLIAR")] public long CodFliar { get; set; }
    [Column("SOCFLIA_ESTADO")] public byte Estado { get; set; }
    [Column("SOCFLIA_PARENT")] public int Parent { get; set; }
}
