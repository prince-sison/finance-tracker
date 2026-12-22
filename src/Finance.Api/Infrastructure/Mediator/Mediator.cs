using Finance.Api.Common.Results;

namespace Finance.Api.Infrastructure.Mediator;

public sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        var handler = _serviceProvider.GetRequiredService(handlerType);

        var method = handlerType.GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.Handle))
            ?? throw new InvalidOperationException($"Handler method not found for {request.GetType().Name}");

        var result = method.Invoke(handler, [request, cancellationToken])
            ?? throw new InvalidOperationException($"Handler returned null for {request.GetType().Name}");

        return (Task<TResponse>)result;
    }
}