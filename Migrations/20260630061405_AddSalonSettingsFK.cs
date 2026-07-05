using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RelaxMassage.Migrations
{
    /// <inheritdoc />
    public partial class AddSalonSettingsFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SalonSettingsId",
                table: "Masters",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Masters_SalonSettingsId",
                table: "Masters",
                column: "SalonSettingsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Masters_SalonSettings_SalonSettingsId",
                table: "Masters",
                column: "SalonSettingsId",
                principalTable: "SalonSettings",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Masters_SalonSettings_SalonSettingsId",
                table: "Masters");

            migrationBuilder.DropIndex(
                name: "IX_Masters_SalonSettingsId",
                table: "Masters");

            migrationBuilder.DropColumn(
                name: "SalonSettingsId",
                table: "Masters");
        }
    }
}
