using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wirehouse2B.Migrations
{
    /// <inheritdoc />
    public partial class Updated12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Boxid",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Boxes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    transferId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Boxes", x => x.id);
                    table.ForeignKey(
                        name: "FK_Boxes_Transfers_transferId",
                        column: x => x.transferId,
                        principalTable: "Transfers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Items_Boxid",
                table: "Items",
                column: "Boxid");

            migrationBuilder.CreateIndex(
                name: "IX_Boxes_transferId",
                table: "Boxes",
                column: "transferId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Boxes_Boxid",
                table: "Items",
                column: "Boxid",
                principalTable: "Boxes",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Boxes_Boxid",
                table: "Items");

            migrationBuilder.DropTable(
                name: "Boxes");

            migrationBuilder.DropIndex(
                name: "IX_Items_Boxid",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Boxid",
                table: "Items");
        }
    }
}
