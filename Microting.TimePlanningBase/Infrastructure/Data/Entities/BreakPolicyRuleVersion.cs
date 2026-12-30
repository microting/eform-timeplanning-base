// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class BreakPolicyRuleVersion : PnBase
{
    public int BreakPolicyRuleId { get; set; }
    public int BreakPolicyId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public int UnpaidBreakMinutes { get; set; }
    public int PaidBreakMinutes { get; set; }
}
