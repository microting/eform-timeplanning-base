// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PayDayRule : PnBase
{
    public int PayRuleSetId { get; set; }
    public virtual PayRuleSet PayRuleSet { get; set; }

    public string DayCode { get; set; }

    public virtual ICollection<PayTierRule> Tiers { get; set; } = new List<PayTierRule>();
}
