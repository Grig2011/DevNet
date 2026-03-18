using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevNet.Migrations
{
    /// <inheritdoc />
    public partial class NoUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quesions_Profiles_UserId",
                table: "Quesions");

            migrationBuilder.DropIndex(
                name: "IX_Quesions_UserId",
                table: "Quesions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Quesions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Quesions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Quesions_UserId",
                table: "Quesions",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quesions_Profiles_UserId",
                table: "Quesions",
                column: "UserId",
                principalTable: "Profiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
