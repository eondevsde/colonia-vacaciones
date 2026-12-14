using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Data.Sindicato;

/// <summary>Familiar / hijo (vista de solo lectura de fotos_.maeflia).</summary>
[Table("maeflia", Schema = "fotos_")]
[Keyless]
public class MaeFlia
{
    [Column("MAEFLIA_CODFLIAR")] public long CodFliar { get; set; }
    [Column("MAEFLIA_NRODOC")] public long NroDoc { get; set; }
    [Column("MAEFLIA_TIPODOC")] public int TipoDoc { get; set; }
    [Column("MAEFLIA_APELLIDO")] public string Apellido { get; set; } = "";
    [Column("MAEFLIA_NOMBRE")] public string Nombre { get; set; } = "";
    [Column("MAEFLIA_FECNAC")] public DateTime? FecNac { get; set; }
    [Column("MAEFLIA_SEXO")] public string? Sexo { get; set; }
    [Column("MAEFLIA_DISCAPAC")] public byte? Discapac { get; set; }
    [Column("MAEFLIA_ESTUDIA")] public byte? Estudia { get; set; }
    [Column("MAEFLIA_OBSERV")] public string? Observ { get; set; }
}
