using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTiposExcepcionYDiscapacidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CertificadoDiscapacidad",
                table: "Ninos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DiscapacidadDetalle",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TieneDiscapacidad",
                table: "Ninos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TipoExcepcionId",
                table: "Inscripciones",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoExcepcionId",
                table: "ExcepcionesPrecio",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TiposExcepcion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Categoria = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposExcepcion", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inscripciones_TipoExcepcionId",
                table: "Inscripciones",
                column: "TipoExcepcionId");

            migrationBuilder.CreateIndex(
                name: "IX_ExcepcionesPrecio_TipoExcepcionId",
                table: "ExcepcionesPrecio",
                column: "TipoExcepcionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExcepcionesPrecio_TiposExcepcion_TipoExcepcionId",
                table: "ExcepcionesPrecio",
                column: "TipoExcepcionId",
                principalTable: "TiposExcepcion",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Inscripciones_TiposExcepcion_TipoExcepcionId",
                table: "Inscripciones",
                column: "TipoExcepcionId",
                principalTable: "TiposExcepcion",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExcepcionesPrecio_TiposExcepcion_TipoExcepcionId",
                table: "ExcepcionesPrecio");

            migrationBuilder.DropForeignKey(
                name: "FK_Inscripciones_TiposExcepcion_TipoExcepcionId",
                table: "Inscripciones");

            migrationBuilder.DropTable(
                name: "TiposExcepcion");

            migrationBuilder.DropIndex(
                name: "IX_Inscripciones_TipoExcepcionId",
                table: "Inscripciones");

            migrationBuilder.DropIndex(
                name: "IX_ExcepcionesPrecio_TipoExcepcionId",
                table: "ExcepcionesPrecio");

            migrationBuilder.DropColumn(
                name: "CertificadoDiscapacidad",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "DiscapacidadDetalle",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "TieneDiscapacidad",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "TipoExcepcionId",
                table: "Inscripciones");

            migrationBuilder.DropColumn(
                name: "TipoExcepcionId",
                table: "ExcepcionesPrecio");
        }
    }
}
