using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wirehouse2B.Migrations
{
    /// <inheritdoc />
    public partial class Updated2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pickings_Warehouses_warehouseId",
                table: "Pickings");

            migrationBuilder.DropIndex(
                name: "IX_Pickings_warehouseId",
                table: "Pickings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Pickings_warehouseId",
                table: "Pickings",
                column: "warehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pickings_Warehouses_warehouseId",
                table: "Pickings",
                column: "warehouseId",
                principalTable: "Warehouses",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
