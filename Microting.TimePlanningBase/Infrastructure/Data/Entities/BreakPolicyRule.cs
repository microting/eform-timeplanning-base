// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class BreakPolicyRule : PnBase
{
    public int BreakPolicyId { get; set; }
    public virtual BreakPolicy BreakPolicy { get; set; }

    public DayOfWeek DayOfWeek { get; set; }  // Monday..Sunday

    public int UnpaidBreakMinutes { get; set; }  // e.g. 30
    public int PaidBreakMinutes { get; set; }    // e.g. 15
}
