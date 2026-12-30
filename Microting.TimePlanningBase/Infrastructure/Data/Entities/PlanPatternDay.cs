// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

/// <summary>
/// One day of a <see cref="PlanPattern"/> rotation.
/// </summary>
public class PlanPatternDay : PnBase
{
    public int PlanPatternId { get; set; }
    public virtual PlanPattern PlanPattern { get; set; }

    /// <summary>Week of the rotation, 0 .. RotationWeeks - 1.</summary>
    public int WeekIndex { get; set; }

    /// <summary>
    /// ISO day of week, 0 = Monday ... 6 = Sunday. This is NOT
    /// <see cref="System.DayOfWeek"/> (where 0 = Sunday); it matches ISO weeks
    /// and the rule that <see cref="Entities.PlanPattern.AnchorDate"/> is a Monday.
    /// </summary>
    public int DayOfWeek { get; set; }

    /// <summary>
    /// Canonical plan text, e.g. <c>7:00-15:00/0.5</c>. Null or empty means
    /// no plan that day.
    /// </summary>
    public string PlanText { get; set; }
}
