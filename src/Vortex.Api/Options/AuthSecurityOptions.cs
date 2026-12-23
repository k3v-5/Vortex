using System;
using Microsoft.AspNetCore.Http;

namespace Vortex.Api.Options;

public sealed class JwtValidationOptions
{
    public const string SectionName = "Jwt";

    public string SigningKey { get; set; } = string.Empty;
    public bool RequireHttpsMetadata { get; set; } = false;
    public bool ValidateIssuer { get; set; } = false;
    public string? ValidIssuer { get; set; }
    public bool ValidateAudience { get; set; } = false;
    public string? ValidAudience { get; set; }
}

public sealed class AuthCookieOptions
{
    public const string SectionName = "Auth";

    public string RefreshTokenStrategy { get; set; } = "Body";
    public string RefreshCookieName { get; set; } = "vtx_refresh_token";
    public string CookieSameSite { get; set; } = "Lax";
    public string CookieSecure { get; set; } = "Auto";
    public string CookiePath { get; set; } = "/api/v1/auth";
    public int RefreshTokenLifetimeDays { get; set; } = 7;

    public string GetEffectiveCookieName()
        => string.IsNullOrWhiteSpace(RefreshCookieName) ? "vtx_refresh_token" : RefreshCookieName.Trim();

    public string GetEffectiveCookiePath()
        => string.IsNullOrWhiteSpace(CookiePath) ? "/api/v1/auth" : CookiePath.Trim();

    public string GetNormalizedStrategy()
    {
        if (string.Equals(RefreshTokenStrategy, "HttpOnlyCookie", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(RefreshTokenStrategy, "Cookie", StringComparison.OrdinalIgnoreCase))
        {
            return "cookie";
        }

        if (string.Equals(RefreshTokenStrategy, "Dual", StringComparison.OrdinalIgnoreCase))
        {
            return "dual";
        }

        return "body";
    }

    public bool UsesCookie() => GetNormalizedStrategy() is "cookie" or "dual";

    public bool UsesBody() => GetNormalizedStrategy() is "body" or "dual";

    public SameSiteMode ResolveSameSite()
    {
        if (string.Equals(CookieSameSite, "Strict", StringComparison.OrdinalIgnoreCase))
        {
            return SameSiteMode.Strict;
        }

        if (string.Equals(CookieSameSite, "None", StringComparison.OrdinalIgnoreCase))
        {
            return SameSiteMode.None;
        }

        return SameSiteMode.Lax;
    }

    public bool ResolveSecure(HttpContext httpContext)
    {
        if (string.Equals(CookieSecure, "Always", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.Equals(CookieSecure, "Never", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return httpContext.Request.IsHttps;
    }

    public CookieOptions BuildRefreshCookieOptions(HttpContext httpContext, DateTimeOffset? expires = null)
    {
        int days = RefreshTokenLifetimeDays > 0 ? RefreshTokenLifetimeDays : 7;
        return new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Path = GetEffectiveCookiePath(),
            SameSite = ResolveSameSite(),
            Secure = ResolveSecure(httpContext),
            Expires = expires ?? DateTimeOffset.UtcNow.AddDays(days)
        };
    }

    public CookieOptions BuildDeleteCookieOptions(HttpContext httpContext)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Path = GetEffectiveCookiePath(),
            SameSite = ResolveSameSite(),
            Secure = ResolveSecure(httpContext)
        };
    }
}
