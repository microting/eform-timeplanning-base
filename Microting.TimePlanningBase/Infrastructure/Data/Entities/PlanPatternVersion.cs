// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PlanPatternVersion : PnBase
{
    public int PlanPatternId { get; set; }
    public int AssignedSiteId { get; set; }
    public int RotationWeeks { get; set; }
    public DateTime AnchorDate { get; set; }
    public DateTime ValidFrom { get; set; }
}
