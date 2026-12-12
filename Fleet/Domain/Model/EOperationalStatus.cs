namespace AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;

/// <summary>Describes whether an aircraft is within its configured operating period.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public enum EOperationalStatus
{
    /// <summary>The current date falls within the configured operating interval.</summary>
    Available,

    /// <summary>The current date falls outside the configured operating interval.</summary>
    MaintenanceRequired
}
