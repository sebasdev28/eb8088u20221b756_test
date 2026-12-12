using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AmericanAirlines.FleetManagement.u20221b756.Interfaces.Serialization;

/// <summary>Enforces and emits UTC timestamps in the exam's exact JSON date-time format.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class UtcDateTimeJsonConverter : JsonConverter<DateTime>
{
    private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>Reads a UTC date-time string using the required exact format.</summary>
    /// <param name="reader">The JSON reader positioned at the date-time token.</param>
    /// <param name="typeToConvert">The target type.</param>
    /// <param name="options">The active JSON serializer options.</param>
    /// <returns>The parsed UTC timestamp.</returns>
    /// <exception cref="JsonException">Thrown when the value is not in the required format.</exception>
    public override DateTime Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Date-time values must use the format {DateTimeFormat}.");
        }

        var value = reader.GetString();
        if (value is null || !DateTime.TryParseExact(
                value,
                DateTimeFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var result))
        {
            throw new JsonException($"Date-time values must use the format {DateTimeFormat}.");
        }

        return DateTime.SpecifyKind(result, DateTimeKind.Utc);
    }

    /// <summary>Writes the timestamp as UTC using the required exact format.</summary>
    /// <param name="writer">The JSON writer.</param>
    /// <param name="value">The timestamp to serialize.</param>
    /// <param name="options">The active JSON serializer options.</param>
    public override void Write(
        Utf8JsonWriter writer,
        DateTime value,
        JsonSerializerOptions options)
    {
        var utcValue = value.Kind == DateTimeKind.Utc
            ? value
            : value.Kind == DateTimeKind.Local
                ? value.ToUniversalTime()
                : DateTime.SpecifyKind(value, DateTimeKind.Utc);
        writer.WriteStringValue(utcValue.ToString(DateTimeFormat, CultureInfo.InvariantCulture));
    }
}
