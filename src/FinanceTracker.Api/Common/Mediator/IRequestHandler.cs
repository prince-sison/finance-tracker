using FinanceTracker.Api.Common.Results;

namespace FinanceTracker.Api.Common.Mediator;

/// <summary>
/// Handles one type of request. Handlers are registered automatically by <c>AddMediator</c>
/// and can take dependencies (e.g. the database context) through their constructor.
/// </summary>
/// <typeparam name="TRequest">The command or query this handler handles.</typeparam>
/// <typeparam name="TResponse">The result type the handler returns.</typeparam>
public interface IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    /// <summary>Handles the request and returns its result.</summary>
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
