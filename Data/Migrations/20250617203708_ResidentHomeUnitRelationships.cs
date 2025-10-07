using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMS.Data.Migrations
{
    /// <inheritdoc />
    public partial class ResidentHomeUnitRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Residents_AspNetUsers_CreatedBy",
                table: "Residents");

            migrationBuilder.AddColumn<int>(
                name: "PrincipalResidentId",
                table: "Units",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Residents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrincipal",
                table: "Residents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Units_PrincipalResidentId",
                table: "Units",
                column: "PrincipalResidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Residents_AspNetUsers_CreatedBy",
                table: "Residents",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Units_Residents_PrincipalResidentId",
                table: "Units",
                column: "PrincipalResidentId",
                principalTable: "Residents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Residents_AspNetUsers_CreatedBy",
                table: "Residents");

            migrationBuilder.DropForeignKey(
                name: "FK_Units_Residents_PrincipalResidentId",
                table: "Units");

            migrationBuilder.DropIndex(
                name: "IX_Units_PrincipalResidentId",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "PrincipalResidentId",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "IsPrincipal",
                table: "Residents");

            migrationBuilder.AddForeignKey(
                name: "FK_Residents_AspNetUsers_CreatedBy",
                table: "Residents",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
