using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wirehouse2B.Migrations
{
    /// <inheritdoc />
    public partial class Updated18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LotId",
                table: "Boxes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Lots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lots", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Boxes_LotId",
                table: "Boxes",
                column: "LotId");

            migrationBuilder.AddForeignKey(
                name: "FK_Boxes_Lots_LotId",
                table: "Boxes",
                column: "LotId",
                principalTable: "Lots",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Boxes_Lots_LotId",
                table: "Boxes");

            migrationBuilder.DropTable(
                name: "Lots");

            migrationBuilder.DropIndex(
                name: "IX_Boxes_LotId",
                table: "Boxes");

            migrationBuilder.DropColumn(
                name: "LotId",
                table: "Boxes");
        }
    }
}
