using Finance.Api.Common.Errors;
using Finance.Api.Features.Categories.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Categories.Create;

public sealed class CreateCategoryEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/categories", Handle)
            .WithName("CreateCategory")
            .WithTags("Categories")
            .Produces<CategoryDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesValidationProblem();
    }

    private static async Task<IResult> Handle(CreateCategoryDto dto, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateCategoryCommand(dto), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Created($"/api/categories/{result.Value.Id}", result.Value)
            : result.Error.ToProblem();
    }
}