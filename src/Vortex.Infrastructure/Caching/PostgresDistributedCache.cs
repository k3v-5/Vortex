using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Npgsql;
using NpgsqlTypes;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Caching;

/// <summary>
/// Persistent PostgreSQL-backed IDistributedCache storing entries in "Control"."DistributedCacheEntries".
/// Enables session, permission, and lookup caches to survive API restarts without Redis/Valkey.
/// </summary>
public sealed class PostgresDistributedCache : IDistributedCache, IDisposable
{
    private static readonly TimeSpan DefaultEntryTtl = TimeSpan.FromMinutes(20);
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(5);

    private readonly string _connectionString;
    private readonly ILogger<PostgresDistributedCache> _logger;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private volatile bool _initialized;
    private long _lastCleanupUtcTicks = DateTimeOffset.UtcNow.UtcTicks;

    public PostgresDistributedCache(DatabaseOptions dbOptions, ILogger<PostgresDistributedCache> logger)
    {
        ArgumentNullException.ThrowIfNull(dbOptions);
        if (string.IsNullOrWhiteSpace(dbOptions.ConnectionString))
        {
            throw new InvalidOperationException("DatabaseOptions.ConnectionString is required for PostgresDistributedCache.");
        }

        _connectionString = dbOptions.ConnectionString;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public byte[]? Get(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;
        EnsureInitializedSync();

        DateTimeOffset now = DateTimeOffset.UtcNow;
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("""
            SELECT "Value", "SlidingExpirationInSeconds", "AbsoluteExpiration"
            FROM "Control"."DistributedCacheEntries"
            WHERE "Id" = @id AND "ExpiresAtTime" > @now;
            """, conn);
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        cmd.Parameters.Add("now", NpgsqlDbType.TimestampTz).Value = now;

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        byte[] value = (byte[])reader["Value"];
        long? slidingSecs = reader.IsDBNull(1) ? null : reader.GetInt64(1);
        DateTimeOffset? absExp = reader.IsDBNull(2) ? null : reader.GetFieldValue<DateTimeOffset>(2);
        reader.Close();

        if (slidingSecs.HasValue)
        {
            DateTimeOffset nextExp = ComputeSlidingExpiry(now, slidingSecs.Value, absExp);
            UpdateExpirationSync(conn, key, nextExp);
        }

        return value;
    }

    public async Task<byte[]?> GetAsync(string key, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;
        await EnsureInitializedAsync(token);

        DateTimeOffset now = DateTimeOffset.UtcNow;
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync(token);

        await using var cmd = new NpgsqlCommand("""
            SELECT "Value", "SlidingExpirationInSeconds", "AbsoluteExpiration"
            FROM "Control"."DistributedCacheEntries"
            WHERE "Id" = @id AND "ExpiresAtTime" > @now;
            """, conn);
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        cmd.Parameters.Add("now", NpgsqlDbType.TimestampTz).Value = now;

        await using var reader = await cmd.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;

        byte[] value = (byte[])reader["Value"];
        long? slidingSecs = reader.IsDBNull(1) ? null : reader.GetInt64(1);
        DateTimeOffset? absExp = reader.IsDBNull(2) ? null : reader.GetFieldValue<DateTimeOffset>(2);
        await reader.CloseAsync();

        if (slidingSecs.HasValue)
        {
            DateTimeOffset nextExp = ComputeSlidingExpiry(now, slidingSecs.Value, absExp);
            await UpdateExpirationAsync(conn, key, nextExp, token);
        }

        return value;
    }

    public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Cache key cannot be empty.", nameof(key));
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(options);
        EnsureInitializedSync();

        var (now, expiresAt, slidingSecs, absExp) = ComputeExpiration(options);
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = BuildUpsertCommand(conn, key, value, expiresAt, slidingSecs, absExp);
        cmd.ExecuteNonQuery();

        if (ShouldRunCleanup(now))
        {
            DeleteExpiredSync(conn, now);
        }
    }

    public async Task SetAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Cache key cannot be empty.", nameof(key));
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(options);
        await EnsureInitializedAsync(token);

        var (now, expiresAt, slidingSecs, absExp) = ComputeExpiration(options);
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync(token);

        await using var cmd = BuildUpsertCommand(conn, key, value, expiresAt, slidingSecs, absExp);
        await cmd.ExecuteNonQueryAsync(token);

        if (ShouldRunCleanup(now))
        {
            await DeleteExpiredAsync(conn, now, token);
        }
    }

    public void Refresh(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        EnsureInitializedSync();

        DateTimeOffset now = DateTimeOffset.UtcNow;
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand("""
            SELECT "SlidingExpirationInSeconds", "AbsoluteExpiration"
            FROM "Control"."DistributedCacheEntries"
            WHERE "Id" = @id AND "ExpiresAtTime" > @now;
            """, conn);
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        cmd.Parameters.Add("now", NpgsqlDbType.TimestampTz).Value = now;

        using var reader = cmd.ExecuteReader();
        if (!reader.Read() || reader.IsDBNull(0)) return;

        long slidingSecs = reader.GetInt64(0);
        DateTimeOffset? absExp = reader.IsDBNull(1) ? null : reader.GetFieldValue<DateTimeOffset>(1);
        reader.Close();

        UpdateExpirationSync(conn, key, ComputeSlidingExpiry(now, slidingSecs, absExp));
    }

    public async Task RefreshAsync(string key, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        await EnsureInitializedAsync(token);

        DateTimeOffset now = DateTimeOffset.UtcNow;
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync(token);

        await using var cmd = new NpgsqlCommand("""
            SELECT "SlidingExpirationInSeconds", "AbsoluteExpiration"
            FROM "Control"."DistributedCacheEntries"
            WHERE "Id" = @id AND "ExpiresAtTime" > @now;
            """, conn);
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        cmd.Parameters.Add("now", NpgsqlDbType.TimestampTz).Value = now;

        await using var reader = await cmd.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token) || reader.IsDBNull(0)) return;

        long slidingSecs = reader.GetInt64(0);
        DateTimeOffset? absExp = reader.IsDBNull(1) ? null : reader.GetFieldValue<DateTimeOffset>(1);
        await reader.CloseAsync();

        await UpdateExpirationAsync(conn, key, ComputeSlidingExpiry(now, slidingSecs, absExp), token);
    }

    public void Remove(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        EnsureInitializedSync();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand("""DELETE FROM "Control"."DistributedCacheEntries" WHERE "Id" = @id;""", conn);
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        cmd.ExecuteNonQuery();
    }

    public async Task RemoveAsync(string key, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        await EnsureInitializedAsync(token);

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync(token);
        await using var cmd = new NpgsqlCommand("""DELETE FROM "Control"."DistributedCacheEntries" WHERE "Id" = @id;""", conn);
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        await cmd.ExecuteNonQueryAsync(token);
    }

    private static NpgsqlCommand BuildUpsertCommand(
        NpgsqlConnection conn,
        string key,
        byte[] value,
        DateTimeOffset expiresAt,
        long? slidingSecs,
        DateTimeOffset? absExp)
    {
        var cmd = new NpgsqlCommand("""
            INSERT INTO "Control"."DistributedCacheEntries"
                ("Id", "Value", "ExpiresAtTime", "SlidingExpirationInSeconds", "AbsoluteExpiration")
            VALUES (@id, @val, @exp, @sliding, @abs)
            ON CONFLICT ("Id") DO UPDATE SET
                "Value" = EXCLUDED."Value",
                "ExpiresAtTime" = EXCLUDED."ExpiresAtTime",
                "SlidingExpirationInSeconds" = EXCLUDED."SlidingExpirationInSeconds",
                "AbsoluteExpiration" = EXCLUDED."AbsoluteExpiration";
            """, conn);
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        cmd.Parameters.Add("val", NpgsqlDbType.Bytea).Value = value;
        cmd.Parameters.Add("exp", NpgsqlDbType.TimestampTz).Value = expiresAt;
        cmd.Parameters.Add("sliding", NpgsqlDbType.Bigint).Value = slidingSecs.HasValue ? slidingSecs.Value : DBNull.Value;
        cmd.Parameters.Add("abs", NpgsqlDbType.TimestampTz).Value = absExp.HasValue ? absExp.Value : DBNull.Value;
        return cmd;
    }

    private static (DateTimeOffset Now, DateTimeOffset ExpiresAt, long? SlidingSeconds, DateTimeOffset? AbsoluteExpiration) ComputeExpiration(
        DistributedCacheEntryOptions options)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        DateTimeOffset? absExp = options.AbsoluteExpiration
            ?? (options.AbsoluteExpirationRelativeToNow.HasValue
                ? now.Add(options.AbsoluteExpirationRelativeToNow.Value)
                : null);

        long? slidingSecs = options.SlidingExpiration.HasValue
            ? Math.Max(1L, (long)Math.Ceiling(options.SlidingExpiration.Value.TotalSeconds))
            : null;

        DateTimeOffset expiresAt = slidingSecs.HasValue
            ? ComputeSlidingExpiry(now, slidingSecs.Value, absExp)
            : absExp ?? now.Add(DefaultEntryTtl);

        return (now, expiresAt, slidingSecs, absExp);
    }

    private static DateTimeOffset ComputeSlidingExpiry(DateTimeOffset now, long slidingSecs, DateTimeOffset? absExp)
    {
        DateTimeOffset slidingTarget = now.AddSeconds(slidingSecs);
        return absExp.HasValue && absExp.Value < slidingTarget ? absExp.Value : slidingTarget;
    }

    private static void UpdateExpirationSync(NpgsqlConnection conn, string key, DateTimeOffset nextExp)
    {
        using var cmd = new NpgsqlCommand("""
            UPDATE "Control"."DistributedCacheEntries" SET "ExpiresAtTime" = @exp WHERE "Id" = @id;
            """, conn);
        cmd.Parameters.Add("exp", NpgsqlDbType.TimestampTz).Value = nextExp;
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        cmd.ExecuteNonQuery();
    }

    private static async Task UpdateExpirationAsync(NpgsqlConnection conn, string key, DateTimeOffset nextExp, CancellationToken token)
    {
        await using var cmd = new NpgsqlCommand("""
            UPDATE "Control"."DistributedCacheEntries" SET "ExpiresAtTime" = @exp WHERE "Id" = @id;
            """, conn);
        cmd.Parameters.Add("exp", NpgsqlDbType.TimestampTz).Value = nextExp;
        cmd.Parameters.Add("id", NpgsqlDbType.Varchar).Value = key;
        await cmd.ExecuteNonQueryAsync(token);
    }

    private bool ShouldRunCleanup(DateTimeOffset now)
    {
        long previous = Interlocked.Read(ref _lastCleanupUtcTicks);
        if (now.UtcTicks - previous < CleanupInterval.Ticks) return false;
        return Interlocked.CompareExchange(ref _lastCleanupUtcTicks, now.UtcTicks, previous) == previous;
    }

    private void DeleteExpiredSync(NpgsqlConnection conn, DateTimeOffset now)
    {
        try
        {
            using var cmd = new NpgsqlCommand("""DELETE FROM "Control"."DistributedCacheEntries" WHERE "ExpiresAtTime" <= @now;""", conn);
            cmd.Parameters.Add("now", NpgsqlDbType.TimestampTz).Value = now;
            cmd.ExecuteNonQuery();
        }
        catch (NpgsqlException ex)
        {
            _logger.LogWarning(ex, "Expired distributed cache cleanup failed.");
        }
    }

    private async Task DeleteExpiredAsync(NpgsqlConnection conn, DateTimeOffset now, CancellationToken token)
    {
        try
        {
            await using var cmd = new NpgsqlCommand("""DELETE FROM "Control"."DistributedCacheEntries" WHERE "ExpiresAtTime" <= @now;""", conn);
            cmd.Parameters.Add("now", NpgsqlDbType.TimestampTz).Value = now;
            await cmd.ExecuteNonQueryAsync(token);
        }
        catch (NpgsqlException ex)
        {
            _logger.LogWarning(ex, "Expired distributed cache cleanup failed.");
        }
    }

    private void EnsureInitializedSync()
    {
        if (_initialized) return;
        _initLock.Wait();
        try
        {
            if (_initialized) return;
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand(EnsureSchemaSql, conn);
            cmd.ExecuteNonQuery();
            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private async Task EnsureInitializedAsync(CancellationToken token)
    {
        if (_initialized) return;
        await _initLock.WaitAsync(token);
        try
        {
            if (_initialized) return;
            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync(token);
            await using var cmd = new NpgsqlCommand(EnsureSchemaSql, conn);
            await cmd.ExecuteNonQueryAsync(token);
            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private const string EnsureSchemaSql = """
        CREATE SCHEMA IF NOT EXISTS "Control";
        CREATE TABLE IF NOT EXISTS "Control"."DistributedCacheEntries" (
            "Id" VARCHAR(449) PRIMARY KEY,
            "Value" BYTEA NOT NULL,
            "ExpiresAtTime" TIMESTAMPTZ NOT NULL,
            "SlidingExpirationInSeconds" BIGINT NULL,
            "AbsoluteExpiration" TIMESTAMPTZ NULL
        );
        CREATE INDEX IF NOT EXISTS "IX_Control_DistributedCacheEntries_ExpiresAtTime"
            ON "Control"."DistributedCacheEntries" ("ExpiresAtTime");
        """;

    public void Dispose() => _initLock.Dispose();
}
