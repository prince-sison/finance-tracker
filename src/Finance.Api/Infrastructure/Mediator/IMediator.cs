using Finance.Api.Common.Results;

namespace Finance.Api.Infrastructure.Mediator;

public interface IMediator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}