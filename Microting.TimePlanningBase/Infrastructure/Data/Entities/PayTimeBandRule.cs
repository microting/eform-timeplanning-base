// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PayTimeBandRule : PnBase
{
    public int PayDayTypeRuleId { get; set; }
    public virtual PayDayTypeRule PayDayTypeRule { get; set; }

    public int StartSecondOfDay { get; set; }
    public int EndSecondOfDay { get; set; }
    public string PayCode { get; set; }
    public string? PayrollCode { get; set; }
    public int Priority { get; set; }
}
