namespace FinanceTracker.Api.Common.Extensions;

/// <summary>CORS registration for the Vite frontend.</summary>
public static class CorsExtensions
{
    /// <summary>The name of the CORS policy for the frontend.</summary>
    public const string FrontendPolicy = "Frontend";

    /// <summary>Allows only the origins listed in "Cors:AllowedOrigins" (the Vite dev server).</summary>
    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? throw new InvalidOperationException("'Cors:AllowedOrigins' is not configured.");

        services.AddCors(options => options.AddPolicy(FrontendPolicy, policy => policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()));

        return services;
    }
}
