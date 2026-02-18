using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FullPos.Migrations
{
    /// <inheritdoc />
    public partial class df : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FreeItemsCount",
                table: "OnlineOrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OriginalQuantity",
                table: "OnlineOrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalUnitPrice",
                table: "OnlineOrderItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PromotionNote",
                table: "OnlineOrderItems",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FreeItemsCount",
                table: "OnlineOrderItems");

            migrationBuilder.DropColumn(
                name: "OriginalQuantity",
                table: "OnlineOrderItems");

            migrationBuilder.DropColumn(
                name: "OriginalUnitPrice",
                table: "OnlineOrderItems");

            migrationBuilder.DropColumn(
                name: "PromotionNote",
                table: "OnlineOrderItems");
        }
    }
}
