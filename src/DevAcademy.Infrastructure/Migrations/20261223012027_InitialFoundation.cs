using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevAcademy.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InitialFoundation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "LearnerProfiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LearnerProfiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserSettings",
            columns: table => new
            {
                LearnerProfileId = table.Column<Guid>(type: "TEXT", nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Value = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserSettings", x => new { x.LearnerProfileId, x.Key });
                table.CheckConstraint("CK_UserSettings_Theme", "\"Key\" = 'theme' AND \"Value\" IN ('light', 'dark', 'system')");
                table.ForeignKey(
                    name: "FK_UserSettings_LearnerProfiles_LearnerProfileId",
                    column: x => x.LearnerProfileId,
                    principalTable: "LearnerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "UserSettings");

        migrationBuilder.DropTable(
            name: "LearnerProfiles");
    }
}
