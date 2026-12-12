using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u20221b756.Infrastructure.Persistence.Repositories;

/// <summary>EF Core repository for Fleet aircraft aggregates.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class AircraftRepository(FleetManagementDbContext context) : IAircraftRepository
{
    /// <inheritdoc />
    public Task<Aircraft?> FindByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Aircrafts.SingleOrDefaultAsync(aircraft => aircraft.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Aircraft>> ListAsync(CancellationToken cancellationToken) =>
        await context.Aircrafts.AsNoTracking().OrderBy(aircraft => aircraft.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public void Update(Aircraft aircraft) => context.Aircrafts.Update(aircraft);
}
