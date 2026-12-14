using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class MedicacionHorarioDosis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MedicacionDosis",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedicacionHorario",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MedicacionDosis",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "MedicacionHorario",
                table: "Ninos");
        }
    }
}
