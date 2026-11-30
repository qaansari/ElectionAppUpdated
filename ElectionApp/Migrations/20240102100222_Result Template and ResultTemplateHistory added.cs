using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectionApp.Migrations
{
    /// <inheritdoc />
    public partial class ResultTemplateandResultTemplateHistoryadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ResultPollingStations",
                table: "ElectionTemplates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalPollingStations",
                table: "ElectionTemplates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ResultTemplates",
                columns: table => new
                {
                    ResultTemplateID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ElectionTemplateID = table.Column<int>(type: "int", nullable: false),
                    CandidateID = table.Column<int>(type: "int", nullable: false),
                    NoOfVotes = table.Column<int>(type: "int", nullable: false),
                    IsLeading = table.Column<bool>(type: "bit", nullable: false),
                    IsWinner = table.Column<bool>(type: "bit", nullable: false),
                    IsRunnerUp = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_ResultTemplates", x => x.ResultTemplateID);
                    table.ForeignKey(
                        name: "FK_ResultTemplates_Candidates_CandidateID",
                        column: x => x.CandidateID,
                        principalTable: "Candidates",
                        principalColumn: "CandidateID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ResultTemplates_ElectionTemplates_ElectionTemplateID",
                        column: x => x.ElectionTemplateID,
                        principalTable: "ElectionTemplates",
                        principalColumn: "ElectionTemplateID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ResultTemplates_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ResultTemplates_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_ResultTemplates_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ResultTemplateHistories",
                columns: table => new
                {
                    ResultTemplateHistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResultTemplateID = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_ResultTemplateHistories", x => x.ResultTemplateHistoryID);
                    table.ForeignKey(
                        name: "FK_ResultTemplateHistories_ResultTemplates_ResultTemplateID",
                        column: x => x.ResultTemplateID,
                        principalTable: "ResultTemplates",
                        principalColumn: "ResultTemplateID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ResultTemplateHistories_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ResultTemplateHistories_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_ResultTemplateHistories_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplateHistories_CreatedByUserID",
                table: "ResultTemplateHistories",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplateHistories_DeletedByUserID",
                table: "ResultTemplateHistories",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplateHistories_ResultTemplateID",
                table: "ResultTemplateHistories",
                column: "ResultTemplateID");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplateHistories_UpdatedByUserID",
                table: "ResultTemplateHistories",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplates_CandidateID",
                table: "ResultTemplates",
                column: "CandidateID");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplates_CreatedByUserID",
                table: "ResultTemplates",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplates_DeletedByUserID",
                table: "ResultTemplates",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplates_ElectionTemplateID",
                table: "ResultTemplates",
                column: "ElectionTemplateID");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTemplates_UpdatedByUserID",
                table: "ResultTemplates",
                column: "UpdatedByUserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResultTemplateHistories");

            migrationBuilder.DropTable(
                name: "ResultTemplates");

            migrationBuilder.DropColumn(
                name: "ResultPollingStations",
                table: "ElectionTemplates");

            migrationBuilder.DropColumn(
                name: "TotalPollingStations",
                table: "ElectionTemplates");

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
    }
}
