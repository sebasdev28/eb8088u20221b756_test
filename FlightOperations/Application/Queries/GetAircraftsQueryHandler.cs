using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Application;
using Cortex.Mediator.Queries;

namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Queries;

/// <summary>Loads the aircraft collection for the Aircrafts endpoint.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class GetAircraftsQueryHandler(IAircraftRepository aircraftRepository)
    : IQueryHandler<GetAircraftsQuery, Result<IReadOnlyList<Aircraft>>>
{
    /// <summary>Handles the aircraft collection query.</summary>
    /// <param name="query">The collection query.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The current aircraft collection.</returns>
    public async Task<Result<IReadOnlyList<Aircraft>>> Handle(
        GetAircraftsQuery query,
        CancellationToken cancellationToken)
    {
        var aircraft = await aircraftRepository.ListAsync(cancellationToken);
        return Result<IReadOnlyList<Aircraft>>.Success(aircraft);
    }
}
