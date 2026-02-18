using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FullPos.Migrations
{
    /// <inheritdoc />
    public partial class ASJN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BuyGetEndDate",
                table: "Products",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BuyGetIsActive",
                table: "Products",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "BuyGetStartDate",
                table: "Products",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BuyQuantity",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GetFreeQuantity",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "HasBuyGetOffer",
                table: "Products",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuyGetEndDate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "BuyGetIsActive",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "BuyGetStartDate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "BuyQuantity",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "GetFreeQuantity",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "HasBuyGetOffer",
                table: "Products");
        }
    }
}
