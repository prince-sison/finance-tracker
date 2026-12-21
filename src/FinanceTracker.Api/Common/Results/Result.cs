namespace FinanceTracker.Api.Common.Results;

/// <summary>
/// The outcome of an operation that returns no value. Handlers return a result instead of throwing
/// for expected failures (not found, conflict, validation).
/// Also the home of the factory methods for <see cref="Result{T}"/>.
/// </summary>
public class Result
{
    /// <summary>Creates a result. Use the static factory methods instead.</summary>
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException("A successful result cannot have an error.");
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException("A failed result must have an error.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>True if the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>True if the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>The reason for the failure, or <see cref="Error.None"/> on success.</summary>
    public Error Error { get; }

    /// <summary>Creates a successful result with no value.</summary>
    public static Result Success() => new(true, Error.None);

    /// <summary>Creates a failed result.</summary>
    public static Result Failure(Error error) => new(false, error);

    /// <summary>Creates a successful result carrying <paramref name="value"/>.</summary>
    public static Result<T> Success<T>(T value) => new(value, true, Error.None);

    /// <summary>Creates a failed result of type <typeparamref name="T"/>.</summary>
    public static Result<T> Failure<T>(Error error) => new(default, false, error);
}
