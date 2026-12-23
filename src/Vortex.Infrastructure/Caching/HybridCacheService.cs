using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Vortex.Application.Common.Caching;
using Vortex.Application.Observability;

namespace Vortex.Infrastructure.Caching;

/// <summary>
/// Enterprise caching service backed by L1 (MemoryCache) + L2 (Distributed Valkey/Redis/PostgreSQL/Memory).
/// Distinguishes 0/false/null from cache miss via CacheEnvelope, enforces L2-only policies for
/// security-sensitive areas, and delegates tag/prefix versioning to ICacheTagVersionStore.
/// </summary>
public class HybridCacheService : ICacheService
{
    private const int MaxTrackedKeys = 10_000;
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(30);

    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<HybridCacheService> _logger;
    private readonly ICacheTagVersionStore _tagVersionStore;
    private readonly ConcurrentDictionary<string, byte> _trackedKeys = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentQueue<string> _trackedOrder = new();

    public HybridCacheService(
        IMemoryCache memoryCache,
        IDistributedCache distributedCache,
        ILogger<HybridCacheService> logger,
        IConnectionMultiplexer? multiplexer = null,
        ICacheTagVersionStore? tagVersionStore = null)
    {
        _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
        _distributedCache = distributedCache ?? throw new ArgumentNullException(nameof(distributedCache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _tagVersionStore = tagVersionStore ?? new CacheTagVersionStore(multiplexer, logger);
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        => GetAsync<T>(key, options: null, ct);

    public async Task<T?> GetAsync<T>(string key, CacheEntryOptions? options, CancellationToken ct = default)
    {
        var (found, value) = await TryGetInternalAsync<T>(key, options, ct);
        return found ? value : default;
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default)
        => SetAsync(key, value, new CacheEntryOptions(Ttl: ttl), ct);

    public async Task SetAsync<T>(string key, T value, CacheEntryOptions options, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return;

        TrackKey(key);
        var effectiveTtl = options.Ttl ?? DefaultTtl;
        if (effectiveTtl <= TimeSpan.Zero) effectiveTtl = DefaultTtl;

        bool bypassL1 = CacheEntryOptions.ShouldBypassL1(key, options);
        var tagVersions = await CaptureTagVersionsAsync(key, options.Tags, ct);
        var envelope = new CacheEnvelope<T>(value, tagVersions);

        try
        {
            if (bypassL1)
            {
                _memoryCache.Remove(key);
            }
            else
            {
                var l1Ttl = options.L1Ttl ?? effectiveTtl;
                if (l1Ttl > effectiveTtl) l1Ttl = effectiveTtl;
                _memoryCache.Set(key, envelope, l1Ttl);
            }

            var bytes = JsonSerializer.SerializeToUtf8Bytes(envelope);
            var distOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = effectiveTtl
            };
            await _distributedCache.SetAsync(key, bytes, distOptions, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to set cache key {CacheKey}. Operating in degraded mode.", key);
        }
    }

    public Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? ttl = null,
        CancellationToken ct = default)
        => GetOrCreateAsync(key, factory, new CacheEntryOptions(Ttl: ttl), ct);

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        CacheEntryOptions options,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return await factory(ct);
        }

        string area = CacheKeyBuilder.ExtractArea(key);
        try
        {
            var (found, existing) = await TryGetInternalAsync<T>(key, options, ct);
            if (found)
            {
                return existing!;
            }

            var created = await factory(ct);
            await SetAsync(key, created, options, ct);
            return created;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache error during GetOrCreate for {CacheKey}. Executing underlying factory directly.", key);
            VortexMetrics.RecordCacheMiss(area);
            return await factory(ct);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return;

        _trackedKeys.TryRemove(key, out _);
        try
        {
            _memoryCache.Remove(key);
            await _distributedCache.RemoveAsync(key, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to remove cache key {CacheKey}.", key);
        }
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(prefix)) return;

        string normalizedPrefix = prefix.Trim();
        try
        {
            await _tagVersionStore.IncrementVersionAsync(normalizedPrefix, ct);

            var matchingKeys = _trackedKeys.Keys
                .Where(k => k.StartsWith(normalizedPrefix, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var k in matchingKeys)
            {
                _trackedKeys.TryRemove(k, out _);
                _memoryCache.Remove(k);
                await _distributedCache.RemoveAsync(k, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to invalidate cache prefix {Prefix}.", normalizedPrefix);
        }
    }

    private async Task<(bool Found, T? Value)> TryGetInternalAsync<T>(string key, CacheEntryOptions? options, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(key)) return (false, default);

        string area = CacheKeyBuilder.ExtractArea(key);
        bool bypassL1 = CacheEntryOptions.ShouldBypassL1(key, options);

        try
        {
            if (!bypassL1 && _memoryCache.TryGetValue(key, out object? cachedObj) && cachedObj is CacheEnvelope<T> l1Envelope)
            {
                if (await IsEnvelopeValidAsync(key, l1Envelope, ct))
                {
                    VortexMetrics.RecordCacheHit(area);
                    return (true, l1Envelope.Value);
                }

                _memoryCache.Remove(key);
            }

            var distributedBytes = await _distributedCache.GetAsync(key, ct);
            if (distributedBytes != null && distributedBytes.Length > 0)
            {
                var l2Envelope = JsonSerializer.Deserialize<CacheEnvelope<T>>(distributedBytes);
                if (l2Envelope != null)
                {
                    if (!await IsEnvelopeValidAsync(key, l2Envelope, ct))
                    {
                        await _distributedCache.RemoveAsync(key, ct);
                        VortexMetrics.RecordCacheMiss(area);
                        return (false, default);
                    }

                    if (!bypassL1)
                    {
                        var l1Ttl = options?.L1Ttl ?? TimeSpan.FromMinutes(5);
                        if (options?.Ttl is TimeSpan ttl && ttl > TimeSpan.Zero && l1Ttl > ttl)
                        {
                            l1Ttl = ttl;
                        }
                        _memoryCache.Set(key, l2Envelope, l1Ttl);
                    }

                    TrackKey(key);
                    VortexMetrics.RecordCacheHit(area);
                    return (true, l2Envelope.Value);
                }
            }

            VortexMetrics.RecordCacheMiss(area);
            return (false, default);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to read cache key {CacheKey}. Falling back to miss.", key);
            VortexMetrics.RecordCacheMiss(area);
            return (false, default);
        }
    }

    private async Task<Dictionary<string, long>?> CaptureTagVersionsAsync(
        string key,
        IReadOnlyCollection<string>? explicitTags,
        CancellationToken ct)
    {
        var tags = CollectVersionTags(key, explicitTags);
        if (tags.Count == 0)
        {
            return null;
        }

        return await _tagVersionStore.GetVersionsAsync(tags, ct);
    }

    private async Task<bool> IsEnvelopeValidAsync<T>(string key, CacheEnvelope<T> envelope, CancellationToken ct)
    {
        var tagsToCheck = new HashSet<string>(CollectVersionTags(key, null), StringComparer.OrdinalIgnoreCase);
        if (envelope.TagVersions != null)
        {
            foreach (var tag in envelope.TagVersions.Keys)
            {
                tagsToCheck.Add(tag);
            }
        }

        if (tagsToCheck.Count == 0)
        {
            return true;
        }

        var tagList = tagsToCheck.ToList();
        var currentVersions = await _tagVersionStore.GetVersionsAsync(tagList, ct);

        foreach (var tag in tagList)
        {
            long currentVersion = currentVersions.TryGetValue(tag, out var curVer) ? curVer : 0;
            long recordedVersion = envelope.TagVersions != null && envelope.TagVersions.TryGetValue(tag, out var storedVer)
                ? storedVer
                : 0;

            if (currentVersion > recordedVersion)
            {
                return false;
            }
        }

        return true;
    }

    private static List<string> CollectVersionTags(string key, IReadOnlyCollection<string>? explicitTags)
    {
        var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var parts = key.Split(':');
        if (parts.Length >= 5 && string.Equals(parts[0], "vtx", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add($"{parts[0]}:{parts[1]}:{parts[2]}:");
            tags.Add($"{parts[0]}:{parts[1]}:{parts[2]}:{parts[3]}:");
        }

        if (explicitTags != null)
        {
            foreach (var tag in explicitTags)
            {
                if (!string.IsNullOrWhiteSpace(tag))
                {
                    tags.Add(tag.Trim());
                }
            }
        }

        return tags.ToList();
    }

    private void TrackKey(string key)
    {
        if (!_trackedKeys.TryAdd(key, 0)) return;

        _trackedOrder.Enqueue(key);
        while (_trackedKeys.Count > MaxTrackedKeys && _trackedOrder.TryDequeue(out var oldest))
        {
            _trackedKeys.TryRemove(oldest, out _);
        }
    }

    internal sealed record CacheEnvelope<T>(T Value, Dictionary<string, long>? TagVersions = null);
}
