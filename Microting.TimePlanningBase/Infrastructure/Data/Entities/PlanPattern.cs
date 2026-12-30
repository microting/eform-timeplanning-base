// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

/// <summary>
/// A repeating weekly plan for one worker. A pattern is only a generator: it
/// never replaces <see cref="PlanRegistration"/> rows, it is used to fill
/// PlanText on them, one row per day.
/// One active (non-removed) pattern per AssignedSiteId; enforced by the writer, not by the index.
/// </summary>
public class PlanPattern : PnBase
{
    public int AssignedSiteId { get; set; }
    public virtual AssignedSite AssignedSite { get; set; }

    /// <summary>Length of the rotation in weeks, valid 1-8.</summary>
    public int RotationWeeks { get; set; }

    /// <summary>The Monday that is week 1 (WeekIndex 0) of the rotation.</summary>
    public DateTime AnchorDate { get; set; }

    /// <summary>The pattern governs dates on or after this date.</summary>
    public DateTime ValidFrom { get; set; }

    public virtual ICollection<PlanPatternDay> Days { get; set; } = new List<PlanPatternDay>();
}
