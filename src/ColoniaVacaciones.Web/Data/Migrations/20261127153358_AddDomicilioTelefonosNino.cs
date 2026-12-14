using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDomicilioTelefonosNino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Calle",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Dpto",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Edificio",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Lote",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Manzana",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Numero",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Piso",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Referencia",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelefonoMadre",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelefonoPadre",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Calle",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "Dpto",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "Edificio",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "Lote",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "Manzana",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "Numero",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "Piso",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "Referencia",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "TelefonoMadre",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "TelefonoPadre",
                table: "Ninos");
        }
    }
}
