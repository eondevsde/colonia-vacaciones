using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFichaMedicaNino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "CertificadoMedico",
                table: "Ninos",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GrupoSanguineo",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObraSocial",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CertificadoMedico",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "GrupoSanguineo",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "ObraSocial",
                table: "Ninos");
        }
    }
}
