// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PictureSnapshot : PnBase
{
    public int PlanRegistrationId { get; set; }
    public virtual PlanRegistration PlanRegistration { get; set; }

    // Hash of the picture (e.g., SHA-256)
    public string PictureHash { get; set; }

    // Type of registration (e.g., "Start1StartedAt", "Stop1StoppedAt")
    public string RegistrationType { get; set; }
    public string FileName { get; set; }
    public string FileExtension { get; set; }
}
