using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ElectionApp.Migrations
{
    /// <inheritdoc />
    public partial class Phase1_Geography_And_Normalization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ElectionID",
                table: "ElectionTemplates",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CityID",
                table: "Constituencies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CandidateConstituencyItems",
                columns: table => new
                {
                    CandidateConstituencyItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CandidateConstituencyID = table.Column<int>(type: "int", nullable: false),
                    CandidateID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateConstituencyItems", x => x.CandidateConstituencyItemID);
                    table.ForeignKey(
                        name: "FK_CandidateConstituencyItems_CandidateConstituenciesMappings_CandidateConstituencyID",
                        column: x => x.CandidateConstituencyID,
                        principalTable: "CandidateConstituenciesMappings",
                        principalColumn: "CandidateConstituencyID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CandidateConstituencyItems_Candidates_CandidateID",
                        column: x => x.CandidateID,
                        principalTable: "Candidates",
                        principalColumn: "CandidateID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    CountryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsoCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_Countries", x => x.CountryID);
                    table.ForeignKey(
                        name: "FK_Countries_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Countries_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_Countries_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ElectionTemplateCandidates",
                columns: table => new
                {
                    ElectionTemplateCandidateID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ElectionTemplateID = table.Column<int>(type: "int", nullable: false),
                    CandidateID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElectionTemplateCandidates", x => x.ElectionTemplateCandidateID);
                    table.ForeignKey(
                        name: "FK_ElectionTemplateCandidates_Candidates_CandidateID",
                        column: x => x.CandidateID,
                        principalTable: "Candidates",
                        principalColumn: "CandidateID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ElectionTemplateCandidates_ElectionTemplates_ElectionTemplateID",
                        column: x => x.ElectionTemplateID,
                        principalTable: "ElectionTemplates",
                        principalColumn: "ElectionTemplateID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Elections",
                columns: table => new
                {
                    ElectionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryID = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ElectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCurrent = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_Elections", x => x.ElectionID);
                    table.ForeignKey(
                        name: "FK_Elections_Countries_CountryID",
                        column: x => x.CountryID,
                        principalTable: "Countries",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Elections_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Elections_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_Elections_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ProvinceStates",
                columns: table => new
                {
                    ProvinceStateID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ProvinceStates", x => x.ProvinceStateID);
                    table.ForeignKey(
                        name: "FK_ProvinceStates_Countries_CountryID",
                        column: x => x.CountryID,
                        principalTable: "Countries",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProvinceStates_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProvinceStates_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_ProvinceStates_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    CityID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryID = table.Column<int>(type: "int", nullable: false),
                    ProvinceStateID = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduName = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Cities", x => x.CityID);
                    table.ForeignKey(
                        name: "FK_Cities_Countries_CountryID",
                        column: x => x.CountryID,
                        principalTable: "Countries",
                        principalColumn: "CountryID");
                    table.ForeignKey(
                        name: "FK_Cities_ProvinceStates_ProvinceStateID",
                        column: x => x.ProvinceStateID,
                        principalTable: "ProvinceStates",
                        principalColumn: "ProvinceStateID");
                    table.ForeignKey(
                        name: "FK_Cities_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Cities_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_Cities_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "CountryID", "CreatedByUserID", "CreatedDateTime", "DeletedByUserID", "DeletedDateTime", "IsActive", "IsDeleted", "IsoCode", "Name", "UpdatedByUserID", "UpdatedDateTime", "UrduName" },
                values: new object[] { 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, true, false, "PK", "Pakistan", null, null, "پاکستان" });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2026, 12, 2, 13, 27, 46, 886, DateTimeKind.Utc).AddTicks(6650));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedDateTime",
                value: new DateTime(2026, 12, 2, 13, 27, 46, 886, DateTimeKind.Utc).AddTicks(7190));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "CreatedDateTime",
                value: new DateTime(2026, 12, 2, 13, 27, 46, 966, DateTimeKind.Utc).AddTicks(9552));

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "CityID", "CountryID", "CreatedByUserID", "CreatedDateTime", "DeletedByUserID", "DeletedDateTime", "IsDeleted", "Name", "ProvinceStateID", "UpdatedByUserID", "UpdatedDateTime", "UrduName" },
                values: new object[] { 1, 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, "General / Unassigned", null, null, null, "عمومی" });

            migrationBuilder.InsertData(
                table: "Elections",
                columns: new[] { "ElectionID", "CountryID", "CreatedByUserID", "CreatedDateTime", "DeletedByUserID", "DeletedDateTime", "ElectionDate", "IsCurrent", "IsDeleted", "Title", "UpdatedByUserID", "UpdatedDateTime", "UrduTitle" },
                values: new object[] { 1, 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, new DateTime(2024, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true, false, "General Election 2024", null, null, "عام انتخابات 2024" });

            migrationBuilder.InsertData(
                table: "ProvinceStates",
                columns: new[] { "ProvinceStateID", "CountryID", "CreatedByUserID", "CreatedDateTime", "DeletedByUserID", "DeletedDateTime", "IsDeleted", "Name", "ShortCode", "UpdatedByUserID", "UpdatedDateTime", "UrduName" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, "Punjab", "PB", null, null, "پنجاب" },
                    { 2, 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, "Sindh", "SD", null, null, "سندھ" },
                    { 3, 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, "Khyber Pakhtunkhwa", "KP", null, null, "خیبر پختونخوا" },
                    { 4, 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, "Balochistan", "BA", null, null, "بلوچستان" },
                    { 5, 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, "Islamabad Capital Territory", "ICT", null, null, "اسلام آباد" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ElectionTemplates_ElectionID",
                table: "ElectionTemplates",
                column: "ElectionID");

            migrationBuilder.CreateIndex(
                name: "IX_Constituencies_CityID",
                table: "Constituencies",
                column: "CityID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConstituencyItems_CandidateConstituencyID_CandidateID",
                table: "CandidateConstituencyItems",
                columns: new[] { "CandidateConstituencyID", "CandidateID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConstituencyItems_CandidateID",
                table: "CandidateConstituencyItems",
                column: "CandidateID");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CountryID",
                table: "Cities",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CreatedByUserID",
                table: "Cities",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_DeletedByUserID",
                table: "Cities",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_ProvinceStateID",
                table: "Cities",
                column: "ProvinceStateID");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_UpdatedByUserID",
                table: "Cities",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_CreatedByUserID",
                table: "Countries",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_DeletedByUserID",
                table: "Countries",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_UpdatedByUserID",
                table: "Countries",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Elections_CountryID",
                table: "Elections",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_Elections_CreatedByUserID",
                table: "Elections",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Elections_DeletedByUserID",
                table: "Elections",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Elections_UpdatedByUserID",
                table: "Elections",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ElectionTemplateCandidates_CandidateID",
                table: "ElectionTemplateCandidates",
                column: "CandidateID");

            migrationBuilder.CreateIndex(
                name: "IX_ElectionTemplateCandidates_ElectionTemplateID_CandidateID",
                table: "ElectionTemplateCandidates",
                columns: new[] { "ElectionTemplateID", "CandidateID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProvinceStates_CountryID",
                table: "ProvinceStates",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_ProvinceStates_CreatedByUserID",
                table: "ProvinceStates",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ProvinceStates_DeletedByUserID",
                table: "ProvinceStates",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ProvinceStates_UpdatedByUserID",
                table: "ProvinceStates",
                column: "UpdatedByUserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Constituencies_Cities_CityID",
                table: "Constituencies",
                column: "CityID",
                principalTable: "Cities",
                principalColumn: "CityID");

            migrationBuilder.AddForeignKey(
                name: "FK_ElectionTemplates_Elections_ElectionID",
                table: "ElectionTemplates",
                column: "ElectionID",
                principalTable: "Elections",
                principalColumn: "ElectionID");
                            // 1. Link all existing Constituencies to default CityID = 1 (Pakistan - General / Unassigned)
            migrationBuilder.Sql("UPDATE Constituencies SET CityID = 1 WHERE CityID IS NULL;");

            // 2. Link all existing ElectionTemplates to default ElectionID = 1 (General Election 2024)
            migrationBuilder.Sql("UPDATE ElectionTemplates SET ElectionID = 1 WHERE ElectionID IS NULL;");

            // 3. Backfill CandidateConstituencyItems from comma-separated CandidatesIDs
            migrationBuilder.Sql(@"
                INSERT INTO CandidateConstituencyItems (CandidateConstituencyID, CandidateID)
                SELECT DISTINCT cc.CandidateConstituencyID, TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
                FROM CandidateConstituenciesMappings cc
                CROSS APPLY STRING_SPLIT(cc.CandidatesIDs, ',') s
                INNER JOIN Candidates c ON c.CandidateID = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
                WHERE cc.IsDeleted = 0 AND TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) IS NOT NULL;
            ");

            // 4. Backfill ElectionTemplateCandidates from comma-separated CandidatesIDs
            migrationBuilder.Sql(@"
                INSERT INTO ElectionTemplateCandidates (ElectionTemplateID, CandidateID)
                SELECT DISTINCT et.ElectionTemplateID, TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
                FROM ElectionTemplates et
                CROSS APPLY STRING_SPLIT(et.CandidatesIDs, ',') s
                INNER JOIN Candidates c ON c.CandidateID = TRY_CAST(LTRIM(RTRIM(s.value)) AS INT)
                WHERE et.IsDeleted = 0 AND TRY_CAST(LTRIM(RTRIM(s.value)) AS INT) IS NOT NULL;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Constituencies_Cities_CityID",
                table: "Constituencies");

            migrationBuilder.DropForeignKey(
                name: "FK_ElectionTemplates_Elections_ElectionID",
                table: "ElectionTemplates");

            migrationBuilder.DropTable(
                name: "CandidateConstituencyItems");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "Elections");

            migrationBuilder.DropTable(
                name: "ElectionTemplateCandidates");

            migrationBuilder.DropTable(
                name: "ProvinceStates");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_ElectionTemplates_ElectionID",
                table: "ElectionTemplates");

            migrationBuilder.DropIndex(
                name: "IX_Constituencies_CityID",
                table: "Constituencies");

            migrationBuilder.DropColumn(
                name: "ElectionID",
                table: "ElectionTemplates");

            migrationBuilder.DropColumn(
                name: "CityID",
                table: "Constituencies");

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
        }
    }
}
