using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Brud_Application.Server.Migrations
{
    /// <inheritdoc />
    public partial class MakeProIdIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_productSizes_Products_Pro_id",
                table: "productSizes");

            migrationBuilder.RenameColumn(
                name: "Pro_id",
                table: "productSizes",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_productSizes_Pro_id",
                table: "productSizes",
                newName: "IX_productSizes_ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_productSizes_Products_ProductId",
                table: "productSizes",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Pro_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_productSizes_Products_ProductId",
                table: "productSizes");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "productSizes",
                newName: "Pro_id");

            migrationBuilder.RenameIndex(
                name: "IX_productSizes_ProductId",
                table: "productSizes",
                newName: "IX_productSizes_Pro_id");

            migrationBuilder.AddForeignKey(
                name: "FK_productSizes_Products_Pro_id",
                table: "productSizes",
                column: "Pro_id",
                principalTable: "Products",
                principalColumn: "Pro_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
