// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PayRuleSet : PnBase
{
    public string Name { get; set; }
    public virtual ICollection<PayDayRule> DayRules { get; set; } = new List<PayDayRule>();

    public HolidayPaidOffMode HolidayPaidOffMode { get; set; }
    public int? HolidayPaidOffFixedSeconds { get; set; }
    public string HolidayPaidOffPayCode { get; set; }

    public virtual ICollection<PayDayTypeRule> DayTypeRules { get; set; } = new List<PayDayTypeRule>();
}
