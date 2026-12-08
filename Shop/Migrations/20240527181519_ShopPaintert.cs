using Microsoft.EntityFrameworkCore.Migrations;

namespace Shop.Migrations
{
    public partial class ShopPaintert : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ShopPaintertItem",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    painterid = table.Column<int>(nullable: true),
                    price = table.Column<int>(nullable: false),
                    ShopPaintertId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopPaintertItem", x => x.id);
                    table.ForeignKey(
                        name: "FK_ShopPaintertItem_Painter_painterid",
                        column: x => x.painterid,
                        principalTable: "Painter",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShopPaintertItem_painterid",
                table: "ShopPaintertItem",
                column: "painterid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShopPaintertItem");
        }
    }
}
