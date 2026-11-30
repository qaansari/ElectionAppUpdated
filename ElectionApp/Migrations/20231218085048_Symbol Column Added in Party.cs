using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectionApp.Migrations
{
    /// <inheritdoc />
    public partial class SymbolColumnAddedinParty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageURL",
                table: "Parties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 18, 8, 50, 48, 702, DateTimeKind.Utc).AddTicks(2325));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 18, 8, 50, 48, 702, DateTimeKind.Utc).AddTicks(2327));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 18, 8, 50, 48, 763, DateTimeKind.Utc).AddTicks(7928));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageURL",
                table: "Parties");

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 16, 10, 19, 15, 634, DateTimeKind.Utc).AddTicks(6229));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 16, 10, 19, 15, 634, DateTimeKind.Utc).AddTicks(6235));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 16, 10, 19, 15, 700, DateTimeKind.Utc).AddTicks(2596));
        }
    }
}
