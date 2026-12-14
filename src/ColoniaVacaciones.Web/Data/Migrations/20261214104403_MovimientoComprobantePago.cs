using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class MovimientoComprobantePago : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ComprobantePagoId",
                table: "MovimientosCaja",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_ComprobantePagoId",
                table: "MovimientosCaja",
                column: "ComprobantePagoId");

            migrationBuilder.AddForeignKey(
                name: "FK_MovimientosCaja_ComprobantesPago_ComprobantePagoId",
                table: "MovimientosCaja",
                column: "ComprobantePagoId",
                principalTable: "ComprobantesPago",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MovimientosCaja_ComprobantesPago_ComprobantePagoId",
                table: "MovimientosCaja");

            migrationBuilder.DropIndex(
                name: "IX_MovimientosCaja_ComprobantePagoId",
                table: "MovimientosCaja");

            migrationBuilder.DropColumn(
                name: "ComprobantePagoId",
                table: "MovimientosCaja");
        }
    }
}
