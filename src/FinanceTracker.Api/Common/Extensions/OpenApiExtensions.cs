using FinanceTracker.Api.Common.OpenApi;

namespace FinanceTracker.Api.Common.Extensions;

/// <summary>OpenAPI document generation and Swagger UI registration.</summary>
public static class OpenApiExtensions
{
    /// <summary>Registers the OpenAPI document with JWT bearer support.</summary>
    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

        return services;
    }

    /// <summary>Serves the OpenAPI document and Swagger UI (call in development only).</summary>
    public static WebApplication UseApiDocumentation(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Finance Tracker API v1"));

        return app;
    }
}
