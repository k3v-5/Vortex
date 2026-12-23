using System;

namespace Vortex.Application.Common.Caching;

/// <summary>
/// Canonical key builder enforcing strict tenant isolation and structured naming:
/// Pattern: vtx:{env}:{companyId|global}:{area}:{id}
/// </summary>
public static class CacheKeyBuilder
{
    public const string DefaultEnvironment = "prod";

    public static string BuildTenantKey(int companyId, string area, string id, string env = DefaultEnvironment) =>
        $"vtx:{Sanitize(env)}:{companyId}:{Sanitize(area)}:{Sanitize(id)}";

    public static string BuildGlobalKey(string area, string id, string env = DefaultEnvironment) =>
        $"vtx:{Sanitize(env)}:global:{Sanitize(area)}:{Sanitize(id)}";

    public static string BuildTenantPrefix(int companyId, string area, string env = DefaultEnvironment) =>
        $"vtx:{Sanitize(env)}:{companyId}:{Sanitize(area)}:";

    public static string BuildTenantAllPrefix(int companyId, string env = DefaultEnvironment) =>
        $"vtx:{Sanitize(env)}:{companyId}:";

    public static string BuildGlobalPrefix(string area, string env = DefaultEnvironment) =>
        $"vtx:{Sanitize(env)}:global:{Sanitize(area)}:";

    public static string ExtractArea(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return "general";
        var parts = key.Split(':');
        // Pattern: vtx:{env}:{companyId|global}:{area}:{id}
        if (parts.Length >= 4 && parts[0] == "vtx")
        {
            return parts[3];
        }
        return "general";
    }

    private static string Sanitize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "default";
        return value.Trim().Replace(' ', '_').Replace(':', '_').ToLowerInvariant();
    }
}
