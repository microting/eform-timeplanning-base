// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PlanPatternDayVersion : PnBase
{
    public int PlanPatternDayId { get; set; }
    public int PlanPatternId { get; set; }
    public int WeekIndex { get; set; }
    public int DayOfWeek { get; set; }
    public string PlanText { get; set; }
}
