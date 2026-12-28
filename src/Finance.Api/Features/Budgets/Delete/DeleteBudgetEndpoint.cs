using Finance.Api.Common.Errors;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Budgets.Delete;

public sealed class DeleteBudgetEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/budgets/{id:guid}", Handle)
            .WithName("DeleteBudget")
            .WithTags("Budgets")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> Handle(Guid id, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteBudgetCommand(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.NoContent()
            : result.Error.ToProblem();
    }
}