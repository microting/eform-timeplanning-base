// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class AssignedSiteRuleSetAssignmentsVersion : PnBase
{
    public int AssignedSiteRuleSetAssignmentsId { get; set; }
    public int AssignedSiteId { get; set; }
    public DateTime ValidFromDate { get; set; }
    public DateTime? ValidToDate { get; set; }
    public int? PayRuleSetId { get; set; }
    public int? WorkingTimeRuleSetId { get; set; }
    public int? BreakPolicyId { get; set; }
}
