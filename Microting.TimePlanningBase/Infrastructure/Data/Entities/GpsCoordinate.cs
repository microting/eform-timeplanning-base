// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.TimePlanningBase.Infrastructure.Data.Entities;

public class GpsCoordinate : PnBase
{
    public int PlanRegistrationId { get; set; }
    public virtual PlanRegistration PlanRegistration { get; set; }
    
    // Valid range: -90 to 90 degrees
    public double Latitude { get; set; }
    
    // Valid range: -180 to 180 degrees
    public double Longitude { get; set; }
    
    // Type of registration (e.g., "Start1StartedAt", "Stop1StoppedAt")
    public string RegistrationType { get; set; }
}
