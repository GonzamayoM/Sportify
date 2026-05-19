using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sportify.Server.Migrations
{
    /// <inheritdoc />
    public partial class ArreglarClaseRealEnH : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClaseHistorial_Usuarios_ClaseRealId",
                table: "ClaseHistorial");

            migrationBuilder.AddForeignKey(
                name: "FK_ClaseHistorial_ClaseReales_ClaseRealId",
                table: "ClaseHistorial",
                column: "ClaseRealId",
                principalTable: "ClaseReales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClaseHistorial_ClaseReales_ClaseRealId",
                table: "ClaseHistorial");

            migrationBuilder.AddForeignKey(
                name: "FK_ClaseHistorial_Usuarios_ClaseRealId",
                table: "ClaseHistorial",
                column: "ClaseRealId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
