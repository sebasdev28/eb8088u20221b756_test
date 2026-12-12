using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Commands;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Localization;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Transform;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Application;
using Cortex.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AmericanAirlines.FleetManagement.u20221b756.Interfaces.Controllers;

/// <summary>Exposes flight registration through the versioned Flight Operations API.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
[ApiController]
[Route("api/v1/flights")]
public sealed class FlightsController(
    IMediator mediator,
    FlightAssembler assembler,
    IStringLocalizer<ApiMessages> messages) : ControllerBase
{
    /// <summary>Registers a flight and returns its generated identifier and public attributes.</summary>
    /// <param name="request">The client-supplied flight details.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>201 with the flight resource, or a localized problem response.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(FlightResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register(
        [FromBody] FlightRegistrationRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RegisterFlightCommand(
            request.AircraftId,
            request.FlightNumber,
            request.PassengerCount,
            request.FlightStatus!.Value,
            request.DepartureTime!.Value);
        var result = await mediator.SendCommandAsync<RegisterFlightCommand, Result<Flight>>(
            command,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return Problem(
                statusCode: result.StatusCode,
                title: messages["ErrorTitle"],
                detail: result.Error);
        }

        return StatusCode(StatusCodes.Status201Created, assembler.ToResource(result.Value!));
    }
}
