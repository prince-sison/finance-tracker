using Finance.Api.Common.Errors;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Budgets.Create;

public sealed class CreateBudgetEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/budgets", Handle)
            .WithName("CreateBudget")
            .WithTags("Budgets")
            .Produces<Guid>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> Handle(CreateBudgetDto dto, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateBudgetCommand(dto), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Created($"/api/budgets/{result.Value}", result.Value)
            : result.Error.ToProblem();
    }
}