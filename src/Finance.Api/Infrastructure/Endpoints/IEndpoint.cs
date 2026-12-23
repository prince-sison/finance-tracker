namespace Finance.Api.Infrastructure.Endpoints;

public interface IEndpoint
{
    void MapEndpoints(IEndpointRouteBuilder app);
}