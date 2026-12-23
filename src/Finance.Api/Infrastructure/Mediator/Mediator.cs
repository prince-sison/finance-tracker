using System.Reflection;
using Finance.Api.Common.Results;

namespace Finance.Api.Infrastructure.Mediator;

public sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var method = typeof(Mediator)
            .GetMethod(nameof(SendCore), BindingFlags.NonPublic | BindingFlags.Instance)!
            .MakeGenericMethod(request.GetType(), typeof(TResponse));

        return (Task<TResponse>)method.Invoke(this, [request, cancellationToken])!;
    }

    private Task<TResponse> SendCore<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        var handler = _serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
        var behaviors = _serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>();

        Func<Task<TResponse>> next = () => handler.Handle(request, cancellationToken);

        // Reverse para ang unang naka-register ang unang tatakbo
        foreach (var behavior in behaviors.Reverse())
        {
            var inner = next;
            next = () => behavior.Handle(request, inner, cancellationToken);
        }

        return next();
    }
}