using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Queries;
using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Transform;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Application;
using Cortex.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace AmericanAirlines.FleetManagement.u20221b756.Interfaces.Controllers;

/// <summary>Exposes the current aircraft collection through the versioned Fleet API.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
[ApiController]
[Route("api/v1/aircrafts")]
public sealed class AircraftsController(IMediator mediator, AircraftAssembler assembler) : ControllerBase
{
    /// <summary>Returns all stored aircraft and their calculated operational status.</summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>200 with the aircraft collection, excluding audit properties.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AircraftResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<AircraftResource>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await mediator.SendQueryAsync<GetAircraftsQuery, Result<IReadOnlyList<Aircraft>>>(
            new GetAircraftsQuery(),
            cancellationToken);
        if (!result.IsSuccess)
        {
            return Problem(statusCode: result.StatusCode, detail: result.Error);
        }

        return Ok(result.Value!.Select(assembler.ToResource).ToArray());
    }
}
