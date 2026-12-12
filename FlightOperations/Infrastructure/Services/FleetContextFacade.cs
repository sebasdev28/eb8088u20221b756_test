using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Services;

namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Infrastructure.Services;

/// <summary>Translates Fleet repository access into the dispatch-oriented Flight Operations contract.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class FleetContextFacade(IAircraftRepository aircraftRepository) : IFleetContextFacade
{
    /// <summary>Returns an aircraft snapshot used to decide whether dispatch is allowed.</summary>
    /// <param name="aircraftId">The aircraft identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The readiness snapshot, or <see langword="null"/> when it is not found.</returns>
    public Task<FleetAircraftReadiness?> FindAircraftForDispatchAsync(
        int aircraftId,
        CancellationToken cancellationToken) =>
        FindReadinessAsync(aircraftId, cancellationToken);

    private async Task<FleetAircraftReadiness?> FindReadinessAsync(
        int aircraftId,
        CancellationToken cancellationToken)
    {
        var aircraft = await aircraftRepository.FindByIdAsync(aircraftId, cancellationToken);
        return aircraft is null
            ? null
            : new FleetAircraftReadiness(
                aircraft.OperationalStatus == EOperationalStatus.MaintenanceRequired,
                aircraft.IsReadyForFlight());
    }
}
