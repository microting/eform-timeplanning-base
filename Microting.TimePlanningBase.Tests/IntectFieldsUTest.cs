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
public class IntectFieldsUTest : DbTestFixture
{
    [Test]
    public async Task AssignedSite_IntectUserEmploymentId_RoundTrips()
    {
        var site = new AssignedSite { SiteId = 1, IntectUserEmploymentId = 4711 };
        await site.Create(DbContext).ConfigureAwait(false);

        var loaded = await DbContext.AssignedSites.AsNoTracking().FirstAsync(x => x.Id == site.Id);
        Assert.That(loaded.IntectUserEmploymentId, Is.EqualTo(4711));

        var tracked = await DbContext.AssignedSites.FirstAsync(x => x.Id == site.Id);
        tracked.IntectUserEmploymentId = null;
        await tracked.Update(DbContext).ConfigureAwait(false);

        loaded = await DbContext.AssignedSites.AsNoTracking().FirstAsync(x => x.Id == site.Id);
        Assert.That(loaded.IntectUserEmploymentId, Is.Null);
        var versions = DbContext.AssignedSiteVersions.AsNoTracking()
            .Where(v => v.AssignedSiteId == site.Id).OrderBy(v => v.Version).ToList();
        Assert.That(versions.Count, Is.EqualTo(2));
        Assert.That(versions[0].IntectUserEmploymentId, Is.EqualTo(4711));
        Assert.That(versions[1].IntectUserEmploymentId, Is.Null);
    }

    [Test]
    public async Task Settings_ExternalCompanyId_RoundTrips()
    {
        var settings = new PayrollIntegrationSettings { PayrollSystem = 3, ExternalCompanyId = 1234 };
        await settings.Create(DbContext).ConfigureAwait(false);

        var loaded = await DbContext.PayrollIntegrationSettings.AsNoTracking().FirstAsync(x => x.Id == settings.Id);
        Assert.That(loaded.ExternalCompanyId, Is.EqualTo(1234));
        var version = DbContext.PayrollIntegrationSettingsVersions.AsNoTracking().Single();
        Assert.That(version.ExternalCompanyId, Is.EqualTo(1234));
    }

    [Test]
    public async Task ExistingSettingsRow_SurvivesNewColumns()
    {
        var settings = new PayrollIntegrationSettings { PayrollSystem = 1, ApiKey = "u", ApiSecret = "p" };
        await settings.Create(DbContext).ConfigureAwait(false);

        var loaded = await DbContext.PayrollIntegrationSettings.AsNoTracking().FirstAsync(x => x.Id == settings.Id);
        Assert.That(loaded.ApiKey, Is.EqualTo("u"));
        Assert.That(loaded.ApiSecret, Is.EqualTo("p"));
        Assert.That(loaded.ExternalCompanyId, Is.Null);
    }
}
