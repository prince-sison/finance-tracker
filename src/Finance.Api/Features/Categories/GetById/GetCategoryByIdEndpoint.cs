using Finance.Api.Common.Errors;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Categories.GetById;

public sealed class GetCategoryByIdEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/categories/{id:guid}", Handle)
            .WithName("GetCategoryById")
            .WithTags("Categories")
            .Produces<CategoryDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> Handle(Guid id, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCategoryByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : result.Error.ToProblem();
    }
}