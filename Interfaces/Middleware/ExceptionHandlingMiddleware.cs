using System.Text.Json;
using AmericanAirlines.FleetManagement.u20221b756.Interfaces.Localization;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AmericanAirlines.FleetManagement.u20221b756.Interfaces.Middleware;

/// <summary>Converts unhandled application exceptions into localized ProblemDetails responses.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    /// <summary>Runs the downstream HTTP pipeline and maps unexpected failures to a safe response.</summary>
    /// <param name="context">The active HTTP request context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            return;
        }
        catch (Exception exception)
        {
            if (context.RequestAborted.IsCancellationRequested)
            {
                return;
            }

            var localizer = context.RequestServices.GetRequiredService<IStringLocalizer<ApiMessages>>();
            var (statusCode, detail) = exception is DomainRuleException domainException
                ? (domainException.StatusCode, localizer[domainException.ResourceKey].Value)
                : (StatusCodes.Status500InternalServerError, localizer["InternalServerError"].Value);

            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Unhandled error while processing {RequestPath}", context.Request.Path);
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = statusCode,
                Title = localizer["ErrorTitle"],
                Detail = detail,
                Instance = context.Request.Path
            }, new JsonSerializerOptions(JsonSerializerDefaults.Web), context.RequestAborted);
        }
    }
}
