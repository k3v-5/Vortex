using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Npgsql;
using NpgsqlTypes;
using StackExchange.Redis;

namespace Vortex.Infrastructure.Caching;

public interface ICacheTagVersionStore
{
    Task<Dictionary<string, long>> GetVersionsAsync(IReadOnlyList<string> tags, CancellationToken ct = default);
    Task IncrementVersionAsync(string tag, CancellationToken ct = default);
}

/// <summary>
/// Persists tag/prefix version counters across Redis/Valkey, PostgreSQL ("Control"."CacheTagVersions"),
/// or bounded in-memory state when running without an external backing store.
/// </summary>
public sealed class CacheTagVersionStore : ICacheTagVersionStore, IDisposable
{
    private const string VersionKeyPrefix = "vtx:ver:";
    private static readonly TimeSpan VersionKeyTtl = TimeSpan.FromHours(24);

    private readonly IConnectionMultiplexer? _multiplexer;
    private readonly string? _postgresConnectionString;
    private readonly ILogger _logger;
    private readonly ConcurrentDictionary<string, long> _localTagVersions = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _pgInitLock = new(1, 1);
    private volatile bool _pgInitialized;

    public CacheTagVersionStore(ILogger<CacheTagVersionStore> logger)
        : this(null, null, logger)
    {
    }

    public CacheTagVersionStore(IConnectionMultiplexer? multiplexer, ILogger logger)
        : this(multiplexer, null, logger)
    {
    }

    public CacheTagVersionStore(string postgresConnectionString, ILogger<CacheTagVersionStore> logger)
        : this(null, postgresConnectionString, logger)
    {
    }

    private CacheTagVersionStore(
        IConnectionMultiplexer? multiplexer,
        string? postgresConnectionString,
        ILogger logger)
    {
        _multiplexer = multiplexer;
        _postgresConnectionString = string.IsNullOrWhiteSpace(postgresConnectionString) ? null : postgresConnectionString;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Dictionary<string, long>> GetVersionsAsync(IReadOnlyList<string> tags, CancellationToken ct = default)
    {
        var result = new Dictionary<string, long>(tags.Count, StringComparer.OrdinalIgnoreCase);
        if (tags.Count == 0) return result;

        if (_multiplexer is { IsConnected: true })
        {
            var db = _multiplexer.GetDatabase();
            var redisKeys = tags.Select(BuildVersionRedisKey).ToArray();
            var values = await db.StringGetAsync(redisKeys);

            for (int i = 0; i < tags.Count; i++)
            {
                long version = values[i].HasValue && values[i].TryParse(out long parsed) ? parsed : 0;
                result[tags[i]] = version;
            }

            return result;
        }

        if (_postgresConnectionString != null)
        {
            await EnsurePgInitializedAsync(ct);
            string[] normalizedTags = tags.Select(NormalizeTag).Distinct(StringComparer.Ordinal).ToArray();

            await using var conn = new NpgsqlConnection(_postgresConnectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand("""
                SELECT "TagKey", "Version"
                FROM "Control"."CacheTagVersions"
                WHERE "TagKey" = ANY(@tags);
                """, conn);
            cmd.Parameters.Add("tags", NpgsqlDbType.Array | NpgsqlDbType.Varchar).Value = normalizedTags;

            var fetched = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                fetched[reader.GetString(0)] = reader.GetInt64(1);
            }

            foreach (var tag in tags)
            {
                string norm = NormalizeTag(tag);
                result[tag] = fetched.TryGetValue(norm, out long ver) ? ver : 0;
            }

            return result;
        }

        foreach (var tag in tags)
        {
            result[tag] = _localTagVersions.TryGetValue(tag, out long ver) ? ver : 0;
        }

        return result;
    }

    public async Task IncrementVersionAsync(string tag, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(tag)) return;
        string normalized = tag.Trim();

        if (_multiplexer is { IsConnected: true })
        {
            var db = _multiplexer.GetDatabase();
            var versionKey = BuildVersionRedisKey(normalized);
            await db.StringIncrementAsync(versionKey);
            await db.KeyExpireAsync(versionKey, VersionKeyTtl);
            return;
        }

        if (_postgresConnectionString != null)
        {
            await EnsurePgInitializedAsync(ct);
            string pgKey = NormalizeTag(normalized);

            await using var conn = new NpgsqlConnection(_postgresConnectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand("""
                INSERT INTO "Control"."CacheTagVersions" ("TagKey", "Version", "UpdatedAtUtc")
                VALUES (@tagKey, 1, @now)
                ON CONFLICT ("TagKey") DO UPDATE SET
                    "Version" = "Control"."CacheTagVersions"."Version" + 1,
                    "UpdatedAtUtc" = EXCLUDED."UpdatedAtUtc";
                """, conn);
            cmd.Parameters.Add("tagKey", NpgsqlDbType.Varchar).Value = pgKey;
            cmd.Parameters.Add("now", NpgsqlDbType.TimestampTz).Value = DateTimeOffset.UtcNow;
            await cmd.ExecuteNonQueryAsync(ct);
            return;
        }

        _localTagVersions.AddOrUpdate(normalized, 1, (_, current) => current + 1);
    }

    private async Task EnsurePgInitializedAsync(CancellationToken ct)
    {
        if (_pgInitialized || _postgresConnectionString == null) return;
        await _pgInitLock.WaitAsync(ct);
        try
        {
            if (_pgInitialized) return;
            await using var conn = new NpgsqlConnection(_postgresConnectionString);
            await conn.OpenAsync(ct);
            await using var cmd = new NpgsqlCommand("""
                CREATE SCHEMA IF NOT EXISTS "Control";
                CREATE TABLE IF NOT EXISTS "Control"."CacheTagVersions" (
                    "TagKey" VARCHAR(256) PRIMARY KEY,
                    "Version" BIGINT NOT NULL DEFAULT 0,
                    "UpdatedAtUtc" TIMESTAMPTZ NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC')
                );
                """, conn);
            await cmd.ExecuteNonQueryAsync(ct);
            _pgInitialized = true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not initialize CacheTagVersions table in PostgreSQL.");
            throw;
        }
        finally
        {
            _pgInitLock.Release();
        }
    }

    private static string NormalizeTag(string tag) => tag.Trim().ToLowerInvariant();

    private static RedisKey BuildVersionRedisKey(string tag)
        => new($"{VersionKeyPrefix}{NormalizeTag(tag)}");

    public void Dispose() => _pgInitLock.Dispose();
}
