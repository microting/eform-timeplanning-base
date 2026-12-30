// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PayTierRule : PnBase
{
    public int PayDayRuleId { get; set; }
    public virtual PayDayRule PayDayRule { get; set; }

    public int? UpToSeconds { get; set; }
    public string PayCode { get; set; }
    public string? PayrollCode { get; set; }
    public int Order { get; set; }
}
