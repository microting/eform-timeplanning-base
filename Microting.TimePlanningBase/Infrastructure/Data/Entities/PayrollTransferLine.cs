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
