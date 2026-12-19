using FinanceTracker.Api.Features.Auth.Entity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Common.Data;

/// <summary>
/// The EF Core database context. Extends the Identity context and is used directly by handlers
/// (there is no repository layer).
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    /// <inheritdoc />
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Every decimal property (money) is stored as integer minor units.
        configurationBuilder.Properties<decimal>().HaveConversion<DecimalToMinorUnitsConverter>();
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
