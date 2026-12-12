using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;

namespace AmericanAirlines.FleetManagement.u20221b756.Interfaces.Transform;

/// <summary>Maps a Flight aggregate into the public flight resource without audit properties.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class FlightAssembler
{
    /// <summary>Creates the API representation of a stored flight.</summary>
    /// <param name="flight">The flight aggregate.</param>
    /// <returns>A response resource containing its generated ID and public attributes.</returns>
    public FlightResource ToResource(Flight flight) =>
        new(
            flight.Id,
            flight.AircraftId,
            flight.FlightNumber,
            flight.PassengerCount,
            FlightStatusName(flight.FlightStatus),
            flight.DepartureTime);

    private static string FlightStatusName(EFlightStatus status) => status switch
    {
        EFlightStatus.Scheduled => "SCHEDULED",
        EFlightStatus.InFlight => "IN_FLIGHT",
        EFlightStatus.Completed => "COMPLETED",
        EFlightStatus.Cancelled => "CANCELLED",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };
}

/// <summary>Public response shape for a flight.</summary>
/// <param name="Id">Generated flight identifier.</param>
/// <param name="AircraftId">Assigned aircraft identifier.</param>
/// <param name="FlightNumber">Airline flight number.</param>
/// <param name="PassengerCount">Passenger count.</param>
/// <param name="FlightStatus">Uppercase flight status.</param>
/// <param name="DepartureTime">UTC departure timestamp.</param>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record FlightResource(
    int Id,
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    string FlightStatus,
    DateTime DepartureTime);
