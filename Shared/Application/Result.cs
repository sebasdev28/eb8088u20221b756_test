namespace AmericanAirlines.FleetManagement.u20221b756.Shared.Application;

/// <summary>Represents either a successful application result or a localized client-facing error.</summary>
/// <typeparam name="T">The successful result value type.</typeparam>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed record Result<T>
{
    private Result(bool isSuccess, T? value, string? error, int statusCode)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        StatusCode = statusCode;
    }

    /// <summary>Gets whether the application operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets the successful operation value.</summary>
    public T? Value { get; }

    /// <summary>Gets the localized error detail when the operation failed.</summary>
    public string? Error { get; }

    /// <summary>Gets the HTTP status code associated with a failed operation.</summary>
    public int StatusCode { get; }

    /// <summary>Creates a successful result.</summary>
    /// <param name="value">The successful value.</param>
    /// <returns>A successful result instance.</returns>
    public static Result<T> Success(T value) => new(true, value, null, 200);

    /// <summary>Creates a failed result.</summary>
    /// <param name="error">The localized error detail.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <returns>A failed result instance.</returns>
    public static Result<T> Failure(string error, int statusCode) => new(false, default, error, statusCode);
}
