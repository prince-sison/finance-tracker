using Finance.Api.Common.Errors;
using Finance.Api.Features.Transactions.DTOs;
using Finance.Api.Infrastructure.Endpoints;
using Finance.Api.Infrastructure.Mediator;

namespace Finance.Api.Features.Transactions.Create;

public sealed class CreateTransactionEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/transactions", Handle)
            .WithName("CreateTransaction")
            .WithTags("Transactions")
            .Produces<Guid>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> Handle(CreateTransactionDto dto, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateTransactionCommand(dto), cancellationToken);

        return result.IsSuccess
            ? TypedResults.Created($"/api/transactions/{result.Value}", result.Value)
            : result.Error.ToProblem();
    }
}