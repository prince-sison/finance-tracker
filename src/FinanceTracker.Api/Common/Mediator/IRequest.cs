using FinanceTracker.Api.Common.Results;

namespace FinanceTracker.Api.Common.Mediator;

/// <summary>
/// Marks a command (write) or query (read) that is dispatched through <see cref="IMediator"/>.
/// The response must be a <see cref="Result"/> or <see cref="Result{T}"/>, so every handler follows the Result pattern.
/// </summary>
/// <typeparam name="TResponse">The result type the handler returns.</typeparam>
public interface IRequest<TResponse>
    where TResponse : Result;
