// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using eForm.Infrastructure.Constants;
    using Infrastructure.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;

    [TestFixture]
    public class PictureSnapshotUTest : DbTestFixture
    {
        [Test]
        public async Task PictureSnapshot_Save_DoesSave()
        {
            // Arrange
            var assignedSite = new AssignedSite
            {
                SiteId = 1,
            };
            await assignedSite.Create(DbContext);

            var planRegistration = new PlanRegistration
            {
                SdkSitId = 1,
                Date = DateTime.Now,
                UpdatedByUserId = 1,
                CreatedByUserId = 1,
            };
            await planRegistration.Create(DbContext);

            var pictureSnapshot = new PictureSnapshot
            {
                PlanRegistrationId = planRegistration.Id,
                PictureHash = "abc123def456hash",
                RegistrationType = "Start1StartedAt",
                CreatedByUserId = 1,
                UpdatedByUserId = 1,
            };

            // Act
            await pictureSnapshot.Create(DbContext);

            var pictureSnapshotList = DbContext.PictureSnapshots
                .AsNoTracking()
                .ToList();

            var pictureSnapshotVersionsList = DbContext.PictureSnapshotVersions.AsNoTracking().ToList();

            // Assert
            Assert.That(pictureSnapshotList.Count, Is.EqualTo(1));
            Assert.That(pictureSnapshotVersionsList.Count, Is.EqualTo(1));
            Assert.That(pictureSnapshotList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
            Assert.That(pictureSnapshotList[0].CreatedByUserId, Is.EqualTo(pictureSnapshot.CreatedByUserId));
            Assert.That(pictureSnapshotList[0].UpdatedByUserId, Is.EqualTo(pictureSnapshot.UpdatedByUserId));
            Assert.That(pictureSnapshotList[0].PlanRegistrationId, Is.EqualTo(pictureSnapshot.PlanRegistrationId));
            Assert.That(pictureSnapshotList[0].PictureHash, Is.EqualTo(pictureSnapshot.PictureHash));
            Assert.That(pictureSnapshotList[0].RegistrationType, Is.EqualTo(pictureSnapshot.RegistrationType));
            Assert.That(pictureSnapshotList[0].Id, Is.EqualTo(pictureSnapshot.Id));
            Assert.That(pictureSnapshotList[0].Version, Is.EqualTo(1));

            // versions
            Assert.That(pictureSnapshotVersionsList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
            Assert.That(pictureSnapshotVersionsList[0].CreatedByUserId, Is.EqualTo(pictureSnapshot.CreatedByUserId));
            Assert.That(pictureSnapshotVersionsList[0].UpdatedByUserId, Is.EqualTo(pictureSnapshot.UpdatedByUserId));
            Assert.That(pictureSnapshotVersionsList[0].PlanRegistrationId, Is.EqualTo(pictureSnapshot.PlanRegistrationId));
            Assert.That(pictureSnapshotVersionsList[0].PictureHash, Is.EqualTo(pictureSnapshot.PictureHash));
            Assert.That(pictureSnapshotVersionsList[0].RegistrationType, Is.EqualTo(pictureSnapshot.RegistrationType));
            Assert.That(pictureSnapshotVersionsList[0].PictureSnapshotId, Is.EqualTo(pictureSnapshot.Id));
            Assert.That(pictureSnapshotVersionsList[0].Version, Is.EqualTo(1));
        }

        [Test]
        public async Task PictureSnapshot_Update_DoesUpdate()
        {
            // Arrange
            var assignedSite = new AssignedSite
            {
                SiteId = 1,
            };
            await assignedSite.Create(DbContext);

            var planRegistration = new PlanRegistration
            {
                SdkSitId = 1,
                Date = DateTime.Now,
                UpdatedByUserId = 1,
                CreatedByUserId = 1,
            };
            await planRegistration.Create(DbContext);

            var pictureSnapshot = new PictureSnapshot
            {
                PlanRegistrationId = planRegistration.Id,
                PictureHash = "abc123def456hash",
                RegistrationType = "Start1StartedAt",
                CreatedByUserId = 1,
                UpdatedByUserId = 1,
            };
            await pictureSnapshot.Create(DbContext);

            // Act
            var pictureSnapshotOld = await DbContext.PictureSnapshots.AsNoTracking().FirstOrDefaultAsync();

            pictureSnapshot.PictureHash = "xyz789newhash";
            pictureSnapshot.RegistrationType = "Stop1StoppedAt";
            await pictureSnapshot.Update(DbContext);

            var pictureSnapshotList = DbContext.PictureSnapshots.AsNoTracking().ToList();
            var pictureSnapshotVersionsList = DbContext.PictureSnapshotVersions.AsNoTracking().ToList();

            // Assert
            Assert.That(pictureSnapshotList.Count, Is.EqualTo(1));
            Assert.That(pictureSnapshotVersionsList.Count, Is.EqualTo(2));
            Assert.That(pictureSnapshotList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
            Assert.That(pictureSnapshotList[0].PictureHash, Is.EqualTo(pictureSnapshot.PictureHash));
            Assert.That(pictureSnapshotList[0].RegistrationType, Is.EqualTo(pictureSnapshot.RegistrationType));
            Assert.That(pictureSnapshotList[0].Version, Is.EqualTo(2));

            // versions
            Assert.That(pictureSnapshotVersionsList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
            Assert.That(pictureSnapshotVersionsList[0].PictureHash, Is.EqualTo(pictureSnapshotOld.PictureHash));
            Assert.That(pictureSnapshotVersionsList[0].RegistrationType, Is.EqualTo(pictureSnapshotOld.RegistrationType));
            Assert.That(pictureSnapshotVersionsList[0].Version, Is.EqualTo(1));

            Assert.That(pictureSnapshotVersionsList[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
            Assert.That(pictureSnapshotVersionsList[1].PictureHash, Is.EqualTo(pictureSnapshot.PictureHash));
            Assert.That(pictureSnapshotVersionsList[1].RegistrationType, Is.EqualTo(pictureSnapshot.RegistrationType));
            Assert.That(pictureSnapshotVersionsList[1].Version, Is.EqualTo(2));
        }

        [Test]
        public async Task PictureSnapshot_Delete_DoesDelete()
        {
            // Arrange
            var assignedSite = new AssignedSite
            {
                SiteId = 1,
            };
            await assignedSite.Create(DbContext);

            var planRegistration = new PlanRegistration
            {
                SdkSitId = 1,
                Date = DateTime.Now,
                UpdatedByUserId = 1,
                CreatedByUserId = 1,
            };
            await planRegistration.Create(DbContext);

            var pictureSnapshot = new PictureSnapshot
            {
                PlanRegistrationId = planRegistration.Id,
                PictureHash = "abc123def456hash",
                RegistrationType = "Start1StartedAt",
                CreatedByUserId = 1,
                UpdatedByUserId = 1,
            };
            await pictureSnapshot.Create(DbContext);

            // Act
            var pictureSnapshotOld = await DbContext.PictureSnapshots.AsNoTracking().FirstOrDefaultAsync();
            await pictureSnapshot.Delete(DbContext);

            var pictureSnapshotList = DbContext.PictureSnapshots.AsNoTracking().ToList();
            var pictureSnapshotVersionsList = DbContext.PictureSnapshotVersions.AsNoTracking().ToList();

            // Assert
            Assert.That(pictureSnapshotList.Count, Is.EqualTo(1));
            Assert.That(pictureSnapshotVersionsList.Count, Is.EqualTo(2));
            Assert.That(pictureSnapshotList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
            Assert.That(pictureSnapshotList[0].Version, Is.EqualTo(2));

            // versions
            Assert.That(pictureSnapshotVersionsList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
            Assert.That(pictureSnapshotVersionsList[0].Version, Is.EqualTo(1));

            Assert.That(pictureSnapshotVersionsList[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
            Assert.That(pictureSnapshotVersionsList[1].Version, Is.EqualTo(2));
        }
    }
}
