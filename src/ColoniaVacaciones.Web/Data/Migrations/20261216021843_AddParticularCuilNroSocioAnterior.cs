using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddParticularCuilNroSocioAnterior : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NumDoc",
                table: "Particulares",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cuil",
                table: "Particulares",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NroSocioAnterior",
                table: "Particulares",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NumDoc",
                table: "Ninos",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Particulares_NumDoc",
                table: "Particulares",
                column: "NumDoc");

            migrationBuilder.CreateIndex(
                name: "IX_Ninos_NumDoc",
                table: "Ninos",
                column: "NumDoc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Particulares_NumDoc",
                table: "Particulares");

            migrationBuilder.DropIndex(
                name: "IX_Ninos_NumDoc",
                table: "Ninos");

            migrationBuilder.DropColumn(
                name: "Cuil",
                table: "Particulares");

            migrationBuilder.DropColumn(
                name: "NroSocioAnterior",
                table: "Particulares");

            migrationBuilder.AlterColumn<string>(
                name: "NumDoc",
                table: "Particulares",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NumDoc",
                table: "Ninos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
