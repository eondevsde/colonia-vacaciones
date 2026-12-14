using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddComprobantePago : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ComprobantePagoId",
                table: "Inscripciones",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ComprobantesPago",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventoId = table.Column<int>(type: "int", nullable: false),
                    TitularNombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TitularDni = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArchivoNombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Archivo = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    SubidoEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComprobantesPago", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComprobantesPago_Eventos_EventoId",
                        column: x => x.EventoId,
                        principalTable: "Eventos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inscripciones_ComprobantePagoId",
                table: "Inscripciones",
                column: "ComprobantePagoId");

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesPago_EventoId",
                table: "ComprobantesPago",
                column: "EventoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inscripciones_ComprobantesPago_ComprobantePagoId",
                table: "Inscripciones",
                column: "ComprobantePagoId",
                principalTable: "ComprobantesPago",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inscripciones_ComprobantesPago_ComprobantePagoId",
                table: "Inscripciones");

            migrationBuilder.DropTable(
                name: "ComprobantesPago");

            migrationBuilder.DropIndex(
                name: "IX_Inscripciones_ComprobantePagoId",
                table: "Inscripciones");

            migrationBuilder.DropColumn(
                name: "ComprobantePagoId",
                table: "Inscripciones");
        }
    }
}
