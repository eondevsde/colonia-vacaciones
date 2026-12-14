using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Data.Sindicato;

/// <summary>Socio titular (vista de solo lectura de fotos_.maesoc).</summary>
[Table("maesoc", Schema = "fotos_")]
[Keyless]
public class MaeSoc
{
    [Column("MAESOC_CUIL")] public double Cuil { get; set; }
    [Column("MAESOC_CUIL_STR")] public string? CuilStr { get; set; }
    [Column("MAESOC_APELLIDO")] public string Apellido { get; set; } = "";
    [Column("MAESOC_NOMBRE")] public string Nombre { get; set; } = "";
    [Column("MAESOC_TEL")] public string? Tel { get; set; }
    [Column("MAESOC_TELCEL")] public string? TelCel { get; set; }
    [Column("MAESOC_FECHANAC")] public DateTime? FechaNac { get; set; }
    [Column("MAESOC_TIPODOC")] public int TipoDoc { get; set; }
    [Column("MAESOC_NRODOC")] public string? NroDoc { get; set; }
    [Column("MAESOC_SEXO")] public string? Sexo { get; set; }
    [Column("MAESOC_BARRIO")] public string? Barrio { get; set; }
    [Column("MAESOC_CALLE")] public string? Calle { get; set; }
    [Column("MAESOC_NROCALLE")] public string? NroCalle { get; set; }
    [Column("MAESOC_PISO")] public string? Piso { get; set; }
    [Column("MAESOC_DTO")] public string? Dto { get; set; }
    [Column("MAESOC_CODPOS")] public string? CodPos { get; set; }
    [Column("MAESOC_EMAIL")] public string? Email { get; set; }
    [Column("MAESOC_ESTADO")] public int? Estado { get; set; }
    [Column("MAESOC_NROAFIL")] public string? NroAfil { get; set; }
}
