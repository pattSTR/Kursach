using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RelaxMassage.Migrations
{
    /// <inheritdoc />
    public partial class AddClientRecordFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClientRecordId",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientRecordId",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ClientRecordId",
                table: "Reviews",
                column: "ClientRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ClientRecordId",
                table: "Appointments",
                column: "ClientRecordId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Clients_ClientRecordId",
                table: "Appointments",
                column: "ClientRecordId",
                principalTable: "Clients",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Clients_ClientRecordId",
                table: "Reviews",
                column: "ClientRecordId",
                principalTable: "Clients",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Clients_ClientRecordId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Clients_ClientRecordId",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_ClientRecordId",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_ClientRecordId",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "ClientRecordId",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "ClientRecordId",
                table: "Appointments");
        }
    }
}
