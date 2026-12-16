using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAutorizacionEdad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AutorizacionEdadId",
                table: "Inscripciones",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AutorizacionesEdad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventoId = table.Column<int>(type: "int", nullable: false),
                    ContingenteId = table.Column<int>(type: "int", nullable: false),
                    NinoId = table.Column<int>(type: "int", nullable: true),
                    NinoApellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NinoNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NinoDni = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EdadAlInicio = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    SolicitadoPorUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SolicitadoPorNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResueltoPorUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResueltoPorNombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaResolucion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutorizacionesEdad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AutorizacionesEdad_Contingentes_ContingenteId",
                        column: x => x.ContingenteId,
                        principalTable: "Contingentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AutorizacionesEdad_Eventos_EventoId",
                        column: x => x.EventoId,
                        principalTable: "Eventos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AutorizacionesEdad_Ninos_NinoId",
                        column: x => x.NinoId,
                        principalTable: "Ninos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inscripciones_AutorizacionEdadId",
                table: "Inscripciones",
                column: "AutorizacionEdadId");

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacionesEdad_ContingenteId",
                table: "AutorizacionesEdad",
                column: "ContingenteId");

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacionesEdad_EventoId_ContingenteId_Estado",
                table: "AutorizacionesEdad",
                columns: new[] { "EventoId", "ContingenteId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_AutorizacionesEdad_NinoId",
                table: "AutorizacionesEdad",
                column: "NinoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inscripciones_AutorizacionesEdad_AutorizacionEdadId",
                table: "Inscripciones",
                column: "AutorizacionEdadId",
                principalTable: "AutorizacionesEdad",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inscripciones_AutorizacionesEdad_AutorizacionEdadId",
                table: "Inscripciones");

            migrationBuilder.DropTable(
                name: "AutorizacionesEdad");

            migrationBuilder.DropIndex(
                name: "IX_Inscripciones_AutorizacionEdadId",
                table: "Inscripciones");

            migrationBuilder.DropColumn(
                name: "AutorizacionEdadId",
                table: "Inscripciones");
        }
    }
}
