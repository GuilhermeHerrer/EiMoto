using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EiMoto.Migrations
{
    /// <inheritdoc />
    public partial class CorrigindoNomePonto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Ponto",
                newName: "Bairro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Bairro",
                table: "Ponto",
                newName: "Nome");
        }
    }
}
