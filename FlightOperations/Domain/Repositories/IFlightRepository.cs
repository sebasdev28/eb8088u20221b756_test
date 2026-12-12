using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;

namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Repositories;

/// <summary>Defines persistence operations for Flight Operations aggregates.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public interface IFlightRepository
{
    /// <summary>Finds a flight by its API-level idempotency key.</summary>
    /// <param name="flightNumber">The flight number.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The matching flight, or <see langword="null"/> when it does not exist.</returns>
    Task<Flight?> FindByFlightNumberAsync(string flightNumber, CancellationToken cancellationToken);

    /// <summary>Finds a flight by its generated identifier.</summary>
    /// <param name="id">Flight identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The flight, or <see langword="null"/> when it does not exist.</returns>
    Task<Flight?> FindByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>Adds a newly created flight to the current unit of work.</summary>
    /// <param name="flight">The flight to persist.</param>
    void Add(Flight flight);
}
