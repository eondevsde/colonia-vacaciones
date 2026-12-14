using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPrecioParticularContingente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PrecioParticular",
                table: "Contingentes",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrecioParticular",
                table: "Contingentes");
        }
    }
}
