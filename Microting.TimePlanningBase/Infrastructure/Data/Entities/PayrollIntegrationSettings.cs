// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PayrollIntegrationSettings : PnBase
{
    /// <summary>
    /// 0 = None, 1 = DanLon, 2 = DataLon, 3 = Intect
    /// </summary>
    public int PayrollSystem { get; set; }

    /// <summary>
    /// Day of month for payroll cutoff lock (default 19).
    /// </summary>
    public int CutoffDay { get; set; } = 19;

    /// <summary>
    /// For future DataLon REST API integration.
    /// </summary>
    public string? ApiBaseUrl { get; set; }

    /// <summary>
    /// API username (INTECT: e-mail/username)
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>
    /// API password. Stored as plain text; never returned to clients.
    /// </summary>
    public string? ApiSecret { get; set; }

    /// <summary>
    /// External company id at the payroll system (INTECT CompanyId).
    /// </summary>
    public int? ExternalCompanyId { get; set; }

    /// <summary>
    /// External company reference at the payroll system (DataLøn/Danløn).
    /// </summary>
    [MaxLength(64)]
    public string? ExternalCompanyRef { get; set; }

    /// <summary>
    /// Payroll-system code (lønart) used for vacation absence.
    /// </summary>
    [MaxLength(64)]
    public string? VacationPayrollCode { get; set; }

    /// <summary>
    /// Payroll-system code (lønart) used for sick absence.
    /// </summary>
    [MaxLength(64)]
    public string? SickPayrollCode { get; set; }

    /// <summary>
    /// Payroll-system code (lønart) used for other absence.
    /// </summary>
    [MaxLength(64)]
    public string? OtherAbsencePayrollCode { get; set; }
}
