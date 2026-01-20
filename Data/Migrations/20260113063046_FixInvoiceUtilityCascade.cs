using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMS.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixInvoiceUtilityCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Invoices_UtilityChargeId",
                table: "Invoices",
                column: "UtilityChargeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_UtilityCharges_UtilityChargeId",
                table: "Invoices",
                column: "UtilityChargeId",
                principalTable: "UtilityCharges",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_UtilityCharges_UtilityChargeId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_UtilityChargeId",
                table: "Invoices");
        }
    }
}
