// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PayDayTypeRule : PnBase
{
    public int PayRuleSetId { get; set; }
    public virtual PayRuleSet PayRuleSet { get; set; }

    public DayType DayType { get; set; }
    public string DefaultPayCode { get; set; }
    public int Priority { get; set; }

    public virtual ICollection<PayTimeBandRule> TimeBandRules { get; set; } = new List<PayTimeBandRule>();
}
