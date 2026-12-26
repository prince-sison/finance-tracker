using Finance.Api.Common.Errors;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.GetById;

public sealed class GetTransactionByIdEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/transactions/{id:guid}", Handle)
            .WithName("GetTransactionById")
            .WithTags("Transactions")
            .Produces<TransactionDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> Handle(Guid id, IMediator mediator, CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new GetTransactionByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Error.ToProblem();
    }
}