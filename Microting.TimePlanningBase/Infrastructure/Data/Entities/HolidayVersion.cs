// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class HolidayVersion : PnBase
{
    public int HolidayId { get; set; }
    public string Name { get; set; }
    public DateTime Date { get; set; }
    public double DayOffPercentage { get; set; } = 100.0;
}
