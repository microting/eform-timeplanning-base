// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class BreakPolicy : PnBase
{
    public string Name { get; set; }

    // Optional condition: only apply split if the employee worked at least X minutes that day
    public int? AppliesOnlyIfWorkMinutesAtLeast { get; set; } // e.g. 360 (6 hours)

    // If true: any registered pause minutes beyond (unpaid+paid) count as unpaid
    public bool ExtraPauseCountsAsUnpaid { get; set; } = true;

    public virtual ICollection<BreakPolicyRule> Rules { get; set; } = new List<BreakPolicyRule>();
}
