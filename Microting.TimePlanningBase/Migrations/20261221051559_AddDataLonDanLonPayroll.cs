using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.TimePlanningBase.Migrations;

/// <inheritdoc />
public partial class AddDataLonDanLonPayroll : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ExternalCompanyRef",
            table: "PayrollIntegrationSettingsVersions",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "OtherAbsencePayrollCode",
            table: "PayrollIntegrationSettingsVersions",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "SickPayrollCode",
            table: "PayrollIntegrationSettingsVersions",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "VacationPayrollCode",
            table: "PayrollIntegrationSettingsVersions",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "ExternalCompanyRef",
            table: "PayrollIntegrationSettings",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "OtherAbsencePayrollCode",
            table: "PayrollIntegrationSettings",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "SickPayrollCode",
            table: "PayrollIntegrationSettings",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "VacationPayrollCode",
            table: "PayrollIntegrationSettings",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "DanLonEmployeeId",
            table: "AssignedSiteVersions",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "DataLonEmployeeId",
            table: "AssignedSiteVersions",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "DanLonEmployeeId",
            table: "AssignedSites",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "DataLonEmployeeId",
            table: "AssignedSites",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ExternalCompanyRef",
            table: "PayrollIntegrationSettingsVersions");

        migrationBuilder.DropColumn(
            name: "OtherAbsencePayrollCode",
            table: "PayrollIntegrationSettingsVersions");

        migrationBuilder.DropColumn(
            name: "SickPayrollCode",
            table: "PayrollIntegrationSettingsVersions");

        migrationBuilder.DropColumn(
            name: "VacationPayrollCode",
            table: "PayrollIntegrationSettingsVersions");

        migrationBuilder.DropColumn(
            name: "ExternalCompanyRef",
            table: "PayrollIntegrationSettings");

        migrationBuilder.DropColumn(
            name: "OtherAbsencePayrollCode",
            table: "PayrollIntegrationSettings");

        migrationBuilder.DropColumn(
            name: "SickPayrollCode",
            table: "PayrollIntegrationSettings");

        migrationBuilder.DropColumn(
            name: "VacationPayrollCode",
            table: "PayrollIntegrationSettings");

        migrationBuilder.DropColumn(
            name: "DanLonEmployeeId",
            table: "AssignedSiteVersions");

        migrationBuilder.DropColumn(
            name: "DataLonEmployeeId",
            table: "AssignedSiteVersions");

        migrationBuilder.DropColumn(
            name: "DanLonEmployeeId",
            table: "AssignedSites");

        migrationBuilder.DropColumn(
            name: "DataLonEmployeeId",
            table: "AssignedSites");
    }
}
