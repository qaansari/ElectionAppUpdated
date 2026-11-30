using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectionApp.Migrations
{
    /// <inheritdoc />
    public partial class GenderColumnaddedinCandidate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Candidates",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 25, 7, 15, 28, 556, DateTimeKind.Utc).AddTicks(8302));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 25, 7, 15, 28, 556, DateTimeKind.Utc).AddTicks(8308));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 25, 7, 15, 28, 619, DateTimeKind.Utc).AddTicks(5209));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Candidates");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 2, 10, 2, 22, 368, DateTimeKind.Utc).AddTicks(9700));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 2, 10, 2, 22, 368, DateTimeKind.Utc).AddTicks(9703));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 2, 10, 2, 22, 430, DateTimeKind.Utc).AddTicks(9676));
        }
    }
}
