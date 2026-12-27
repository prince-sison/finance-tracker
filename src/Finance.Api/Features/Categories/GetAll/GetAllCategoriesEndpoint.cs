using Finance.Api.Common.Errors;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Features.Transactions.Enums;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Categories.GetAll;

public sealed class GetAllCategoriesEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/categories", Handle)
            .WithName("GetAllCategories")
            .WithTags("Categories")
            .ProducesProblem(StatusCodes.Status404NotFound)
            .Produces<IEnumerable<CategoryDto>>();
    }

    private static async Task<IResult> Handle(TransactionType? type, bool? includeInactive, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllCategoriesQuery(type, includeInactive ?? false), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Error.ToProblem();
    }
}