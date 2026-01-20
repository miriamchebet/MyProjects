using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMS.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixInvoiceUtilityOneToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_UtilityCharges_UtilityChargeId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_UtilityChargeId",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "UtilityChargeId",
                table: "Invoices");

            migrationBuilder.CreateIndex(
                name: "IX_UtilityCharges_InvoiceId",
                table: "UtilityCharges",
                column: "InvoiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_UtilityCharges_Invoices_InvoiceId",
                table: "UtilityCharges",
                column: "InvoiceId",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UtilityCharges_Invoices_InvoiceId",
                table: "UtilityCharges");

            migrationBuilder.DropIndex(
                name: "IX_UtilityCharges_InvoiceId",
                table: "UtilityCharges");

            migrationBuilder.AddColumn<int>(
                name: "UtilityChargeId",
                table: "Invoices",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
    }
}
