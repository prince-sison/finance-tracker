namespace FinanceTracker.Api.Common.Results;

/// <summary>The category of a failure. Endpoints translate it to an HTTP status code.</summary>
public enum ErrorType
{
    /// <summary>No error. Only used by <see cref="Error.None"/>.</summary>
    None,

    /// <summary>The request is invalid (HTTP 400).</summary>
    Validation,

    /// <summary>The requested resource does not exist, or belongs to another user (HTTP 404).</summary>
    NotFound,

    /// <summary>The request conflicts with the current state, e.g. deleting an account that still has transactions (HTTP 409).</summary>
    Conflict
}
