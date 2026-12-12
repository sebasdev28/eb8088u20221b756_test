using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Events;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Repositories;
using Cortex.Mediator.Notifications;

namespace AmericanAirlines.FleetManagement.u20221b756.Fleet.Application.EventHandlers;

/// <summary>Idempotently updates Fleet state after a Flight Operations dispatch notification.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class FlightDispatchedEventHandler(
    IAircraftRepository aircraftRepository,
    IFlightRepository flightRepository,
    IUnitOfWork unitOfWork)
    : INotificationHandler<FlightDispatchedEvent>
{
    /// <summary>Assigns the dispatched flight to its aircraft inside the active unit of work.</summary>
    /// <param name="notification">The flight dispatch event.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    public Task Handle(FlightDispatchedEvent notification, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var flight = await flightRepository.FindByIdAsync(notification.FlightId, token);
            if (flight is null)
            {
                throw new DomainRuleException("FlightNotFound", 404);
            }

            var aircraft = await aircraftRepository.FindByIdAsync(notification.AircraftId, token);
            if (aircraft is null)
            {
                throw new DomainRuleException("AircraftNotFound", 404);
            }

            if (aircraft.HasActiveFlight(notification.FlightId))
            {
                return true;
            }

            if (!aircraft.AssignFlight(notification.FlightId))
            {
                throw new DomainRuleException("AircraftBusy", 409);
            }

            aircraftRepository.Update(aircraft);
            await unitOfWork.SaveChangesAsync(token);
            return true;
        }, cancellationToken);
}
