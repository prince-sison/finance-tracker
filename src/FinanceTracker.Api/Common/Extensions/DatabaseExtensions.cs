using FinanceTracker.Api.Common.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Common.Extensions;

/// <summary>Database registration and startup helpers.</summary>
public static class DatabaseExtensions
{
    /// <summary>Registers <see cref="ApplicationDbContext"/> using the SQLite "DefaultConnection" connection string.</summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));

        return services;
    }

    /// <summary>Applies pending EF Core migrations, then seeds sample data in development.</summary>
    public static async Task ApplyMigrationsAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        if (app.Environment.IsDevelopment())
        {
            await SeedData.InitializeAsync(scope.ServiceProvider);
        }
    }
}
