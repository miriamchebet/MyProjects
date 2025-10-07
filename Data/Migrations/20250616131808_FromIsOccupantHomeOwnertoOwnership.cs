using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMS.Data.Migrations
{
    /// <inheritdoc />
    public partial class FromIsOccupantHomeOwnertoOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOccupant",
                table: "Owners");

            migrationBuilder.AddColumn<bool>(
                name: "IsOccupant",
                table: "Ownership",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOccupant",
                table: "Ownership");

            migrationBuilder.AddColumn<bool>(
                name: "IsOccupant",
                table: "Owners",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
