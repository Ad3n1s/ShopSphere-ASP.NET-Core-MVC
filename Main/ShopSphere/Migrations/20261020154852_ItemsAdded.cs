using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeFlamurat.Migrations
{
    /// <inheritdoc />
    public partial class ItemsAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Item_categories_CategorieId",
                table: "Item");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Item",
                table: "Item");

            migrationBuilder.RenameTable(
                name: "Item",
                newName: "items");

            migrationBuilder.RenameIndex(
                name: "IX_Item_CategorieId",
                table: "items",
                newName: "IX_items_CategorieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_items",
                table: "items",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_items_categories_CategorieId",
                table: "items",
                column: "CategorieId",
                principalTable: "categories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_items_categories_CategorieId",
                table: "items");

            migrationBuilder.DropPrimaryKey(
                name: "PK_items",
                table: "items");

            migrationBuilder.RenameTable(
                name: "items",
                newName: "Item");

            migrationBuilder.RenameIndex(
                name: "IX_items_CategorieId",
                table: "Item",
                newName: "IX_Item_CategorieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Item",
                table: "Item",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Item_categories_CategorieId",
                table: "Item",
                column: "CategorieId",
                principalTable: "categories",
                principalColumn: "Id");
        }
    }
}
