// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class AbsenceRequest : PnBase
{
    public int RequestedBySdkSitId { get; set; }
    public int? DecidedBySdkSitId { get; set; }

    public AbsenceRequestStatus Status { get; set; } = AbsenceRequestStatus.Pending;

    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }

    public string RequestComment { get; set; }
    public string DecisionComment { get; set; }

    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DecidedAtUtc { get; set; }

    public virtual ICollection<AbsenceRequestDay> Days { get; set; } = new List<AbsenceRequestDay>();
}
