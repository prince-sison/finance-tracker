using Finance.Api.Common.Errors;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.Update;

public sealed class UpdateTransactionEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/transactions/{id:guid}", Handle)
            .WithName("UpdateTransaction")
            .WithTags("Transactions")
            .Produces<TransactionDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> Handle(Guid id, UpdateTransactionDto request, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateTransactionCommand(id, request), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Error.ToProblem();
    }
}