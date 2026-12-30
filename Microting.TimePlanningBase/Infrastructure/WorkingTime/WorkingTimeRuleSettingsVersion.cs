// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using Microting.TimePlanningBase.Infrastructure.Data.Entities;

namespace Microting.TimePlanningBase.Infrastructure.WorkingTime;

public class WorkingTimeRuleSettingsVersion : PnBase
{
    public int WorkingTimeRuleSettingsId { get; set; }

    // Core working time
    public TimeSpan WeeklyNormalHours { get; set; } = TimeSpan.FromHours(37);

    // Optional: only used if OvertimeBasis uses Daily
    public TimeSpan DailyNormalHours { get; set; } = TimeSpan.FromHours(7) + TimeSpan.FromMinutes(24); // 7h 24m

    // Rest rules
    public TimeSpan MinimumDailyRest { get; set; } = TimeSpan.FromHours(11);
    public TimeSpan MinimumWeeklyRest { get; set; } = TimeSpan.FromHours(24);
    public DayOfWeek WeekStartsOn { get; set; } = DayOfWeek.Monday;

    // Supplements
    public TimeSpan NightStart { get; set; } = new(17, 0, 0);
    public TimeSpan NightEnd { get; set; } = new(6, 0, 0);

    // Overtime calculation behavior
    public OvertimeBasis OvertimeBasis { get; set; } = OvertimeBasis.Weekly;

    // Break policy (optional but useful)
    public TimeSpan UnpaidBreakPerDay { get; set; } = TimeSpan.Zero;
    public TimeSpan PaidBreakPerDay { get; set; } = TimeSpan.Zero;

    // Meta / versioning (optional but recommended)
    public string RuleSetName { get; set; } = "Default";
    public int RuleSetVersion { get; set; } = 1;
}
