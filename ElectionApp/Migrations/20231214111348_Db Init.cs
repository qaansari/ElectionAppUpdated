using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectionApp.Migrations
{
    /// <inheritdoc />
    public partial class DbInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    CreatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "AssemblyTypes",
                columns: table => new
                {
                    AssemblyTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortUrduTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_AssemblyTypes", x => x.AssemblyTypeID);
                    table.ForeignKey(
                        name: "FK_AssemblyTypes_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_AssemblyTypes_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_AssemblyTypes_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Constituencies",
                columns: table => new
                {
                    ConstituencyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConstituencyNo = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Constituencies", x => x.ConstituencyID);
                    table.ForeignKey(
                        name: "FK_Constituencies_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Constituencies_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_Constituencies_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Parties",
                columns: table => new
                {
                    PartyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortUrduTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_Parties", x => x.PartyID);
                    table.ForeignKey(
                        name: "FK_Parties_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Parties_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_Parties_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "CandidateConstituenciesMappings",
                columns: table => new
                {
                    CandidateConstituencyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssemblyTypeID = table.Column<int>(type: "int", nullable: false),
                    ConstituencyID = table.Column<int>(type: "int", nullable: false),
                    CandidatesIDs = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_CandidateConstituenciesMappings", x => x.CandidateConstituencyID);
                    table.ForeignKey(
                        name: "FK_CandidateConstituenciesMappings_AssemblyTypes_AssemblyTypeID",
                        column: x => x.AssemblyTypeID,
                        principalTable: "AssemblyTypes",
                        principalColumn: "AssemblyTypeID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CandidateConstituenciesMappings_Constituencies_ConstituencyID",
                        column: x => x.ConstituencyID,
                        principalTable: "Constituencies",
                        principalColumn: "ConstituencyID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CandidateConstituenciesMappings_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CandidateConstituenciesMappings_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_CandidateConstituenciesMappings_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ElectionTemplates",
                columns: table => new
                {
                    ElectionTemplateID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssemblyTypeID = table.Column<int>(type: "int", nullable: false),
                    ConstituencyID = table.Column<int>(type: "int", nullable: false),
                    CandidatesIDs = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalPopulation = table.Column<int>(type: "int", nullable: false),
                    TotalNoOfVoters = table.Column<int>(type: "int", nullable: false),
                    NoOfMaleVoters = table.Column<int>(type: "int", nullable: false),
                    NoOfFemaleVoters = table.Column<int>(type: "int", nullable: false),
                    MajorIssues = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastElectionDetails = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_ElectionTemplates", x => x.ElectionTemplateID);
                    table.ForeignKey(
                        name: "FK_ElectionTemplates_AssemblyTypes_AssemblyTypeID",
                        column: x => x.AssemblyTypeID,
                        principalTable: "AssemblyTypes",
                        principalColumn: "AssemblyTypeID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ElectionTemplates_Constituencies_ConstituencyID",
                        column: x => x.ConstituencyID,
                        principalTable: "Constituencies",
                        principalColumn: "ConstituencyID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ElectionTemplates_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ElectionTemplates_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_ElectionTemplates_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Candidates",
                columns: table => new
                {
                    CandidateID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrduName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PartyID = table.Column<int>(type: "int", nullable: false),
                    ImageURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_Candidates", x => x.CandidateID);
                    table.ForeignKey(
                        name: "FK_Candidates_Parties_PartyID",
                        column: x => x.PartyID,
                        principalTable: "Parties",
                        principalColumn: "PartyID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Candidates_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Candidates_Users_DeletedByUserID",
                        column: x => x.DeletedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_Candidates_Users_UpdatedByUserID",
                        column: x => x.UpdatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleID", "CreatedDateTime", "DeletedDateTime", "IsDeleted", "Title", "UpdatedDateTime" },
                values: new object[] { 1, new DateTime(2023, 12, 14, 11, 13, 47, 863, DateTimeKind.Utc).AddTicks(841), null, false, "SA", null });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "CreatedDateTime", "DeletedDateTime", "EmailAddress", "FirstName", "IsDeleted", "LastName", "Password", "RoleID", "UpdatedDateTime" },
                values: new object[] { 1, new DateTime(2023, 12, 14, 11, 13, 47, 922, DateTimeKind.Utc).AddTicks(1485), null, "admin@dawnnews.tv", "Super", false, "Admin", "b8//m3/f0OWoJSnK3caBehADFD44Brr8+QUugaErIzQ=", 1, null });

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyTypes_CreatedByUserID",
                table: "AssemblyTypes",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyTypes_DeletedByUserID",
                table: "AssemblyTypes",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyTypes_UpdatedByUserID",
                table: "AssemblyTypes",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConstituenciesMappings_AssemblyTypeID",
                table: "CandidateConstituenciesMappings",
                column: "AssemblyTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConstituenciesMappings_ConstituencyID",
                table: "CandidateConstituenciesMappings",
                column: "ConstituencyID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConstituenciesMappings_CreatedByUserID",
                table: "CandidateConstituenciesMappings",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConstituenciesMappings_DeletedByUserID",
                table: "CandidateConstituenciesMappings",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConstituenciesMappings_UpdatedByUserID",
                table: "CandidateConstituenciesMappings",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_CreatedByUserID",
                table: "Candidates",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_DeletedByUserID",
                table: "Candidates",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_PartyID",
                table: "Candidates",
                column: "PartyID");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_UpdatedByUserID",
                table: "Candidates",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Constituencies_CreatedByUserID",
                table: "Constituencies",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Constituencies_DeletedByUserID",
                table: "Constituencies",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Constituencies_UpdatedByUserID",
                table: "Constituencies",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ElectionTemplates_AssemblyTypeID",
                table: "ElectionTemplates",
                column: "AssemblyTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_ElectionTemplates_ConstituencyID",
                table: "ElectionTemplates",
                column: "ConstituencyID");

            migrationBuilder.CreateIndex(
                name: "IX_ElectionTemplates_CreatedByUserID",
                table: "ElectionTemplates",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ElectionTemplates_DeletedByUserID",
                table: "ElectionTemplates",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_ElectionTemplates_UpdatedByUserID",
                table: "ElectionTemplates",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Parties_CreatedByUserID",
                table: "Parties",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Parties_DeletedByUserID",
                table: "Parties",
                column: "DeletedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Parties_UpdatedByUserID",
                table: "Parties",
                column: "UpdatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleID",
                table: "Users",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CandidateConstituenciesMappings");

            migrationBuilder.DropTable(
                name: "Candidates");

            migrationBuilder.DropTable(
                name: "ElectionTemplates");

            migrationBuilder.DropTable(
                name: "Parties");

            migrationBuilder.DropTable(
                name: "AssemblyTypes");

            migrationBuilder.DropTable(
                name: "Constituencies");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
