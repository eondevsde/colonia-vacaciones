using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddExcepcionEconomicaInscripcion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsExcepcionEconomica",
                table: "MovimientosCaja",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoBonificado",
                table: "MovimientosCaja",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioLista",
                table: "MovimientosCaja",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReflejarExcepcionesEnCaja",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateTable(
                name: "ExcepcionesEconomicasInscripcion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InscripcionId = table.Column<int>(type: "int", nullable: false),
                    PrecioLista = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MontoAutorizado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MontoBonificado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsuarioAutorizanteId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreAutorizante = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaAutorizacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vigente = table.Column<bool>(type: "bit", nullable: false),
                    MontoCobrado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FechaCobro = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FormaPago = table.Column<int>(type: "int", nullable: true),
                    MovimientoCajaId = table.Column<int>(type: "int", nullable: true),
                    TipoExcepcionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExcepcionesEconomicasInscripcion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExcepcionesEconomicasInscripcion_Inscripciones_InscripcionId",
                        column: x => x.InscripcionId,
                        principalTable: "Inscripciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExcepcionesEconomicasInscripcion_MovimientosCaja_MovimientoCajaId",
                        column: x => x.MovimientoCajaId,
                        principalTable: "MovimientosCaja",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ExcepcionesEconomicasInscripcion_TiposExcepcion_TipoExcepcionId",
                        column: x => x.TipoExcepcionId,
                        principalTable: "TiposExcepcion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExcepcionesEconomicasInscripcion_InscripcionId",
                table: "ExcepcionesEconomicasInscripcion",
                column: "InscripcionId",
                unique: true,
                filter: "[Vigente] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ExcepcionesEconomicasInscripcion_MovimientoCajaId",
                table: "ExcepcionesEconomicasInscripcion",
                column: "MovimientoCajaId");

            migrationBuilder.CreateIndex(
                name: "IX_ExcepcionesEconomicasInscripcion_TipoExcepcionId",
                table: "ExcepcionesEconomicasInscripcion",
                column: "TipoExcepcionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExcepcionesEconomicasInscripcion");

            migrationBuilder.DropColumn(
                name: "EsExcepcionEconomica",
                table: "MovimientosCaja");

            migrationBuilder.DropColumn(
                name: "MontoBonificado",
                table: "MovimientosCaja");

            migrationBuilder.DropColumn(
                name: "PrecioLista",
                table: "MovimientosCaja");

            migrationBuilder.DropColumn(
                name: "ReflejarExcepcionesEnCaja",
                table: "AspNetUsers");
        }
    }
}
