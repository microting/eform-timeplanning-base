// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.TimePlanningBase.Infrastructure.Data.Entities;
using NUnit.Framework;

namespace Microting.TimePlanningBase.Tests;

[TestFixture]
public class DataLonDanLonFieldsUTest : DbTestFixture
{
    [Test]
    public async Task AssignedSite_EmployeeIds_RoundTrip()
    {
        var site = new AssignedSite { SiteId = 1, DataLonEmployeeId = "DL-1001", DanLonEmployeeId = "DNL-2002" };
        await site.Create(DbContext).ConfigureAwait(false);

        var loaded = await DbContext.AssignedSites.AsNoTracking().FirstAsync(x => x.Id == site.Id);
        Assert.That(loaded.DataLonEmployeeId, Is.EqualTo("DL-1001"));
        Assert.That(loaded.DanLonEmployeeId, Is.EqualTo("DNL-2002"));

        var tracked = await DbContext.AssignedSites.FirstAsync(x => x.Id == site.Id);
        tracked.DataLonEmployeeId = null;
        await tracked.Update(DbContext).ConfigureAwait(false);

        loaded = await DbContext.AssignedSites.AsNoTracking().FirstAsync(x => x.Id == site.Id);
        Assert.That(loaded.DataLonEmployeeId, Is.Null);
        Assert.That(loaded.DanLonEmployeeId, Is.EqualTo("DNL-2002"));
        var versions = DbContext.AssignedSiteVersions.AsNoTracking()
            .Where(v => v.AssignedSiteId == site.Id).OrderBy(v => v.Version).ToList();
        Assert.That(versions.Count, Is.EqualTo(2));
        Assert.That(versions[0].DataLonEmployeeId, Is.EqualTo("DL-1001"));
        Assert.That(versions[0].DanLonEmployeeId, Is.EqualTo("DNL-2002"));
        Assert.That(versions[1].DataLonEmployeeId, Is.Null);
    }

    [Test]
    public async Task Settings_PayrollCodes_RoundTrip()
    {
        var settings = new PayrollIntegrationSettings
        {
            PayrollSystem = 2,
            ExternalCompanyRef = "COMP-1",
            VacationPayrollCode = "V100",
            SickPayrollCode = "S200",
            OtherAbsencePayrollCode = "O300"
        };
        await settings.Create(DbContext).ConfigureAwait(false);

        var loaded = await DbContext.PayrollIntegrationSettings.AsNoTracking().FirstAsync(x => x.Id == settings.Id);
        Assert.That(loaded.ExternalCompanyRef, Is.EqualTo("COMP-1"));
        Assert.That(loaded.VacationPayrollCode, Is.EqualTo("V100"));
        Assert.That(loaded.SickPayrollCode, Is.EqualTo("S200"));
        Assert.That(loaded.OtherAbsencePayrollCode, Is.EqualTo("O300"));
        var version = DbContext.PayrollIntegrationSettingsVersions.AsNoTracking().Single();
        Assert.That(version.ExternalCompanyRef, Is.EqualTo("COMP-1"));
        Assert.That(version.VacationPayrollCode, Is.EqualTo("V100"));
        Assert.That(version.SickPayrollCode, Is.EqualTo("S200"));
        Assert.That(version.OtherAbsencePayrollCode, Is.EqualTo("O300"));
    }

    [Test]
    public async Task ExistingSettingsRow_SurvivesNewColumns()
    {
        var settings = new PayrollIntegrationSettings { PayrollSystem = 1, ApiKey = "u" };
        await settings.Create(DbContext).ConfigureAwait(false);

        var loaded = await DbContext.PayrollIntegrationSettings.AsNoTracking().FirstAsync(x => x.Id == settings.Id);
        Assert.That(loaded.ApiKey, Is.EqualTo("u"));
        Assert.That(loaded.ExternalCompanyRef, Is.Null);
        Assert.That(loaded.VacationPayrollCode, Is.Null);
    }
}
