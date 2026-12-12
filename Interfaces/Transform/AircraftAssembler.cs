using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;

namespace AmericanAirlines.FleetManagement.u20221b756.Interfaces.Transform;

/// <summary>Maps Fleet aggregates to public resources without internal audit timestamps.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class AircraftAssembler
{
    /// <summary>Creates a public resource for the supplied aircraft.</summary>
    /// <param name="aircraft">The Fleet aggregate.</param>
    /// <returns>The resource with calculated operational status and maintenance period.</returns>
    public AircraftResource ToResource(Aircraft aircraft) =>
        new(
            aircraft.Id,
            aircraft.TailNumber,
            aircraft.Model,
            new MaintenancePeriodResource(
                aircraft.MaintenancePeriod.StartDate,
                aircraft.MaintenancePeriod.EndDate),
            aircraft.OperationalStatus.ToString(),
            aircraft.ActiveFlightId);
}

/// <summary>Public response shape for a maintenance period.</summary>
/// <param name="StartDate">Inclusive first date.</param>
/// <param name="EndDate">Inclusive last date.</param>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record MaintenancePeriodResource(DateOnly StartDate, DateOnly EndDate);

/// <summary>Public response shape for an aircraft.</summary>
/// <param name="Id">Aircraft identifier.</param>
/// <param name="TailNumber">Aircraft registration number.</param>
/// <param name="Model">Aircraft model description.</param>
/// <param name="MaintenancePeriod">Inclusive operating interval.</param>
/// <param name="OperationalStatus">Calculated operational status.</param>
/// <param name="ActiveFlightId">Currently assigned flight, if any.</param>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record AircraftResource(
    int Id,
    string TailNumber,
    string Model,
    MaintenancePeriodResource MaintenancePeriod,
    string OperationalStatus,
    int? ActiveFlightId);
