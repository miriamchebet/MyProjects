using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMS.Data.Migrations
{
    /// <inheritdoc />
    public partial class VisitTableModified : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Visitors_VisitorId",
                table: "Visits");

            migrationBuilder.DropTable(
                name: "Visitors");

            migrationBuilder.DropIndex(
                name: "IX_Visits_VisitorId",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "VisitorId",
                table: "Visits");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Visits",
                newName: "VisitorName");

            migrationBuilder.RenameColumn(
                name: "Purpose",
                table: "Visits",
                newName: "ReasonForVisit");

            migrationBuilder.RenameColumn(
                name: "CheckOutTime",
                table: "Visits",
                newName: "TimeOut");

            migrationBuilder.RenameColumn(
                name: "CheckInTime",
                table: "Visits",
                newName: "TimeIn");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Visits",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalId",
                table: "Visits",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Visits",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VehicleRegistrationNo",
                table: "Visits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VisitedResidentId",
                table: "Visits",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Visits_CreatedBy",
                table: "Visits",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Visits_VisitedResidentId",
                table: "Visits",
                column: "VisitedResidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_AspNetUsers_CreatedBy",
                table: "Visits",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Residents_VisitedResidentId",
                table: "Visits",
                column: "VisitedResidentId",
                principalTable: "Residents",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Visits_AspNetUsers_CreatedBy",
                table: "Visits");

            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Residents_VisitedResidentId",
                table: "Visits");

            migrationBuilder.DropIndex(
                name: "IX_Visits_CreatedBy",
                table: "Visits");

            migrationBuilder.DropIndex(
                name: "IX_Visits_VisitedResidentId",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "NationalId",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "VehicleRegistrationNo",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "VisitedResidentId",
                table: "Visits");

            migrationBuilder.RenameColumn(
                name: "VisitorName",
                table: "Visits",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "TimeOut",
                table: "Visits",
                newName: "CheckOutTime");

            migrationBuilder.RenameColumn(
                name: "TimeIn",
                table: "Visits",
                newName: "CheckInTime");

            migrationBuilder.RenameColumn(
                name: "ReasonForVisit",
                table: "Visits",
                newName: "Purpose");

            migrationBuilder.AddColumn<int>(
                name: "VisitorId",
                table: "Visits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Visitors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NationalId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visitors", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Visits_VisitorId",
                table: "Visits",
                column: "VisitorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Visitors_VisitorId",
                table: "Visits",
                column: "VisitorId",
                principalTable: "Visitors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
