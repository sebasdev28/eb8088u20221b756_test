using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Services;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Events;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Localization;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Application;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Repositories;
using Cortex.Mediator;
using Cortex.Mediator.Commands;
using Microsoft.Extensions.Localization;

namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Commands;

/// <summary>Validates, persists, and atomically dispatches a flight through the Fleet ACL.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class RegisterFlightCommandHandler(
    IFlightRepository flightRepository,
    IFleetContextFacade fleetContextFacade,
    IUnitOfWork unitOfWork,
    IMediator mediator,
    IStringLocalizer<ApiMessages> messages)
    : ICommandHandler<RegisterFlightCommand, Result<Flight>>
{
    /// <summary>Executes flight registration and publishes its dispatch event inside one transaction.</summary>
    /// <param name="command">The flight registration command.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>A localized result containing the persisted flight or a business error.</returns>
    public Task<Result<Flight>> Handle(RegisterFlightCommand command, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var flightNumber = command.FlightNumber.Trim();
            if (command.DepartureTime > DateTime.UtcNow)
            {
                return Result<Flight>.Failure(messages["DepartureTimeCannotBeInFuture"], 400);
            }

            var existingFlight = await flightRepository.FindByFlightNumberAsync(
                flightNumber,
                token);
            if (existingFlight is not null)
            {
                return existingFlight.AircraftId == command.AircraftId
                    && existingFlight.PassengerCount == command.PassengerCount
                    && existingFlight.FlightStatus == command.FlightStatus
                    && existingFlight.DepartureTime == command.DepartureTime
                        ? Result<Flight>.Success(existingFlight)
                        : Result<Flight>.Failure(messages["FlightNumberAlreadyRegistered"], 409);
            }

            var aircraft = await fleetContextFacade.FindAircraftForDispatchAsync(
                command.AircraftId,
                token);
            if (aircraft is null)
            {
                return Result<Flight>.Failure(messages["AircraftNotFound"], 404);
            }

            if (aircraft.RequiresMaintenance)
            {
                return Result<Flight>.Failure(messages["AircraftRequiresMaintenance"], 400);
            }

            if (!aircraft.IsReadyForFlight)
            {
                return Result<Flight>.Failure(messages["AircraftBusy"], 409);
            }

            var flight = new Flight(
                command.AircraftId,
                flightNumber,
                command.PassengerCount,
                command.FlightStatus,
                DateTime.SpecifyKind(command.DepartureTime, DateTimeKind.Utc));
            flightRepository.Add(flight);
            await unitOfWork.SaveChangesAsync(token);
            await mediator.PublishAsync(
                new FlightDispatchedEvent(flight.AircraftId, flight.Id, flight.DepartureTime),
                token);

            return Result<Flight>.Success(flight);
        }, cancellationToken);
}
