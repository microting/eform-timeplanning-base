// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PlanRegistrationContentHandoverRequestVersion : PnBase
{
    public int PlanRegistrationContentHandoverRequestId { get; set; }

    public DateTime Date { get; set; }

    public int FromSdkSitId { get; set; }
    public int ToSdkSitId { get; set; }

    public int FromPlanRegistrationId { get; set; }
    public int ToPlanRegistrationId { get; set; }

    public HandoverRequestStatus Status { get; set; } = HandoverRequestStatus.Pending;

    public string RequestedByComment { get; set; }
    public string DecisionComment { get; set; }

    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAtUtc { get; set; }

    public int? ShiftIndex { get; set; }
}
