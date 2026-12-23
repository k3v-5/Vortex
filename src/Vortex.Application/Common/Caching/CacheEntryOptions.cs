using System;
using System.Collections.Generic;

namespace Vortex.Application.Common.Caching;

/// <summary>
/// Caching policy options controlling L1/L2 tier placement, expiration, and distributed tag invalidation.
/// </summary>
public sealed record CacheEntryOptions(
    TimeSpan? Ttl = null,
    bool? BypassL1 = null,
    TimeSpan? L1Ttl = null,
    IReadOnlyCollection<string>? Tags = null)
{
    private static readonly HashSet<string> DefaultL2OnlyAreas = new(StringComparer.OrdinalIgnoreCase)
    {
        "permissions",
        "route_maps",
        "sessions",
        "idempotency"
    };

    public static CacheEntryOptions Default { get; } = new();

    public static CacheEntryOptions L2Only(TimeSpan? ttl = null, IReadOnlyCollection<string>? tags = null)
        => new(ttl, BypassL1: true, Tags: tags);

    public static CacheEntryOptions WithTags(TimeSpan? ttl, params string[] tags)
        => new(ttl, Tags: tags);

    public static bool ShouldBypassL1(string key, CacheEntryOptions? options)
    {
        if (options?.BypassL1 is bool explicitPolicy)
        {
            return explicitPolicy;
        }

        string area = CacheKeyBuilder.ExtractArea(key);
        return DefaultL2OnlyAreas.Contains(area);
    }
}
