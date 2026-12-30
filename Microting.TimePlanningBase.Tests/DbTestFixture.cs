// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Infrastructure.Data;
    using Infrastructure.Data.Factories;
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;

    [TestFixture]
    public abstract class DbTestFixture
    {
        protected TimePlanningPnDbContext DbContext;
        private string _connectionString;
        private string _path;
        private const string DatabaseName = "time-planning-pn-tests";



        private void GetContext(string connectionStr)
        {
            var contextFactory = new TimePlanningPnContextFactory();
            DbContext = contextFactory.CreateDbContext(new[] { connectionStr });

            DbContext.Database.EnsureDeleted();
            DbContext.Database.Migrate();
        }

        [SetUp]
        public void Setup()
        {

            _connectionString =
                @$"Server = localhost; port = 3306; Database = {DatabaseName}; user = root; password = secretpassword; Convert Zero Datetime = true;";

            GetContext(_connectionString);

            DbContext.Database.SetCommandTimeout(300);

            try
            {
                ClearDb();
            }
            catch
            {
                DbContext.Database.Migrate();
            }

            DoSetup();
        }

        [TearDown]
        public void TearDown()
        {
            ClearDb();

            ClearFile();

            DbContext?.Dispose();
        }

        private void ClearDb()
        {
            if (DbContext == null)
            {
                return;
            }

            var modelNames = new List<string>
            {
                "AbsenceRequestDayVersions",
                "AbsenceRequestDays",
                "AbsenceRequestVersions",
                "AbsenceRequests",
                "PlanRegistrationContentHandoverRequestVersions",
                "PlanRegistrationContentHandoverRequests",
                "PlanRegistrationPayLineVersions",
                "PlanRegistrationPayLines",
                "PayTierRuleVersions",
                "PayTierRules",
                "PayDayRuleVersions",
                "PayDayRules",
                "PayRuleSetVersions",
                "PayRuleSets",
                "WorkingTimeRuleSetVersions",
                "WorkingTimeRuleSets",
                "GpsCoordinates",
                "GpsCoordinateVersions",
                "PictureSnapshots",
                "PictureSnapshotVersions",
                "PlanPatternDayVersions",
                "PlanPatternDays",
                "PlanPatternVersions",
                "PlanPatterns",
                "AssignedSiteManagingTagVersions",
                "AssignedSiteManagingTags",
                "AssignedSites",
                "AssignedSiteVersions",
                "PlanRegistrations",
                "PlanRegistrationVersions",
                "RegistrationDevices",
                "RegistrationDeviceVersions",
                "Holidays",
                "HolidayVersions",
                "WorkingTimeRuleSettings",
                "WorkingTimeRuleSettingsVersions",
                "BreakPolicyRuleVersions",
                "BreakPolicyRules",
                "BreakPolicyVersions",
                "BreakPolicies",
                "DeviceTokens",
                "DeviceTokenVersions",
                "PayDayTypeRuleVersions",
                "PayDayTypeRules",
                "PayTimeBandRuleVersions",
                "PayTimeBandRules",
                "AssignedSiteRuleSetAssignmentsVersions",
                "AssignedSiteRuleSetAssignments",
                "PayrollIntegrationSettings",
                "PayrollIntegrationSettingsVersions",
                "PayrollTransferLines",
                "PayrollTransferLineVersions",
            };

            var firstRunNotDone = true;

            foreach (var modelName in modelNames)
            {
                try
                {
                    if (firstRunNotDone)
                    {
                        DbContext.Database.ExecuteSqlRaw(
                            $"SET FOREIGN_KEY_CHECKS = 0;TRUNCATE `{DatabaseName}`.`{modelName}`");
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message == $"Unknown database '{DatabaseName}'")
                    {
                        firstRunNotDone = false;
                    }
                    else
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        private void ClearFile()
        {
            _path = System.Reflection.Assembly.GetExecutingAssembly().CodeBase;
            _path = Path.GetDirectoryName(_path)?.Replace(@"file:\", "");

            var picturePath = _path + @"\output\dataFolder\picture\Deleted";

            var diPic = new DirectoryInfo(picturePath);

            try
            {
                foreach (var file in diPic.GetFiles())
                {
                    file.Delete();
                }
            }
            catch
            {
                // ignored
            }
        }

        protected virtual void DoSetup()
        {
        }
    }
}