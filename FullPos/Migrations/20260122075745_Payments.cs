using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FullPos.Migrations
{
    /// <inheritdoc />
    public partial class Payments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "OnlineOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentNote",
                table: "OnlineOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentSubmittedAt",
                table: "OnlineOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionReference",
                table: "OnlineOrders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "OnlineOrders");

            migrationBuilder.DropColumn(
                name: "PaymentNote",
                table: "OnlineOrders");

            migrationBuilder.DropColumn(
                name: "PaymentSubmittedAt",
                table: "OnlineOrders");

            migrationBuilder.DropColumn(
                name: "TransactionReference",
                table: "OnlineOrders");
        }
    }
}
