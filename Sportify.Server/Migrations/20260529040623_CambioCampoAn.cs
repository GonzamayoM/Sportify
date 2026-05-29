using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sportify.Server.Migrations
{
    /// <inheritdoc />
    public partial class CambioCampoAn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Anotados_Usuarios_ClaseRealId",
                table: "Anotados");

            migrationBuilder.AddForeignKey(
                name: "FK_Anotados_ClaseReales_ClaseRealId",
                table: "Anotados",
                column: "ClaseRealId",
                principalTable: "ClaseReales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Anotados_ClaseReales_ClaseRealId",
                table: "Anotados");

            migrationBuilder.AddForeignKey(
                name: "FK_Anotados_Usuarios_ClaseRealId",
                table: "Anotados",
                column: "ClaseRealId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
