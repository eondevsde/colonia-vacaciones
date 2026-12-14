using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBarrioIdNino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BarrioId",
                table: "Ninos",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BarrioId",
                table: "Ninos");
        }
    }
}
