namespace AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;

/// <summary>Defines the inclusive calendar-date interval used to calculate aircraft availability.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record MaintenancePeriod
{
    /// <summary>Initializes an immutable maintenance interval.</summary>
    /// <param name="startDate">First available date in the interval.</param>
    /// <param name="endDate">Last available date in the interval.</param>
    /// <exception cref="ArgumentException">Thrown when the interval ends before it starts.</exception>
    public MaintenancePeriod(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("The maintenance period end date must not precede its start date.");
        }

        StartDate = startDate;
        EndDate = endDate;
    }

    private MaintenancePeriod()
    {
    }

    /// <summary>Gets the inclusive first date of the interval.</summary>
    public DateOnly StartDate { get; private init; }

    /// <summary>Gets the inclusive last date of the interval.</summary>
    public DateOnly EndDate { get; private init; }

    /// <summary>Determines whether the supplied date falls inside the interval.</summary>
    /// <param name="date">The date to check.</param>
    /// <returns><see langword="true"/> when the date is within the inclusive interval.</returns>
    public bool Contains(DateOnly date) => date >= StartDate && date <= EndDate;
}
