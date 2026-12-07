/*
The MIT License (MIT)

Copyright (c) 2007 - 2025 Microting A/S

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
