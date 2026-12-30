// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class AssignedSiteManagingTagVersion : PnBase
{
    public int AssignedSiteManagingTagId { get; set; }
    public int AssignedSiteId { get; set; }
    public int TagId { get; set; }
}
