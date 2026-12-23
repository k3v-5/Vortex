using System;
using System.Threading;
using System.Threading.Tasks;

namespace Vortex.Application.Common.Caching;

/// <summary>
/// Enterprise caching abstraction supporting multi-tenant isolation,
/// hybrid L1 (in-memory) + L2 (distributed Valkey/Redis) caching,
/// L2-only security policies, distributed tag invalidation, and low-cardinality observability metrics.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Gets a cached item by key without invoking a factory or throwing on miss.
    /// </summary>
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);

    /// <summary>
    /// Gets a cached item by key using explicit L1/L2 policy options.
    /// </summary>
    Task<T?> GetAsync<T>(string key, CacheEntryOptions? options, CancellationToken ct = default)
        => GetAsync<T>(key, ct);

    /// <summary>
    /// Sets a value in the cache with an optional time-to-live.
    /// </summary>
    Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default);

    /// <summary>
    /// Sets a value in the cache with explicit L1/L2 policy and tag invalidation options.
    /// </summary>
    Task SetAsync<T>(string key, T value, CacheEntryOptions options, CancellationToken ct = default)
        => SetAsync(key, value, options.Ttl, ct);

    /// <summary>
    /// Retrieves a value or executes the factory on cache miss.
    /// </summary>
    Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? ttl = null, CancellationToken ct = default);

    /// <summary>
    /// Retrieves a value or executes the factory on cache miss using explicit policy options.
    /// </summary>
    Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CacheEntryOptions options, CancellationToken ct = default)
        => GetOrCreateAsync(key, factory, options.Ttl, ct);

    /// <summary>
    /// Removes a specific cached entry.
    /// </summary>
    Task RemoveAsync(string key, CancellationToken ct = default);

    /// <summary>
    /// Invalidates all cache entries matching a prefix or tag across L1 and L2.
    /// </summary>
    Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default);
}
