/*
The MIT License (MIT)

Copyright (c) 2007 - 2025 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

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
