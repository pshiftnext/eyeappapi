using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeCamp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentImports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SchoolStudentId",
                table: "Students",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true
            );

            migrationBuilder.CreateTable(
                name: "StudentImports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SchoolId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(
                        type: "nvarchar(260)",
                        maxLength: 260,
                        nullable: false
                    ),
                    Status = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    TotalRows = table.Column<int>(type: "int", nullable: false),
                    NewCount = table.Column<int>(type: "int", nullable: false),
                    UpdateCount = table.Column<int>(type: "int", nullable: false),
                    UnchangedCount = table.Column<int>(type: "int", nullable: false),
                    PossibleDuplicateCount = table.Column<int>(type: "int", nullable: false),
                    DuplicateInFileCount = table.Column<int>(type: "int", nullable: false),
                    RejectedCount = table.Column<int>(type: "int", nullable: false),
                    AppliedCreatedCount = table.Column<int>(type: "int", nullable: true),
                    AppliedUpdatedCount = table.Column<int>(type: "int", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConfirmedByUserId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: true
                    ),
                    ConfirmedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentImports", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "StudentImportRows",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowNumber = table.Column<int>(type: "int", nullable: false),
                    SchoolStudentId = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    FullName = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    Class = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    Section = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    RollNumber = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    Outcome = table.Column<string>(
                        type: "nvarchar(30)",
                        maxLength: 30,
                        nullable: false
                    ),
                    ReasonCode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    MatchedStudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentImportRows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentImportRows_StudentImports_ImportId",
                        column: x => x.ImportId,
                        principalTable: "StudentImports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Students_SchoolId_SchoolStudentId",
                table: "Students",
                columns: new[] { "SchoolId", "SchoolStudentId" },
                unique: true,
                filter: "[SchoolStudentId] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_StudentImportRows_ImportId_RowNumber",
                table: "StudentImportRows",
                columns: new[] { "ImportId", "RowNumber" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_StudentImports_SchoolId_CreatedAt",
                table: "StudentImports",
                columns: new[] { "SchoolId", "CreatedAt" }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "StudentImportRows");

            migrationBuilder.DropTable(name: "StudentImports");

            migrationBuilder.DropIndex(
                name: "IX_Students_SchoolId_SchoolStudentId",
                table: "Students"
            );

            migrationBuilder.DropColumn(name: "SchoolStudentId", table: "Students");
        }
    }
}
