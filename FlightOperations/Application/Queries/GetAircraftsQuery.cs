using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Application;
using Cortex.Mediator.Queries;

namespace AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Application.Queries;

/// <summary>Query requesting the current aircraft collection.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record GetAircraftsQuery : IQuery<Result<IReadOnlyList<Aircraft>>>;
