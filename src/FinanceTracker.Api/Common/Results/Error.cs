namespace FinanceTracker.Api.Common.Results;

/// <summary>Describes why an operation failed.</summary>
/// <param name="Type">The category of the failure, used to pick the HTTP status code.</param>
/// <param name="Code">A short, stable identifier such as "Account.NotFound".</param>
/// <param name="Message">A human-readable explanation that is safe to show to the user.</param>
public sealed record Error(ErrorType Type, string Code, string Message)
{
    /// <summary>The error of a successful result.</summary>
    public static readonly Error None = new(ErrorType.None, string.Empty, string.Empty);

    /// <summary>Creates a validation error (HTTP 400).</summary>
    public static Error Validation(string code, string message) => new(ErrorType.Validation, code, message);

    /// <summary>Creates a not-found error (HTTP 404).</summary>
    public static Error NotFound(string code, string message) => new(ErrorType.NotFound, code, message);

    /// <summary>Creates a conflict error (HTTP 409).</summary>
    public static Error Conflict(string code, string message) => new(ErrorType.Conflict, code, message);
}
