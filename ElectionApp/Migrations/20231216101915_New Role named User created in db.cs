using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectionApp.Migrations
{
    /// <inheritdoc />
    public partial class NewRolenamedUsercreatedindb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 16, 10, 19, 15, 634, DateTimeKind.Utc).AddTicks(6229));

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleID", "CreatedDateTime", "DeletedDateTime", "IsDeleted", "Title", "UpdatedDateTime" },
                values: new object[] { 2, new DateTime(2023, 12, 16, 10, 19, 15, 634, DateTimeKind.Utc).AddTicks(6235), null, false, "User", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 16, 10, 19, 15, 700, DateTimeKind.Utc).AddTicks(2596));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 14, 11, 13, 47, 863, DateTimeKind.Utc).AddTicks(841));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2023, 12, 14, 11, 13, 47, 922, DateTimeKind.Utc).AddTicks(1485));
        }
    }
}
