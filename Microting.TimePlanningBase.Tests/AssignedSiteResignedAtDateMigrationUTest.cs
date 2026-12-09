/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microting.TimePlanningBase.Infrastructure.Data;
using Microting.TimePlanningBase.Infrastructure.Data.Factories;
using NUnit.Framework;

namespace Microting.TimePlanningBase.Tests;

/// <summary>
/// Exercises MakeAssignedSiteResignedAtDateNullable against POPULATED tables.
/// DbTestFixture migrates an empty database, so the migration's cleanup (Up)
/// and NULL backfill (Down) would otherwise match zero rows.
/// Uses its own database so it cannot race DbTestFixture's EnsureDeleted.
///
/// Rows are seeded and read with raw SQL, never through the EF model: the
/// database sits at an older migration here, and later migrations add columns
/// to AssignedSites (e.g. IntectUserEmploymentId) that the current model would
/// reference and the older schema does not have.
/// </summary>
[TestFixture]
public class AssignedSiteResignedAtDateMigrationUTest
{
    private const string DatabaseName = "time-planning-pn-resigned-migration-tests";

    private const string ConnectionString =
        "Server = localhost; port = 3306; Database = " + DatabaseName +
        "; user = root; password = secretpassword; Convert Zero Datetime = true;";

    /// The migration immediately before the one under test.
    private const string PreviousMigration = "20260902121243_AddFlexChainComputedThroughToAssignedSite";

    private const string MigrationUnderTest = "20261010061606_MakeAssignedSiteResignedAtDateNullable";

    private static readonly DateTime Placeholder = new(2026, 1, 15);
    private static readonly DateTime ResignedOn = new(2025, 6, 30);

    private TimePlanningPnDbContext _dbContext;

    [SetUp]
    public void Setup()
    {
        _dbContext = new TimePlanningPnContextFactory().CreateDbContext(new[] { ConnectionString });
        _dbContext.Database.SetCommandTimeout(300);
        _dbContext.Database.EnsureDeleted();
    }

    [TearDown]
    public void TearDown()
    {
        _dbContext?.Database.EnsureDeleted();
        _dbContext?.Dispose();
    }

    [Test]
    public async Task Up_WithExistingRows_DoesClearDateOnlyForLiveNonResignedSites()
    {
        // Arrange - the old NOT NULL schema, where every site carries a date.
        await MigrateToAsync(PreviousMigration).ConfigureAwait(false);
        await SeedSiteAsync(1, resigned: false, Placeholder).ConfigureAwait(false);
        await SeedSiteAsync(2, resigned: true, ResignedOn).ConfigureAwait(false);

        // Act
        await MigrateToAsync(MigrationUnderTest).ConfigureAwait(false);

        // Assert
        var siteDates = await SiteDatesAsync().ConfigureAwait(false);
        var versionDates = await VersionDatesAsync().ConfigureAwait(false);

        Assert.Multiple(() =>
        {
            Assert.That(siteDates, Is.EqualTo(new DateTime?[] { null, ResignedOn }));

            // History is left exactly as it was written.
            Assert.That(versionDates, Is.EqualTo(new DateTime?[] { Placeholder, ResignedOn }));
        });
    }

    [Test]
    public async Task Down_WithNullDates_DoesFillPlaceholderAndKeepRealDates()
    {
        // Arrange
        await MigrateToAsync(MigrationUnderTest).ConfigureAwait(false);
        await SeedSiteAsync(1, resigned: false, null).ConfigureAwait(false);
        await SeedSiteAsync(2, resigned: true, ResignedOn).ConfigureAwait(false);

        // Act
        await MigrateToAsync(PreviousMigration).ConfigureAwait(false);

        // Assert
        var sitesNullable = await IsNullableAsync("AssignedSites").ConfigureAwait(false);
        var versionsNullable = await IsNullableAsync("AssignedSiteVersions").ConfigureAwait(false);
        var siteDates = await SiteDatesAsync().ConfigureAwait(false);
        var versionDates = await VersionDatesAsync().ConfigureAwait(false);

        Assert.Multiple(() =>
        {
            Assert.That(sitesNullable, Is.False);
            Assert.That(versionsNullable, Is.False);
            Assert.That(siteDates, Is.EqualTo(new DateTime?[] { DateTime.MinValue, ResignedOn }));
            Assert.That(versionDates, Is.EqualTo(new DateTime?[] { DateTime.MinValue, ResignedOn }));
        });
    }

    /// Always an explicit target, never Migrate() with no argument, so a later
    /// migration cannot silently change what this test exercises.
    private Task MigrateToAsync(string targetMigration) =>
        _dbContext.GetService<IMigrator>().MigrateAsync(targetMigration);

    private Task<DateTime?[]> SiteDatesAsync() => ResignedAtDatesAsync("AssignedSites");

    private Task<DateTime?[]> VersionDatesAsync() => ResignedAtDatesAsync("AssignedSiteVersions");

    /// Mirrors what PnBase.Create writes: the AssignedSites row plus its first
    /// AssignedSiteVersions row pointing back at it.
    private Task SeedSiteAsync(int siteId, bool resigned, DateTime? resignedAtDate) =>
        WithCommandAsync(async command =>
        {
            var now = DateTime.UtcNow;
            var values = new Dictionary<string, object>
            {
                ["SiteId"] = siteId,
                ["Resigned"] = resigned,
                ["ResignedAtDate"] = resignedAtDate,
                ["CreatedAt"] = now,
                ["UpdatedAt"] = now,
                ["Version"] = 1,
                ["WorkflowState"] = "created"
            };
            await InsertAsync(command, "AssignedSites", values).ConfigureAwait(false);

            command.CommandText = "SELECT LAST_INSERT_ID();";
            command.Parameters.Clear();
            values["AssignedSiteId"] = Convert.ToInt32(await command.ExecuteScalarAsync().ConfigureAwait(false));
            await InsertAsync(command, "AssignedSiteVersions", values).ConfigureAwait(false);
        });

    /// Inserts the given values, plus a zero/empty value for every other
    /// NOT NULL column without a default that exists at the current schema
    /// (EF would have written its CLR default there). Column names come from
    /// information_schema; all values are passed as parameters.
    private static async Task InsertAsync(DbCommand command, string table, Dictionary<string, object> values)
    {
        command.Parameters.Clear();
        command.CommandText =
            "SELECT COLUMN_NAME, DATA_TYPE FROM information_schema.COLUMNS " +
            "WHERE table_schema = DATABASE() AND table_name = @table " +
            "AND IS_NULLABLE = 'NO' AND COLUMN_DEFAULT IS NULL AND EXTRA NOT LIKE '%auto_increment%';";
        AddParameter(command, "@table", table);

        var row = new Dictionary<string, object>(values);
        await using (var reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
        {
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                var column = reader.GetString(0);
                if (!row.ContainsKey(column))
                {
                    row[column] = reader.GetString(1) switch
                    {
                        "char" or "varchar" or "text" or "longtext" => "",
                        "datetime" or "date" or "timestamp" => Placeholder,
                        _ => 0
                    };
                }
            }
        }

        var columns = row.Keys.ToList();
        command.Parameters.Clear();
        command.CommandText =
            "INSERT INTO `" + table + "` (" + string.Join(", ", columns.Select(c => "`" + c + "`")) + ") " +
            "VALUES (" + string.Join(", ", columns.Select((_, i) => "@p" + i)) + ");";
        for (var i = 0; i < columns.Count; i++)
        {
            AddParameter(command, "@p" + i, row[columns[i]]);
        }

        await command.ExecuteNonQueryAsync().ConfigureAwait(false);
    }

    private Task<DateTime?[]> ResignedAtDatesAsync(string table) =>
        WithCommandAsync(async command =>
        {
            command.CommandText = "SELECT ResignedAtDate FROM `" + table + "` ORDER BY SiteId;";
            var dates = new List<DateTime?>();
            await using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                dates.Add(reader.IsDBNull(0) ? null : reader.GetDateTime(0));
            }

            return dates.ToArray();
        });

    private Task<bool> IsNullableAsync(string table) =>
        WithCommandAsync(async command =>
        {
            command.CommandText =
                "SELECT IS_NULLABLE FROM information_schema.COLUMNS " +
                "WHERE table_schema = DATABASE() AND table_name = @table " +
                "AND column_name = 'ResignedAtDate';";
            AddParameter(command, "@table", table);
            return (string)await command.ExecuteScalarAsync().ConfigureAwait(false) == "YES";
        });

    private static void AddParameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }

    private Task WithCommandAsync(Func<DbCommand, Task> action) =>
        WithCommandAsync(async command =>
        {
            await action(command).ConfigureAwait(false);
            return true;
        });

    private async Task<T> WithCommandAsync<T>(Func<DbCommand, Task<T>> action)
    {
        var connection = _dbContext.Database.GetDbConnection();
        await _dbContext.Database.OpenConnectionAsync().ConfigureAwait(false);
        try
        {
            await using var command = connection.CreateCommand();
            return await action(command).ConfigureAwait(false);
        }
        finally
        {
            await _dbContext.Database.CloseConnectionAsync().ConfigureAwait(false);
        }
    }
}
