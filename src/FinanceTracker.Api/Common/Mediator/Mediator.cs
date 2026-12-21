using System.Reflection;
using System.Runtime.ExceptionServices;
using FinanceTracker.Api.Common.Results;

namespace FinanceTracker.Api.Common.Mediator;

/// <summary>Resolves the handler for a request from the DI container and invokes it.</summary>
public class Mediator(IServiceProvider serviceProvider) : IMediator
{
    /// <inheritdoc />
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        where TResponse : Result
    {
        ArgumentNullException.ThrowIfNull(request);

        // The handler is registered against the concrete request type, which is only known at runtime.
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        var handler = serviceProvider.GetService(handlerType)
            ?? throw new InvalidOperationException($"No handler is registered for request '{request.GetType().Name}'.");

        try
        {
            var handle = handlerType.GetMethod(nameof(IRequestHandler<,>.Handle))!;
            return await (Task<TResponse>)handle.Invoke(handler, [request, cancellationToken])!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            // Reflection wraps exceptions thrown by the handler; rethrow the original one.
            ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }
}
