namespace AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Model;

/// <summary>Represents a business-rule failure that should be returned to an API client.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class DomainRuleException(string resourceKey, int statusCode) : Exception(resourceKey)
{
    /// <summary>Gets the localized message resource key.</summary>
    public string ResourceKey { get; } = resourceKey;

    /// <summary>Gets the HTTP status code associated with the rule violation.</summary>
    public int StatusCode { get; } = statusCode;
}
