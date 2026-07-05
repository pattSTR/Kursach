using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RelaxMassage.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Masters",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Masters_UserId",
                table: "Masters",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Masters_AspNetUsers_UserId",
                table: "Masters",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Masters_AspNetUsers_UserId",
                table: "Masters");

            migrationBuilder.DropIndex(
                name: "IX_Masters_UserId",
                table: "Masters");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Masters");
        }
    }
}
