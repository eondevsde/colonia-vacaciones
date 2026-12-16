using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColoniaVacaciones.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAutorizacionEdadEsSocio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsSocio",
                table: "AutorizacionesEdad",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EsSocio",
                table: "AutorizacionesEdad");
        }
    }
}
