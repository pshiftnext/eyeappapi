using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeCamp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVisitCompletionRelatedColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "Visits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PrescriptionIssued",
                table: "Visits",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReferralRequired",
                table: "Visits",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferralUrgency",
                table: "Visits",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "PrescriptionIssued",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "ReferralRequired",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "ReferralUrgency",
                table: "Visits");
        }
    }
}
