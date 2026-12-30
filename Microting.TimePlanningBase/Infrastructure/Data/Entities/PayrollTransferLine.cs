// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PayrollTransferLine : PnBase
{
    public int PlanRegistrationId { get; set; }

    [Required]
    [MaxLength(255)]
    public string PayCode { get; set; }

    public int PayrollSystem { get; set; }
    public string? ExternalRecordId { get; set; }
    public int HoursInSecondsSent { get; set; }
    public DateTime EntryDate { get; set; }

    /// <summary>
    /// 0 = Sent, 1 = Failed, 2 = Deleted
    /// </summary>
    public int Status { get; set; }

    public DateTime? TransferredAt { get; set; }
    public string? Error { get; set; }
}
