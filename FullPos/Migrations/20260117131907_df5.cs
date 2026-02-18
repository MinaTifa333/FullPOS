using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FullPos.Migrations
{
    /// <inheritdoc />
    public partial class df5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "OriginalUnitPrice",
                table: "InvoiceItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OriginalUnitPrice",
                table: "InvoiceItems");
        }
    }
}
