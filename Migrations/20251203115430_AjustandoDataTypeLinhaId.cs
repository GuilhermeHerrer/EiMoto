using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EiMoto.Migrations
{
    /// <inheritdoc />
    public partial class AjustandoDataTypeLinhaId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Onibus_Linha_LinhaId1",
                table: "Onibus");

            migrationBuilder.DropIndex(
                name: "IX_Onibus_LinhaId1",
                table: "Onibus");

            migrationBuilder.DropColumn(
                name: "LinhaId1",
                table: "Onibus");

            migrationBuilder.AlterColumn<int>(
                name: "LinhaId",
                table: "Onibus",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Onibus_LinhaId",
                table: "Onibus",
                column: "LinhaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Onibus_Linha_LinhaId",
                table: "Onibus",
                column: "LinhaId",
                principalTable: "Linha",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Onibus_Linha_LinhaId",
                table: "Onibus");

            migrationBuilder.DropIndex(
                name: "IX_Onibus_LinhaId",
                table: "Onibus");

            migrationBuilder.AlterColumn<string>(
                name: "LinhaId",
                table: "Onibus",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "LinhaId1",
                table: "Onibus",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Onibus_LinhaId1",
                table: "Onibus",
                column: "LinhaId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Onibus_Linha_LinhaId1",
                table: "Onibus",
                column: "LinhaId1",
                principalTable: "Linha",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
