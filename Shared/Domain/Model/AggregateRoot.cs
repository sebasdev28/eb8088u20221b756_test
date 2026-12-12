namespace AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Model;

/// <summary>Provides identity and automatically maintained audit timestamps for aggregates.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public abstract class AggregateRoot
{
    /// <summary>Gets the database-generated aggregate identifier.</summary>
    public int Id { get; protected set; }

    /// <summary>Gets the UTC creation timestamp maintained by persistence.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Gets the UTC last-update timestamp maintained by persistence.</summary>
    public DateTime UpdatedAt { get; private set; }

    internal void MarkCreated(DateTime utcNow)
    {
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    internal void MarkUpdated(DateTime utcNow) => UpdatedAt = utcNow;
}
