using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wirehouse2B.Migrations
{
    /// <inheritdoc />
    public partial class Updated10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Transfers_pickingId",
                table: "Transfers",
                column: "pickingId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Pickings_pickingId",
                table: "Transfers",
                column: "pickingId",
                principalTable: "Pickings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Pickings_pickingId",
                table: "Transfers");

            migrationBuilder.DropIndex(
                name: "IX_Transfers_pickingId",
                table: "Transfers");
        }
    }
}
