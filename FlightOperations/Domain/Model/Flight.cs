using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Model;

namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;

/// <summary>Flight Operations aggregate representing a scheduled or dispatched flight.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class Flight : AggregateRoot
{
    private Flight()
    {
        FlightNumber = string.Empty;
    }

    /// <summary>Creates a flight using the aircraft and operation details supplied by the request.</summary>
    /// <param name="aircraftId">The logical Fleet aggregate identifier.</param>
    /// <param name="flightNumber">The airline flight number.</param>
    /// <param name="passengerCount">The number of passengers on the flight.</param>
    /// <param name="flightStatus">The requested flight lifecycle status.</param>
    /// <param name="departureTime">The UTC departure timestamp.</param>
    public Flight(
        int aircraftId,
        string flightNumber,
        int passengerCount,
        EFlightStatus flightStatus,
        DateTime departureTime)
    {
        AircraftId = aircraftId;
        FlightNumber = flightNumber;
        PassengerCount = passengerCount;
        FlightStatus = flightStatus;
        DepartureTime = departureTime;
    }

    /// <summary>Gets the logical identifier of the aircraft assigned to this flight.</summary>
    public int AircraftId { get; private set; }

    /// <summary>Gets the airline flight number.</summary>
    public string FlightNumber { get; private set; }

    /// <summary>Gets the passenger count.</summary>
    public int PassengerCount { get; private set; }

    /// <summary>Gets the lifecycle status.</summary>
    public EFlightStatus FlightStatus { get; private set; }

    /// <summary>Gets the UTC departure timestamp.</summary>
    public DateTime DepartureTime { get; private set; }
}
