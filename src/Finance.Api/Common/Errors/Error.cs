namespace Finance.Api.Common.Errors;

public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Unknown = 5
}

public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);
    public static readonly Error NullValue = new("Error.NullValue", "Null value was provided", ErrorType.Failure);

    // Helper Methods for a clean creation of errors
    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
    public static Error Unauthorized(string code, string message) => new(code, message, ErrorType.Unauthorized);
    public static Error Unknown(string code, string message) => new(code, message, ErrorType.Unknown);

    public IDictionary<string, string[]>? Details { get; init; }
    public static Error Validation(IDictionary<string, string[]> details) => new("Validation.Failed", "One or more validation errors occurred", ErrorType.Validation) { Details = details };
}