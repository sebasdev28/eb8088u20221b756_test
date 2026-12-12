using System.ComponentModel.DataAnnotations;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;

namespace AmericanAirlines.FleetManagement.u20221b756.Interfaces.Transform;

/// <summary>Validated POST body for registering a flight; the database ID is intentionally omitted.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record FlightRegistrationRequest
{
    /// <summary>Gets the target aircraft identifier.</summary>
    [Range(1, int.MaxValue)]
    public int AircraftId { get; init; }

    /// <summary>Gets the flight number used as the request idempotency key.</summary>
    [Required]
    [StringLength(32, MinimumLength = 1)]
    [RegularExpression(@".*\S.*")]
    public string FlightNumber { get; init; } = string.Empty;

    /// <summary>Gets the passenger count.</summary>
    [Range(0, int.MaxValue)]
    public int PassengerCount { get; init; }

    /// <summary>Gets the requested status, represented as an uppercase string in JSON.</summary>
    [Required]
    public EFlightStatus? FlightStatus { get; init; }

    /// <summary>Gets the departure time in yyyy-MM-dd HH:mm:ss format.</summary>
    [Required]
    public DateTime? DepartureTime { get; init; }
}
