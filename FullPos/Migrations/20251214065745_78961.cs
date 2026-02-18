using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FullPos.Migrations
{
    /// <inheritdoc />
    public partial class _78961 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_PurchaseInvoices_PurchaseInvoiceId",
                table: "Payments");

            migrationBuilder.AddColumn<int>(
                name: "PurchaseInvoiceId1",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PurchaseInvoiceId1",
                table: "Payments",
                column: "PurchaseInvoiceId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_PurchaseInvoices_PurchaseInvoiceId",
                table: "Payments",
                column: "PurchaseInvoiceId",
                principalTable: "PurchaseInvoices",
                principalColumn: "PurchaseInvoiceId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_PurchaseInvoices_PurchaseInvoiceId1",
                table: "Payments",
                column: "PurchaseInvoiceId1",
                principalTable: "PurchaseInvoices",
                principalColumn: "PurchaseInvoiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_PurchaseInvoices_PurchaseInvoiceId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_PurchaseInvoices_PurchaseInvoiceId1",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_PurchaseInvoiceId1",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "PurchaseInvoiceId1",
                table: "Payments");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_PurchaseInvoices_PurchaseInvoiceId",
                table: "Payments",
                column: "PurchaseInvoiceId",
                principalTable: "PurchaseInvoices",
                principalColumn: "PurchaseInvoiceId");
        }
    }
}
