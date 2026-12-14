using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeFlamurat.Migrations
{
    /// <inheritdoc />
    public partial class FinalChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_items_categories_CategorieId",
                table: "items");

            migrationBuilder.AlterColumn<int>(
                name: "CategorieId",
                table: "items",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_items_categories_CategorieId",
                table: "items",
                column: "CategorieId",
                principalTable: "categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_items_categories_CategorieId",
                table: "items");

            migrationBuilder.AlterColumn<int>(
                name: "CategorieId",
                table: "items",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_items_categories_CategorieId",
                table: "items",
                column: "CategorieId",
                principalTable: "categories",
                principalColumn: "Id");
        }
    }
}
