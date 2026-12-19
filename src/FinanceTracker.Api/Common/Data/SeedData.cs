namespace FinanceTracker.Api.Common.Data;

/// <summary>
/// Populates the database with sample data in development.
/// Currently empty: seeding is added once the entities exist.
/// </summary>
public static class SeedData
{
    /// <summary>Seeds sample data. Call after migrations have been applied.</summary>
    public static Task InitializeAsync(IServiceProvider services)
    {
        return Task.CompletedTask;
    }
}
