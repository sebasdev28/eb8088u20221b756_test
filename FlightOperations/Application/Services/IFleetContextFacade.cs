namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Services;

/// <summary>Dispatch-oriented Fleet data translated across the bounded-context boundary.</summary>
/// <param name="RequiresMaintenance">Whether the operating period excludes the current date.</param>
/// <param name="IsReadyForFlight">Whether the aircraft can accept a new flight.</param>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record FleetAircraftReadiness(bool RequiresMaintenance, bool IsReadyForFlight);

/// <summary>Anti-Corruption Layer contract exposing Fleet concepts to Flight Operations.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public interface IFleetContextFacade
{
    /// <summary>Checks an aircraft's operational availability and dispatch readiness.</summary>
    /// <param name="aircraftId">The aircraft identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The readiness snapshot, or <see langword="null"/> when the aircraft is unknown.</returns>
    Task<FleetAircraftReadiness?> FindAircraftForDispatchAsync(
        int aircraftId,
        CancellationToken cancellationToken);
}
