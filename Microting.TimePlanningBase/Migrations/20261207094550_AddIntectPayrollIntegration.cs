using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.TimePlanningBase.Migrations;

/// <inheritdoc />
public partial class _20261207094550_AddIntectPayrollIntegration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ExternalCompanyId",
            table: "PayrollIntegrationSettingsVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "ExternalCompanyId",
            table: "PayrollIntegrationSettings",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "IntectUserEmploymentId",
            table: "AssignedSiteVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "IntectUserEmploymentId",
            table: "AssignedSites",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "PayrollTransferLines",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                PlanRegistrationId = table.Column<int>(type: "int", nullable: false),
                PayCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PayrollSystem = table.Column<int>(type: "int", nullable: false),
                ExternalRecordId = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                HoursInSecondsSent = table.Column<int>(type: "int", nullable: false),
                EntryDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                TransferredAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                Error = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                UpdatedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PayrollTransferLines", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "PayrollTransferLineVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                PayrollTransferLineId = table.Column<int>(type: "int", nullable: false),
                PlanRegistrationId = table.Column<int>(type: "int", nullable: false),
                PayCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PayrollSystem = table.Column<int>(type: "int", nullable: false),
                ExternalRecordId = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                HoursInSecondsSent = table.Column<int>(type: "int", nullable: false),
                EntryDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                TransferredAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                Error = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                UpdatedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PayrollTransferLineVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_PayrollTransferLines_PlanRegistrationId_PayCode_PayrollSystem",
            table: "PayrollTransferLines",
            columns: new[] { "PlanRegistrationId", "PayCode", "PayrollSystem" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PayrollTransferLines");

        migrationBuilder.DropTable(
            name: "PayrollTransferLineVersions");

        migrationBuilder.DropColumn(
            name: "ExternalCompanyId",
            table: "PayrollIntegrationSettingsVersions");

        migrationBuilder.DropColumn(
            name: "ExternalCompanyId",
            table: "PayrollIntegrationSettings");

        migrationBuilder.DropColumn(
            name: "IntectUserEmploymentId",
            table: "AssignedSiteVersions");

        migrationBuilder.DropColumn(
            name: "IntectUserEmploymentId",
            table: "AssignedSites");
    }
}
