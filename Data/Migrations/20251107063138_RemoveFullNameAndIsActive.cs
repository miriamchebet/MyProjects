using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EMS.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFullNameAndIsActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Units_Blocks_BlockID",
                table: "Units");

            migrationBuilder.RenameColumn(
                name: "BlockID",
                table: "Units",
                newName: "BlockId");

            migrationBuilder.RenameIndex(
                name: "IX_Units_BlockID",
                table: "Units",
                newName: "IX_Units_BlockId");

            migrationBuilder.AddForeignKey(
                name: "FK_Units_Blocks_BlockId",
                table: "Units",
                column: "BlockId",
                principalTable: "Blocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Units_Blocks_BlockId",
                table: "Units");

            migrationBuilder.RenameColumn(
                name: "BlockId",
                table: "Units",
                newName: "BlockID");

            migrationBuilder.RenameIndex(
                name: "IX_Units_BlockId",
                table: "Units",
                newName: "IX_Units_BlockID");

            migrationBuilder.AddForeignKey(
                name: "FK_Units_Blocks_BlockID",
                table: "Units",
                column: "BlockID",
                principalTable: "Blocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
