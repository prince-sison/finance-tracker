using Finance.Api.Common.Errors;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Budgets.Update;

public sealed class UpdateBudgetEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/budgets/{id:guid}", Handle)
            .WithName("UpdateBudget")
            .WithTags("Budgets")
            .Produces<Guid>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> Handle(Guid id, UpdateBudgetDto request, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateBudgetCommand(id, request), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Error.ToProblem();
    }
}