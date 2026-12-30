// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class AssignedSiteRuleSetAssignments : PnBase
{
    public int AssignedSiteId { get; set; }
    public virtual AssignedSite AssignedSite { get; set; }

    public DateTime ValidFromDate { get; set; }
    public DateTime? ValidToDate { get; set; }

    public int? PayRuleSetId { get; set; }
    public virtual PayRuleSet PayRuleSet { get; set; }

    public int? WorkingTimeRuleSetId { get; set; }
    public virtual WorkingTimeRuleSet WorkingTimeRuleSet { get; set; }

    public int? BreakPolicyId { get; set; }
    public virtual BreakPolicy BreakPolicy { get; set; }
}
