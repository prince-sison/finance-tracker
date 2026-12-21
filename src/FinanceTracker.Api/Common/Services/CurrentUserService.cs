using System.Security.Claims;

namespace FinanceTracker.Api.Common.Services;

/// <summary>Reads the current user's id from the claims of the current HTTP request.</summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    /// <inheritdoc />
    public string UserId
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;

            // The JWT handler keeps the raw "sub" claim; Identity-issued principals use NameIdentifier.
            return user?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user?.FindFirstValue("sub")
                ?? throw new InvalidOperationException("There is no authenticated user for the current request.");
        }
    }
}
