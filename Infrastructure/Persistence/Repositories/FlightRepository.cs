using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u20221b756.Infrastructure.Persistence.Repositories;

/// <summary>EF Core repository for Flight Operations aggregates.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class FlightRepository(FleetManagementDbContext context) : IFlightRepository
{
    /// <inheritdoc />
    public Task<Flight?> FindByFlightNumberAsync(
        string flightNumber,
        CancellationToken cancellationToken) =>
        context.Flights.SingleOrDefaultAsync(
            flight => flight.FlightNumber == flightNumber,
            cancellationToken);

    /// <inheritdoc />
    public Task<Flight?> FindByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Flights.SingleOrDefaultAsync(flight => flight.Id == id, cancellationToken);

    /// <inheritdoc />
    public void Add(Flight flight) => context.Flights.Add(flight);
}
