using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFormaPagoMovimiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FormaPago",
                table: "MovimientosCaja",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormaPago",
                table: "MovimientosCaja");
        }
    }
}
