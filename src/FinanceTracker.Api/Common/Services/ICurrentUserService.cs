namespace FinanceTracker.Api.Common.Services;

/// <summary>Gives handlers the id of the authenticated user, so every query can be filtered by owner.</summary>
public interface ICurrentUserService
{
    /// <summary>
    /// The authenticated user's id (the <c>ApplicationUser.Id</c>).
    /// Throws if there is no authenticated user, which means an endpoint is missing <c>RequireAuthorization()</c>.
    /// </summary>
    string UserId { get; }
}
