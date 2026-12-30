// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.TimePlanningBase.Infrastructure.Data.Entities;
using NUnit.Framework;

namespace Microting.TimePlanningBase.Tests;

[TestFixture]
public class PayrollTransferLineUTest : DbTestFixture
{
    private async Task<PlanRegistration> CreatePlanRegistrationAsync()
    {
        var pr = new PlanRegistration
        {
            SdkSitId = 1,
            Date = DateTime.UtcNow.Date,
            PlanText = "Test Plan",
            PlanHours = 8.0,
            PlanHoursInSeconds = 28800
        };
        await pr.Create(DbContext).ConfigureAwait(false);
        return pr;
    }

    private static PayrollTransferLine BuildLine(int planRegistrationId, int payrollSystem) => new()
    {
        PlanRegistrationId = planRegistrationId,
        PayCode = "NORMAL",
        PayrollSystem = payrollSystem,
        ExternalRecordId = "98765",
        HoursInSecondsSent = 27000,
        EntryDate = new DateTime(2026, 12, 1),
        Status = 0
    };

    [Test]
    public async Task PayrollTransferLine_Create_DoesCreate()
    {
        var pr = await CreatePlanRegistrationAsync();
        var line = BuildLine(pr.Id, 3);
        line.TransferredAt = new DateTime(2026, 12, 2, 10, 0, 0);
        await line.Create(DbContext).ConfigureAwait(false);

        var lines = DbContext.PayrollTransferLines.AsNoTracking().ToList();
        var versions = DbContext.PayrollTransferLineVersions.AsNoTracking().ToList();
        Assert.That(lines.Count, Is.EqualTo(1));
        Assert.That(versions.Count, Is.EqualTo(1));
        Assert.That(lines[0].PlanRegistrationId, Is.EqualTo(pr.Id));
        Assert.That(lines[0].PayCode, Is.EqualTo("NORMAL"));
        Assert.That(lines[0].PayrollSystem, Is.EqualTo(3));
        Assert.That(lines[0].ExternalRecordId, Is.EqualTo("98765"));
        Assert.That(lines[0].HoursInSecondsSent, Is.EqualTo(27000));
        Assert.That(lines[0].EntryDate, Is.EqualTo(new DateTime(2026, 12, 1)));
        Assert.That(lines[0].Status, Is.EqualTo(0));
        Assert.That(lines[0].TransferredAt, Is.EqualTo(new DateTime(2026, 12, 2, 10, 0, 0)));
        Assert.That(lines[0].Error, Is.Null);
        Assert.That(lines[0].Version, Is.EqualTo(1));
        Assert.That(versions[0].PayrollTransferLineId, Is.EqualTo(lines[0].Id));
        Assert.That(versions[0].PayCode, Is.EqualTo("NORMAL"));
        Assert.That(versions[0].HoursInSecondsSent, Is.EqualTo(27000));
    }

    [Test]
    public async Task PayrollTransferLine_DuplicateKey_Throws()
    {
        var pr = await CreatePlanRegistrationAsync();
        await BuildLine(pr.Id, 3).Create(DbContext).ConfigureAwait(false);

        // Ends at the throw: a context is not reused after a failed SaveChanges
        // (production uses a fresh context per request).
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await BuildLine(pr.Id, 3).Create(DbContext).ConfigureAwait(false));
    }

    [Test]
    public async Task PayrollTransferLine_SameKeyDifferentPayrollSystem_DoesCreate()
    {
        var pr = await CreatePlanRegistrationAsync();
        await BuildLine(pr.Id, 3).Create(DbContext).ConfigureAwait(false);
        await BuildLine(pr.Id, 1).Create(DbContext).ConfigureAwait(false);

        Assert.That(DbContext.PayrollTransferLines.AsNoTracking().Count(), Is.EqualTo(2));
    }

    [Test]
    public async Task PayrollTransferLine_NullPayCode_Throws()
    {
        var pr = await CreatePlanRegistrationAsync();
        var line = BuildLine(pr.Id, 3);
        line.PayCode = null;

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await line.Create(DbContext).ConfigureAwait(false));
    }

    [Test]
    public async Task PayrollTransferLine_PayCode255Chars_Saves()
    {
        var pr = await CreatePlanRegistrationAsync();
        var payCode = new string('P', 255);
        var line = BuildLine(pr.Id, 3);
        line.PayCode = payCode;
        await line.Create(DbContext).ConfigureAwait(false);

        var lines = DbContext.PayrollTransferLines.AsNoTracking().ToList();
        var versions = DbContext.PayrollTransferLineVersions.AsNoTracking().ToList();
        Assert.That(lines.Count, Is.EqualTo(1));
        Assert.That(lines[0].PayCode, Is.EqualTo(payCode));
        Assert.That(versions[0].PayCode, Is.EqualTo(payCode));
    }
}
