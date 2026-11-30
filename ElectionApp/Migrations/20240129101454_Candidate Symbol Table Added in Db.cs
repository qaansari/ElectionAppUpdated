using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectionApp.Migrations
{
    /// <inheritdoc />
    public partial class CandidateSymbolTableAddedinDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CandidateSymbolID",
                table: "Candidates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CandidateSymbols",
                columns: table => new
                {
                    CandidateSymbolID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnglishName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    URL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedByUserID = table.Column<int>(type: "int", nullable: false),
                    UpdatedByUserID = table.Column<int>(type: "int", nullable: true),
                    DeletedByUserID = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateSymbols", x => x.CandidateSymbolID);
                    table.ForeignKey(
                        name: "FK_CandidateSymbols_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CandidateSymbols_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_CandidateSymbols_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 29, 10, 14, 53, 826, DateTimeKind.Utc).AddTicks(7262));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 29, 10, 14, 53, 826, DateTimeKind.Utc).AddTicks(7264));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2024, 1, 29, 10, 14, 53, 895, DateTimeKind.Utc).AddTicks(2260));

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_CandidateSymbolID",
                table: "Candidates",
                column: "CandidateSymbolID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateSymbols_CreatedByUserID",
                table: "CandidateSymbols",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateSymbols_DeletedByUserID",
                table: "CandidateSymbols",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateSymbols_UpdatedByUserID",
                table: "CandidateSymbols",
                column: "UpdatedByUserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Candidates_CandidateSymbols_CandidateSymbolID",
                table: "Candidates",
                column: "CandidateSymbolID",
                principalTable: "CandidateSymbols",
                principalColumn: "CandidateSymbolID",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Candidates_CandidateSymbols_CandidateSymbolID",
                table: "Candidates");

            migrationBuilder.DropTable(
                name: "CandidateSymbols");

            migrationBuilder.DropIndex(
                name: "IX_Candidates_CandidateSymbolID",
                table: "Candidates");

            migrationBuilder.DropColumn(
                name: "CandidateSymbolID",
                table: "Candidates");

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
    }
}
