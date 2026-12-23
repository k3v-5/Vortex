using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Vortex.Application.Contracts;

namespace Vortex.Infrastructure.Data.Migrations;

/// <summary>
/// Motor empresarial de migraciones versionadas de base de datos para PostgreSQL.
/// Permite evolucionar el esquema DDL de forma incremental, auditada e idempotente en producción.
/// </summary>
public partial class DatabaseMigrationRunner : IDatabaseMigrationRunner
{
    private readonly VortexDbContext _context;
    private readonly DatabaseOptions _dbOptions;
    private readonly ILogger<DatabaseMigrationRunner> _logger;

    [GeneratedRegex(@"\bCONCURRENTLY\b", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex ConcurrentlyRegex();

    public DatabaseMigrationRunner(
        VortexDbContext context,
        DatabaseOptions dbOptions,
        ILogger<DatabaseMigrationRunner> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<int> ApplyPendingMigrationsAsync(CancellationToken cancellationToken = default)
    {
        if (_dbOptions.UseInMemoryDatabase || _dbOptions.Provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase) || _context.Database.IsInMemory())
        {
            _logger.LogInformation("DatabaseMigrationRunner: Omitiendo migraciones DDL en entorno In-Memory.");
            return 0;
        }

        var scriptsDir = ResolveScriptsDirectory();
        if (scriptsDir == null || !Directory.Exists(scriptsDir))
        {
            _logger.LogWarning("DatabaseMigrationRunner: Directorio de scripts SQL no encontrado. Omitiendo ejecución.");
            return 0;
        }

        await EnsureMigrationsTableExistsAsync(cancellationToken);

        var appliedMigrations = await GetAppliedMigrationIdsAsync(cancellationToken);
        var scriptFiles = Directory.GetFiles(scriptsDir, "*.sql")
            .OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase)
            .ToList();

        int appliedCount = 0;

        foreach (var scriptPath in scriptFiles)
        {
            var fileName = Path.GetFileName(scriptPath);
            var scriptId = Path.GetFileNameWithoutExtension(scriptPath);

            if (appliedMigrations.Contains(scriptId))
            {
                continue;
            }

            var sql = await File.ReadAllTextAsync(scriptPath, cancellationToken);
            if (string.IsNullOrWhiteSpace(sql))
            {
                continue;
            }

            var hash = ComputeSha256(sql);
            var sw = Stopwatch.StartNew();
            var requiresNonTransactional = ConcurrentlyRegex().IsMatch(sql);

            _logger.LogInformation(
                "DatabaseMigrationRunner: Aplicando migración {ScriptId} ({FileName}, NonTransactional={NonTx})...",
                scriptId,
                fileName,
                requiresNonTransactional);

            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                if (requiresNonTransactional)
                {
                    await ExecuteNonTransactionalMigrationAsync(sql, scriptId, fileName, hash, sw, cancellationToken);
                }
                else
                {
                    await ExecuteTransactionalMigrationAsync(sql, scriptId, fileName, hash, sw, cancellationToken);
                }
            });

            sw.Stop();
            _logger.LogInformation("DatabaseMigrationRunner: Migración {ScriptId} completada exitosamente en {ElapsedMs}ms.", scriptId, sw.ElapsedMilliseconds);
            appliedCount++;
        }

        if (appliedCount > 0)
        {
            _logger.LogInformation("DatabaseMigrationRunner: Se aplicaron {Count} migraciones pendientes exitosamente.", appliedCount);
        }

        return appliedCount;
    }

    private async Task ExecuteTransactionalMigrationAsync(
        string sql,
        string scriptId,
        string fileName,
        string hash,
        Stopwatch sw,
        CancellationToken cancellationToken)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var conn = _context.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open)
            {
                await conn.OpenAsync(cancellationToken);
            }

            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.CommandTimeout = Math.Max(_dbOptions.CommandTimeoutSeconds, 120);
                cmd.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await RecordMigrationAppliedAsync(scriptId, fileName, hash, (int)sw.ElapsedMilliseconds, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "DatabaseMigrationRunner: Error al aplicar migración {ScriptId}. Transacción revertida.", scriptId);
            throw;
        }
    }

    private async Task ExecuteNonTransactionalMigrationAsync(
        string sql,
        string scriptId,
        string fileName,
        string hash,
        Stopwatch sw,
        CancellationToken cancellationToken)
    {
        try
        {
            var conn = _context.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open)
            {
                await conn.OpenAsync(cancellationToken);
            }

            foreach (var statement in SplitSqlStatements(sql))
            {
                await using var cmd = conn.CreateCommand();
                cmd.CommandText = statement;
                cmd.CommandTimeout = Math.Max(_dbOptions.CommandTimeoutSeconds, 180);
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await RecordMigrationAppliedAsync(scriptId, fileName, hash, (int)sw.ElapsedMilliseconds, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DatabaseMigrationRunner: Error al aplicar migración no transaccional {ScriptId}.", scriptId);
            throw;
        }
    }

    private Task RecordMigrationAppliedAsync(
        string scriptId,
        string fileName,
        string hash,
        int durationMs,
        CancellationToken cancellationToken)
    {
        const string insertSql = """
            INSERT INTO "__VortexMigrations" ("Id", "ScriptName", "HashSha256", "AppliedAtUtc", "DurationMs")
            VALUES ({0}, {1}, {2}, {3}, {4})
            ON CONFLICT ("Id") DO NOTHING;
            """;

        return _context.Database.ExecuteSqlRawAsync(
            insertSql,
            new object[] { scriptId, fileName, hash, DateTime.UtcNow, durationMs },
            cancellationToken);
    }

    public async Task<IReadOnlyList<MigrationStatusDto>> GetMigrationHistoryAsync(CancellationToken cancellationToken = default)
    {
        if (_dbOptions.UseInMemoryDatabase || _dbOptions.Provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase) || _context.Database.IsInMemory())
        {
            return Array.Empty<MigrationStatusDto>();
        }

        var scriptsDir = ResolveScriptsDirectory();
        var allScriptFiles = scriptsDir != null && Directory.Exists(scriptsDir)
            ? Directory.GetFiles(scriptsDir, "*.sql").OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase).ToList()
            : new List<string>();

        await EnsureMigrationsTableExistsAsync(cancellationToken);

        var appliedMap = new Dictionary<string, (string Name, string Hash, DateTime AppliedAt, int Duration)>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var command = _context.Database.GetDbConnection().CreateCommand();
            command.CommandText = @"SELECT ""Id"", ""ScriptName"", ""HashSha256"", ""AppliedAtUtc"", ""DurationMs"" FROM ""__VortexMigrations"";";
            if (command.Connection?.State != ConnectionState.Open)
            {
                await _context.Database.OpenConnectionAsync(cancellationToken);
            }
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                appliedMap[reader.GetString(0)] = (reader.GetString(1), reader.GetString(2), reader.GetDateTime(3), reader.GetInt32(4));
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "DatabaseMigrationRunner: No se pudo leer el historial de migraciones.");
        }

        var result = new List<MigrationStatusDto>();
        foreach (var path in allScriptFiles)
        {
            var id = Path.GetFileNameWithoutExtension(path);
            var name = Path.GetFileName(path);
            if (appliedMap.TryGetValue(id, out var applied))
            {
                result.Add(new MigrationStatusDto(id, name, applied.Hash, applied.AppliedAt, applied.Duration, true));
            }
            else
            {
                var sql = File.Exists(path) ? File.ReadAllText(path) : "";
                result.Add(new MigrationStatusDto(id, name, ComputeSha256(sql), null, 0, false));
            }
        }

        return result;
    }

    private async Task EnsureMigrationsTableExistsAsync(CancellationToken cancellationToken)
    {
        const string ddl = """
            CREATE TABLE IF NOT EXISTS "__VortexMigrations" (
                "Id" VARCHAR(100) PRIMARY KEY,
                "ScriptName" VARCHAR(255) NOT NULL,
                "HashSha256" VARCHAR(64) NOT NULL,
                "AppliedAtUtc" TIMESTAMP WITH TIME ZONE NOT NULL,
                "DurationMs" INT NOT NULL
            );
            """;
        await _context.Database.ExecuteSqlRawAsync(ddl, cancellationToken);
    }

    private async Task<HashSet<string>> GetAppliedMigrationIdsAsync(CancellationToken cancellationToken)
    {
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var command = _context.Database.GetDbConnection().CreateCommand();
        command.CommandText = @"SELECT ""Id"" FROM ""__VortexMigrations"";";
        if (command.Connection?.State != ConnectionState.Open)
        {
            await _context.Database.OpenConnectionAsync(cancellationToken);
        }
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            ids.Add(reader.GetString(0));
        }
        return ids;
    }

    private static string? ResolveScriptsDirectory()
    {
        var roots = new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };
        foreach (var root in roots)
        {
            if (string.IsNullOrWhiteSpace(root)) continue;
            var dir = new DirectoryInfo(root);
            for (int depth = 0; depth < 8 && dir != null; depth++)
            {
                var candidate = Path.Combine(dir.FullName, "scripts", "sql");
                if (Directory.Exists(candidate) && Directory.GetFiles(candidate, "*.sql").Length > 0)
                {
                    return candidate;
                }
                dir = dir.Parent;
            }
        }

        return null;
    }

    private static IEnumerable<string> SplitSqlStatements(string sql)
    {
        var sb = new StringBuilder();
        bool inSingleQuote = false;
        bool inLineComment = false;
        bool inBlockComment = false;
        string? dollarTag = null;

        for (int i = 0; i < sql.Length; i++)
        {
            char c = sql[i];
            char next = i + 1 < sql.Length ? sql[i + 1] : '\0';

            if (inLineComment)
            {
                sb.Append(c);
                if (c == '\n') inLineComment = false;
                continue;
            }
            if (inBlockComment)
            {
                sb.Append(c);
                if (c == '*' && next == '/') { sb.Append(next); i++; inBlockComment = false; }
                continue;
            }
            if (dollarTag != null)
            {
                if (c == '$' && sql.AsSpan(i).StartsWith(dollarTag, StringComparison.Ordinal))
                {
                    sb.Append(dollarTag);
                    i += dollarTag.Length - 1;
                    dollarTag = null;
                }
                else
                {
                    sb.Append(c);
                }
                continue;
            }
            if (inSingleQuote)
            {
                sb.Append(c);
                if (c == '\'' && next == '\'') { sb.Append(next); i++; }
                else if (c == '\'') inSingleQuote = false;
                continue;
            }

            if (c == '-' && next == '-') { inLineComment = true; sb.Append(c); continue; }
            if (c == '/' && next == '*') { inBlockComment = true; sb.Append(c); continue; }
            if (c == '\'') { inSingleQuote = true; sb.Append(c); continue; }
            if (c == '$')
            {
                var closeIdx = sql.IndexOf('$', i + 1);
                if (closeIdx > i && closeIdx - i <= 32)
                {
                    var tag = sql[i..(closeIdx + 1)];
                    if (Regex.IsMatch(tag, @"^\$[a-zA-Z0-9_]*\$$"))
                    {
                        dollarTag = tag;
                        sb.Append(tag);
                        i = closeIdx;
                        continue;
                    }
                }
            }

            if (c == ';')
            {
                var stmt = sb.ToString().Trim();
                sb.Clear();
                if (!string.IsNullOrWhiteSpace(stmt)) yield return stmt;
                continue;
            }

            sb.Append(c);
        }

        var tail = sb.ToString().Trim();
        if (!string.IsNullOrWhiteSpace(tail)) yield return tail;
    }

    private static string ComputeSha256(string content)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
