using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Vortex.Application.Common.Caching;

namespace Vortex.Infrastructure.Caching;

/// <summary>
/// Compatibility adapter exposing an existing IMemoryCache as ICacheService without a hidden
/// secondary L2 store, so direct IMemoryCache.Remove calls remain immediately visible.
/// </summary>
internal sealed class MemoryCacheAdapter : ICacheService
{
    private const int MaxTrackedKeys = 10_000;
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(30);

    private readonly IMemoryCache _memoryCache;
    private readonly ConcurrentDictionary<string, byte> _trackedKeys = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _tagKeys = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, HashSet<string>> _keyTags = new(StringComparer.OrdinalIgnoreCase);
    private readonly LinkedList<string> _trackedOrder = new();
    private readonly Dictionary<string, LinkedListNode<string>> _trackedNodes = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _trackingLock = new();

    public MemoryCacheAdapter(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return Task.FromResult<T?>(default);
        }

        if (_memoryCache.TryGetValue(key, out object? raw))
        {
            if (raw is HybridCacheService.CacheEnvelope<T> env)
                return Task.FromResult<T?>(env.Value);
            if (raw is T typed)
                return Task.FromResult<T?>(typed);
        }

        return Task.FromResult<T?>(default);
    }

    public Task<T?> GetAsync<T>(string key, CacheEntryOptions? options, CancellationToken ct = default)
        => GetAsync<T>(key, ct);

    public Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default)
        => SetAsync(key, value, new CacheEntryOptions(Ttl: ttl), ct);

    public Task SetAsync<T>(string key, T value, CacheEntryOptions options, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return Task.CompletedTask;
        }

        var effectiveTtl = options?.Ttl is { } ttl && ttl > TimeSpan.Zero
            ? ttl
            : DefaultTtl;

        var opts = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = effectiveTtl
        };

        _memoryCache.Set(key, new HybridCacheService.CacheEnvelope<T>(value), opts);
        TrackKey(key, options?.Tags);
        return Task.CompletedTask;
    }

    public Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? ttl = null, CancellationToken ct = default)
        => GetOrCreateAsync(key, factory, new CacheEntryOptions(Ttl: ttl), ct);

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        CacheEntryOptions options,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(factory);

        if (string.IsNullOrWhiteSpace(key))
        {
            return await factory(ct);
        }

        if (_memoryCache.TryGetValue(key, out object? raw))
        {
            if (raw is HybridCacheService.CacheEnvelope<T> env)
                return env.Value;
            if (raw is T typed)
                return typed;
        }

        var value = await factory(ct);
        await SetAsync(key, value, options, ct);
        return value;
    }

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return Task.CompletedTask;
        }

        _memoryCache.Remove(key);
        lock (_trackingLock)
        {
            UntrackKeyLocked(key);
        }

        return Task.CompletedTask;
    }

    public Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(prefix))
        {
            return Task.CompletedTask;
        }

        string normalizedPrefix = prefix.Trim();
        var keysToRemove = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        lock (_trackingLock)
        {
            foreach (var key in _trackedKeys.Keys)
            {
                if (key.StartsWith(normalizedPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    keysToRemove.Add(key);
                }
            }

            if (_tagKeys.TryRemove(normalizedPrefix, out var tagged))
            {
                foreach (var key in tagged.Keys)
                {
                    keysToRemove.Add(key);
                }
            }

            foreach (var key in keysToRemove)
            {
                UntrackKeyLocked(key);
            }
        }

        foreach (var key in keysToRemove)
        {
            _memoryCache.Remove(key);
        }

        return Task.CompletedTask;
    }

    private void TrackKey(string key, IReadOnlyCollection<string>? tags)
    {
        lock (_trackingLock)
        {
            if (_trackedNodes.TryGetValue(key, out var existingNode))
            {
                _trackedOrder.Remove(existingNode);
                _trackedOrder.AddLast(existingNode);
            }
            else
            {
                var node = _trackedOrder.AddLast(key);
                _trackedNodes[key] = node;
                _trackedKeys[key] = 0;
            }

            UpdateKeyTagsLocked(key, tags);

            while (_trackedKeys.Count > MaxTrackedKeys && _trackedOrder.First is { } oldestNode)
            {
                UntrackKeyLocked(oldestNode.Value);
            }
        }
    }

    private void UpdateKeyTagsLocked(string key, IReadOnlyCollection<string>? tags)
    {
        RemoveKeyTagLinksLocked(key);

        if (tags == null || tags.Count == 0)
        {
            return;
        }

        HashSet<string>? normalizedTags = null;
        foreach (var rawTag in tags)
        {
            if (string.IsNullOrWhiteSpace(rawTag))
            {
                continue;
            }

            string tag = rawTag.Trim();
            normalizedTags ??= new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!normalizedTags.Add(tag))
            {
                continue;
            }

            var keysForTag = _tagKeys.GetOrAdd(
                tag,
                static _ => new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase));
            keysForTag[key] = 0;
        }

        if (normalizedTags != null)
        {
            _keyTags[key] = normalizedTags;
        }
    }

    private void UntrackKeyLocked(string key)
    {
        if (_trackedNodes.Remove(key, out var node))
        {
            _trackedOrder.Remove(node);
        }

        _trackedKeys.TryRemove(key, out _);
        RemoveKeyTagLinksLocked(key);
    }

    private void RemoveKeyTagLinksLocked(string key)
    {
        if (!_keyTags.TryRemove(key, out var oldTags))
        {
            return;
        }

        foreach (var tag in oldTags)
        {
            if (_tagKeys.TryGetValue(tag, out var keysForTag))
            {
                keysForTag.TryRemove(key, out _);
                if (keysForTag.IsEmpty)
                {
                    _tagKeys.TryRemove(tag, out _);
                }
            }
        }
    }
}
