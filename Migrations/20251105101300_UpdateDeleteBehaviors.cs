using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Test_Calendar.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDeleteBehaviors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calendars_Users_OwnerId",
                table: "Calendars");

            migrationBuilder.DropForeignKey(
                name: "FK_CalendarShares_Calendars_CalendarId",
                table: "CalendarShares");

            migrationBuilder.DropForeignKey(
                name: "FK_CalendarShares_Users_SharedWithUserId",
                table: "CalendarShares");

            migrationBuilder.AddForeignKey(
                name: "FK_Calendars_Users_OwnerId",
                table: "Calendars",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_CalendarShares_Calendars_CalendarId",
                table: "CalendarShares",
                column: "CalendarId",
                principalTable: "Calendars",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_CalendarShares_Users_SharedWithUserId",
                table: "CalendarShares",
                column: "SharedWithUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calendars_Users_OwnerId",
                table: "Calendars");

            migrationBuilder.DropForeignKey(
                name: "FK_CalendarShares_Calendars_CalendarId",
                table: "CalendarShares");

            migrationBuilder.DropForeignKey(
                name: "FK_CalendarShares_Users_SharedWithUserId",
                table: "CalendarShares");

            migrationBuilder.AddForeignKey(
                name: "FK_Calendars_Users_OwnerId",
                table: "Calendars",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CalendarShares_Calendars_CalendarId",
                table: "CalendarShares",
                column: "CalendarId",
                principalTable: "Calendars",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CalendarShares_Users_SharedWithUserId",
                table: "CalendarShares",
                column: "SharedWithUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
