using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGrupoEdad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GrupoEdadId",
                table: "Inscripciones",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GruposEdad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EdadMin = table.Column<int>(type: "int", nullable: false),
                    EdadMax = table.Column<int>(type: "int", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GruposEdad", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inscripciones_GrupoEdadId",
                table: "Inscripciones",
                column: "GrupoEdadId");

            migrationBuilder.AddForeignKey(
                name: "FK_Inscripciones_GruposEdad_GrupoEdadId",
                table: "Inscripciones",
                column: "GrupoEdadId",
                principalTable: "GruposEdad",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inscripciones_GruposEdad_GrupoEdadId",
                table: "Inscripciones");

            migrationBuilder.DropTable(
                name: "GruposEdad");

            migrationBuilder.DropIndex(
                name: "IX_Inscripciones_GrupoEdadId",
                table: "Inscripciones");

            migrationBuilder.DropColumn(
                name: "GrupoEdadId",
                table: "Inscripciones");
        }
    }
}
