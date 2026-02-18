using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FullPos.Migrations
{
    /// <inheritdoc />
    public partial class AddStockTransferLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StockTransferLogs",
                columns: table => new
                {
                    StockTransferLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    FromOutletId = table.Column<int>(type: "int", nullable: false),
                    ToOutletId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTransferLogs", x => x.StockTransferLogId);
                    table.ForeignKey(
                        name: "FK_StockTransferLogs_Outlets_FromOutletId",
                        column: x => x.FromOutletId,
                        principalTable: "Outlets",
                        principalColumn: "OutletId");
                    table.ForeignKey(
                        name: "FK_StockTransferLogs_Outlets_ToOutletId",
                        column: x => x.ToOutletId,
                        principalTable: "Outlets",
                        principalColumn: "OutletId");
                    table.ForeignKey(
                        name: "FK_StockTransferLogs_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferLogs_FromOutletId",
                table: "StockTransferLogs",
                column: "FromOutletId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferLogs_ProductId",
                table: "StockTransferLogs",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferLogs_ToOutletId",
                table: "StockTransferLogs",
                column: "ToOutletId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockTransferLogs");
        }
    }
}
