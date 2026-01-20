using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMS.Data.Migrations
{
    /// <inheritdoc />
    public partial class NewBlocksUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Block",
                table: "Units");

            migrationBuilder.AddColumn<int>(
                name: "BlockID",
                table: "Units",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.CreateIndex(
                name: "IX_Units_BlockID",
                table: "Units",
                column: "BlockID");

            migrationBuilder.AddForeignKey(
                name: "FK_Units_Blocks_BlockID",
                table: "Units",
                column: "BlockID",
                principalTable: "Blocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Units_Blocks_BlockID",
                table: "Units");

            migrationBuilder.DropIndex(
                name: "IX_Units_BlockID",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "BlockID",
                table: "Units");

            migrationBuilder.AddColumn<string>(
                name: "Block",
                table: "Units",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
