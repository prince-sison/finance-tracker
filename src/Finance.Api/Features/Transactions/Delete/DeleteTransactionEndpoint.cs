using Finance.Api.Common.Errors;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.Delete;

public sealed class DeleteTransactionEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/transactions/{id:guid}", Handle)
            .WithName("DeleteTransaction")
            .WithTags("Transactions")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> Handle(Guid id, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteTransactionCommand(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.NoContent()
            : result.Error.ToProblem();
    }
}