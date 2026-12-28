using Finance.Api.Common.Errors;
using Finance.Api.Features.Budgets.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Budgets.GetByMonth;

public sealed class GetBudgetsByMonthEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/budgets", Handle)
            .WithName("GetBudgetsByMonth")
            .WithTags("Budgets")
            .Produces<IList<BudgetDto>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem();
    }

    private static async Task<IResult> Handle(DateOnly month, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBudgetsByMonthQuery(month), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Error.ToProblem();
    }
}