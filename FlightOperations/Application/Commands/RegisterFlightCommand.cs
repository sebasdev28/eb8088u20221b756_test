using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Application;
using Cortex.Mediator.Commands;

namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Commands;

/// <summary>Command carrying the client-supplied values required to register a flight.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record RegisterFlightCommand(
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    EFlightStatus FlightStatus,
    DateTime DepartureTime) : ICommand<Result<Flight>>;
