using System.Text.Json;
using System.Text.Json.Serialization;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;

namespace AmericanAirlines.FleetManagement.u20221b756.Interfaces.Serialization;

/// <summary>Serializes flight statuses as the required uppercase API strings.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class FlightStatusJsonConverter : JsonConverter<EFlightStatus>
{
    /// <summary>Reads one supported string representation of a flight status.</summary>
    /// <param name="reader">The JSON reader positioned at the status token.</param>
    /// <param name="typeToConvert">The target enum type.</param>
    /// <param name="options">The active JSON serializer options.</param>
    /// <returns>The matching flight status.</returns>
    /// <exception cref="JsonException">Thrown for non-string or unknown status values.</exception>
    public override EFlightStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("FlightStatus must be a string.");
        }

        return reader.GetString()?.ToUpperInvariant() switch
        {
            "SCHEDULED" => EFlightStatus.Scheduled,
            "IN_FLIGHT" => EFlightStatus.InFlight,
            "COMPLETED" => EFlightStatus.Completed,
            "CANCELLED" => EFlightStatus.Cancelled,
            _ => throw new JsonException("FlightStatus is not a supported value.")
        };
    }

    /// <summary>Writes a flight status using the API's uppercase snake_case values.</summary>
    /// <param name="writer">The JSON writer.</param>
    /// <param name="value">The flight status to serialize.</param>
    /// <param name="options">The active JSON serializer options.</param>
    public override void Write(
        Utf8JsonWriter writer,
        EFlightStatus value,
        JsonSerializerOptions options) =>
        writer.WriteStringValue(value switch
        {
            EFlightStatus.Scheduled => "SCHEDULED",
            EFlightStatus.InFlight => "IN_FLIGHT",
            EFlightStatus.Completed => "COMPLETED",
            EFlightStatus.Cancelled => "CANCELLED",
            _ => throw new JsonException("FlightStatus is not a supported value.")
        });
}
