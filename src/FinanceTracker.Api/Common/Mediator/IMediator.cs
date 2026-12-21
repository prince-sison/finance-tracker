using FinanceTracker.Api.Common.Results;

namespace FinanceTracker.Api.Common.Mediator;

/// <summary>Dispatches commands and queries to their handlers. Endpoints use this instead of calling handlers directly.</summary>
public interface IMediator
{
    /// <summary>Sends the request to its handler and returns the handler's result.</summary>
    /// <exception cref="InvalidOperationException">No handler is registered for the request type.</exception>
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        where TResponse : Result;
}
