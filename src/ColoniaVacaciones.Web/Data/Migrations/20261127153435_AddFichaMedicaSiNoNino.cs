using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFichaMedicaSiNoNino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsAlergico",
                table: "Ninos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EsAsmatico",
                table: "Ninos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EsDiabetico",
                table: "Ninos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EstaMedicado",
                table: "Ninos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MedicacionDetalle",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtraEnfermedadDetalle",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TieneOtraEnfermedad",
                table: "Ninos",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EsAlergico",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "EsAsmatico",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "EsDiabetico",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "EstaMedicado",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "MedicacionDetalle",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "OtraEnfermedadDetalle",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "TieneOtraEnfermedad",
                table: "Ninos");
        }
    }
}
