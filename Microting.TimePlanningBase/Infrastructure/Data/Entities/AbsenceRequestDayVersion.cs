// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class AbsenceRequestDayVersion : PnBase
{
    public int AbsenceRequestDayId { get; set; }
    public int AbsenceRequestId { get; set; }
    public DateTime Date { get; set; }
    public int MessageId { get; set; }
}
