namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;

/// <summary>Represents the lifecycle status of a commercial flight.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public enum EFlightStatus
{
    /// <summary>The flight is scheduled.</summary>
    Scheduled,

    /// <summary>The flight is currently airborne.</summary>
    InFlight,

    /// <summary>The flight has completed.</summary>
    Completed,

    /// <summary>The flight has been cancelled.</summary>
    Cancelled
}
