// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PlanRegistrationPayLine : PnBase
{
    public int PlanRegistrationId { get; set; }
    public virtual PlanRegistration PlanRegistration { get; set; }

    public string PayCode { get; set; }
    public string? PayrollCode { get; set; }

    public double Hours { get; set; }
    public int HoursInSeconds { get; set; }

    public int? PayRuleSetId { get; set; }
    public DateTime CalculatedAt { get; set; }
}
