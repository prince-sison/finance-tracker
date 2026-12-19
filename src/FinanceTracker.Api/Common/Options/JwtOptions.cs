using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Api.Common.Options;

/// <summary>Settings for issuing and validating JWT bearer tokens (the "Jwt" configuration section).</summary>
public class JwtOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Jwt";

    /// <summary>The token issuer.</summary>
    [Required]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>The token audience.</summary>
    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>The symmetric signing key. Never commit it: use user-secrets or environment variables.</summary>
    [Required, MinLength(32)]
    public string Key { get; set; } = string.Empty;

    /// <summary>How long an issued token stays valid, in minutes.</summary>
    [Range(1, 1440)]
    public int ExpiryMinutes { get; set; } = 60;
}
