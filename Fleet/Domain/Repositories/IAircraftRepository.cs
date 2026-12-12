using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;

namespace AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Repositories;

/// <summary>Defines persistence operations for Fleet aggregates.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public interface IAircraftRepository
{
    /// <summary>Finds one aircraft by its identifier.</summary>
    /// <param name="id">Aircraft identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The aircraft, or <see langword="null"/> when it does not exist.</returns>
    Task<Aircraft?> FindByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>Returns all stored aircraft.</summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The stored aircraft collection.</returns>
    Task<IReadOnlyList<Aircraft>> ListAsync(CancellationToken cancellationToken);

    /// <summary>Marks an aircraft for persistence after a domain state change.</summary>
    /// <param name="aircraft">The changed aggregate.</param>
    void Update(Aircraft aircraft);
}
