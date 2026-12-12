using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Model;

namespace AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;

/// <summary>Fleet aggregate that owns aircraft identity, availability, and active-flight assignment.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class Aircraft : AggregateRoot
{
    private Aircraft()
    {
        TailNumber = string.Empty;
        Model = string.Empty;
        MaintenancePeriod = new MaintenancePeriod(DateOnly.MinValue, DateOnly.MaxValue);
    }

    /// <summary>Creates an aircraft with its seeded or assigned identifier.</summary>
    /// <param name="id">Aircraft identifier.</param>
    /// <param name="tailNumber">Aircraft registration number.</param>
    /// <param name="model">Aircraft model description.</param>
    /// <param name="maintenancePeriod">Inclusive operating date interval.</param>
    public Aircraft(int id, string tailNumber, string model, MaintenancePeriod maintenancePeriod)
    {
        Id = id;
        TailNumber = tailNumber;
        Model = model;
        MaintenancePeriod = maintenancePeriod;
    }

    /// <summary>Gets the aircraft registration number.</summary>
    public string TailNumber { get; private set; }

    /// <summary>Gets the aircraft model description.</summary>
    public string Model { get; private set; }

    /// <summary>Gets the inclusive operating date interval.</summary>
    public MaintenancePeriod MaintenancePeriod { get; private set; }

    /// <summary>Gets the calculated operational status; this value is never persisted.</summary>
    public EOperationalStatus OperationalStatus =>
        MaintenancePeriod.Contains(DateOnly.FromDateTime(DateTime.UtcNow))
            ? EOperationalStatus.Available
            : EOperationalStatus.MaintenanceRequired;

    /// <summary>Gets the flight currently assigned to the aircraft, if any.</summary>
    public int? ActiveFlightId { get; private set; }

    /// <summary>Determines whether the aircraft is available for a new flight.</summary>
    /// <returns><see langword="true"/> when available and not already assigned.</returns>
    public bool IsReadyForFlight() =>
        ActiveFlightId is null && OperationalStatus == EOperationalStatus.Available;

    /// <summary>Assigns a dispatched flight to this aircraft.</summary>
    /// <param name="flightId">The dispatched flight identifier.</param>
    /// <returns><see langword="true"/> if the assignment was applied; otherwise, <see langword="false"/>.</returns>
    public bool AssignFlight(int flightId)
    {
        if (!IsReadyForFlight())
        {
            return false;
        }

        ActiveFlightId = flightId;
        return true;
    }

    /// <summary>Reports whether the supplied flight is already assigned to this aircraft.</summary>
    /// <param name="flightId">The flight identifier to check.</param>
    /// <returns><see langword="true"/> when this flight is already active.</returns>
    public bool HasActiveFlight(int flightId) => ActiveFlightId == flightId;
}
