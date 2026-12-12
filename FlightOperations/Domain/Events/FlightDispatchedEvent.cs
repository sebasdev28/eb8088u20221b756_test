using Cortex.Mediator.Notifications;

namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Events;

/// <summary>Notification emitted after a new flight has been persisted for dispatch.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record FlightDispatchedEvent(
    int AircraftId,
    int FlightId,
    DateTime DepartureTime) : INotification;
