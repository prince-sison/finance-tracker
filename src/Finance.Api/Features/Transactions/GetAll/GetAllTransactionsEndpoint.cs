using Finance.Api.Common.Errors;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.GetAll;

public sealed class GetAllTransactionsEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/transactions", Handle)
            .WithName("GetAllTransactions")
            .WithTags("Transactions")
            .Produces<List<TransactionDto>>();
    }

    private static async Task<IResult> Handle(IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllTransactionsQuery(), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Error.ToProblem();
    }
}