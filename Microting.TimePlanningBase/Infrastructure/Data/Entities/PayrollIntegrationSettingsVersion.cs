// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class PayrollIntegrationSettingsVersion : PnBase
{
    public int PayrollIntegrationSettingsId { get; set; }
    public int PayrollSystem { get; set; }
    public int CutoffDay { get; set; }
    public string? ApiBaseUrl { get; set; }
    public string? ApiKey { get; set; }
    public string? ApiSecret { get; set; }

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
