using Microsoft.AspNetCore.Identity;

namespace FinanceTracker.Api.Features.Auth.Entity;

/// <summary>
/// The application's user. Extends the ASP.NET Core Identity user so that
/// finance data (accounts, categories, transactions, budgets) can be owned by a user.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>The user's display name.</summary>
    public string? DisplayName { get; set; }

    /// <summary>When the user registered, in UTC.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
