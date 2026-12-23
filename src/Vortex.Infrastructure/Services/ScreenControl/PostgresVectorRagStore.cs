using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using NpgsqlTypes;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.ScreenControl;

/// <summary>
/// Native PostgreSQL 17 + pgvector (multi-dimension HNSW cosine distance &lt;=&gt; + bilingual GIN ES/EN tsvector + RRF)
/// execution store with strict SQL-level pre-filtering by CompanyId, RBAC allowed screens,
/// caller sensitivity rank, and embedding model/dimension isolation.
/// </summary>
public static partial class PostgresVectorRagStore
{
    public const int PgVectorDimensions = 768;
    public const int HalfVecDimension = 3072;
    public const int MaxPgVectorDimensions = 4000;
    public const double RrfK = 60.0;

    public static readonly IReadOnlySet<int> IndexedHnswDimensions = new HashSet<int>
    {
        384, 768, 1024, 1536, 3072
    };

    public static async Task SyncPgVectorsAsync(
        VortexDbContext db,
        IReadOnlyCollection<int> chunkIds,
        CancellationToken ct)
    {
        if (chunkIds.Count == 0 || !db.Database.IsNpgsql())
            return;

        if (db.Database.GetDbConnection() is not NpgsqlConnection conn)
            return;

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction() as NpgsqlTransaction;
        cmd.CommandText = """
            UPDATE "Control"."KnowledgeChunks"
            SET "EmbeddingVector" = CASE
                WHEN "EmbeddingDimensions" > 0
                 AND "EmbeddingDimensions" <= 4000
                 AND "EmbeddingModel" NOT LIKE 'VORTEX_LOCAL_HASH%'
                 AND "EmbeddingVectorJson" LIKE '[%]'
                 AND "EmbeddingVectorJson" <> '[]'
                THEN CAST("EmbeddingVectorJson" AS vector)
                ELSE NULL
            END
            WHERE "Id" = ANY(@ids);
            """;
        cmd.Parameters.Add(new NpgsqlParameter<int[]>("ids", NpgsqlDbType.Array | NpgsqlDbType.Integer)
        {
            TypedValue = chunkIds.ToArray()
        });

        await cmd.ExecuteNonQueryAsync(ct);
    }

    public static async Task<(int TotalCandidates, int FilteredOut, int AddedRedactions, List<RagChunkHitDto> Hits)>
        SearchHybridPgVectorAsync(
            VortexDbContext db,
            IPiiRedactionGuard piiGuard,
            int companyId,
            bool isSuperAdmin,
            IReadOnlyCollection<string> allowedScreens,
            int callerRank,
            float[] queryVec,
            string sanitizedQuery,
            string? activeScreenKey,
            int topK,
            bool piiMaskingRequired,
            CancellationToken ct,
            bool restrictToActiveScreen = false,
            string? embeddingModel = null)
    {
        if (db.Database.GetDbConnection() is not NpgsqlConnection conn)
        {
            throw new InvalidOperationException("PostgreSQL NpgsqlConnection required for PgVector RAG search.");
        }

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync(ct);

        string activeScreen = activeScreenKey?.Trim() ?? string.Empty;
        bool hasActiveScreen = !string.IsNullOrWhiteSpace(activeScreen);
        int clampedTopK = Math.Clamp(topK, 1, 20);
        int probeLimit = Math.Max(clampedTopK * 8, 40);
        string[] allowedArray = allowedScreens.ToArray();
        int queryDim = queryVec.Length;
        bool hasModelFilter = !string.IsNullOrWhiteSpace(embeddingModel);
        bool isLocalHashModel = hasModelFilter
            && embeddingModel!.StartsWith("VORTEX_LOCAL_HASH", StringComparison.OrdinalIgnoreCase);
        bool candidateVectorSearch = queryDim > 0
            && queryDim <= MaxPgVectorDimensions
            && !isLocalHashModel
            && (hasModelFilter || queryDim != DeterministicLocalEmbeddingProvider.VectorDimensions);
        string orTerms = BuildOrTsQuery(sanitizedQuery);
        bool hasQueryText = !string.IsNullOrWhiteSpace(orTerms);

        NpgsqlTransaction? externalTx = db.Database.CurrentTransaction?.GetDbTransaction() as NpgsqlTransaction;
        NpgsqlTransaction? localTx = externalTx == null
            ? await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct)
            : null;
        NpgsqlTransaction? activeTx = externalTx ?? localTx;

        try
        {
            bool useVectorSearch = candidateVectorSearch && await HasCompatibleVectorChunksAsync(
                conn, activeTx, companyId, queryDim, embeddingModel, ct);

            if (useVectorSearch)
            {
                await using var hnswCmd = conn.CreateCommand();
                hnswCmd.Transaction = activeTx;
                hnswCmd.CommandText = "SET LOCAL hnsw.iterative_scan = strict_order; SET LOCAL hnsw.ef_search = 100;";
                await hnswCmd.ExecuteNonQueryAsync(ct);
            }

            (int totalCandidates, int filteredOut) = await CountCandidatesAsync(
                conn, activeTx, companyId, isSuperAdmin, allowedArray, callerRank, ct);

            var hits = new List<RagChunkHitDto>(clampedTopK);
            int addedRedactions = 0;

            await using var cmd = conn.CreateCommand();
            cmd.Transaction = activeTx;
            cmd.CommandText = useVectorSearch
                ? BuildHybridSearchSql(queryDim, filterByModel: hasModelFilter)
                : BuildLexicalOnlySearchSql();
            cmd.Parameters.AddWithValue("companyId", companyId);
            cmd.Parameters.AddWithValue("isSuperAdmin", isSuperAdmin);
            cmd.Parameters.Add(new NpgsqlParameter<string[]>("allowedScreens", NpgsqlDbType.Array | NpgsqlDbType.Text)
            {
                TypedValue = allowedArray
            });
            cmd.Parameters.AddWithValue("callerRank", callerRank);
            cmd.Parameters.AddWithValue("hasQueryText", hasQueryText);
            cmd.Parameters.AddWithValue("orTerms", hasQueryText ? orTerms : "vortex_noop");
            cmd.Parameters.AddWithValue("hasActiveScreen", hasActiveScreen);
            cmd.Parameters.AddWithValue("activeScreenKey", activeScreen);
            cmd.Parameters.AddWithValue("restrictToActiveScreen", restrictToActiveScreen && hasActiveScreen);
            cmd.Parameters.AddWithValue("probeLimit", probeLimit);
            cmd.Parameters.AddWithValue("rrfK", RrfK);
            cmd.Parameters.AddWithValue("topK", clampedTopK);

            if (useVectorSearch)
            {
                cmd.Parameters.AddWithValue("queryVec", FormatPgVectorLiteral(queryVec));
                cmd.Parameters.AddWithValue("embeddingDimensions", queryDim);
                if (hasModelFilter)
                {
                    cmd.Parameters.AddWithValue("embeddingModel", embeddingModel!);
                }
            }

            await using (var reader = await cmd.ExecuteReaderAsync(ct))
            {
                while (await reader.ReadAsync(ct))
                {
                    string contentEs = reader.GetString(8);
                    string contentEn = reader.GetString(9);
                    bool redacted = false;

                    if (piiMaskingRequired)
                    {
                        var rEs = piiGuard.Redact(contentEs);
                        var rEn = piiGuard.Redact(contentEn);
                        if (rEs.RedactionCount > 0 || rEn.RedactionCount > 0)
                        {
                            redacted = true;
                            addedRedactions += rEs.RedactionCount + rEn.RedactionCount;
                            contentEs = rEs.RedactedText;
                            contentEn = rEn.RedactedText;
                        }
                    }

                    hits.Add(new RagChunkHitDto(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetString(4),
                        ScreenSensitivityLevels.Normalize(reader.GetString(5)),
                        reader.GetString(6),
                        reader.GetString(7),
                        contentEs,
                        contentEn,
                        reader.GetString(10),
                        reader.IsDBNull(11) ? null : reader.GetString(11),
                        Convert.ToDouble(reader.GetDecimal(13)),
                        Convert.ToDouble(reader.GetDecimal(14)),
                        Convert.ToDouble(reader.GetDecimal(15)),
                        redacted,
                        reader.IsDBNull(12) ? null : reader.GetString(12)));
                }
            }

            if (localTx != null)
            {
                await localTx.CommitAsync(ct);
            }

            return (totalCandidates, filteredOut, addedRedactions, hits);
        }
        finally
        {
            if (localTx != null)
            {
                await localTx.DisposeAsync();
            }
        }
    }

    private static async Task<bool> HasCompatibleVectorChunksAsync(
        NpgsqlConnection conn,
        DbTransaction? transaction,
        int companyId,
        int dimensions,
        string? embeddingModel,
        CancellationToken ct)
    {
        await using var checkCmd = conn.CreateCommand();
        checkCmd.Transaction = transaction as NpgsqlTransaction;
        bool filterByModel = !string.IsNullOrWhiteSpace(embeddingModel);
        checkCmd.CommandText = filterByModel
            ? """
              SELECT EXISTS (
                  SELECT 1
                  FROM "Control"."KnowledgeChunks" k
                  WHERE NOT k."IsDeleted"
                    AND k."IsActive"
                    AND k."EmbeddingVector" IS NOT NULL
                    AND k."EmbeddingDimensions" = @embeddingDimensions
                    AND k."EmbeddingModel" = @embeddingModel
                    AND (k."CompanyId" = 0 OR k."CompanyId" = @companyId)
                  LIMIT 1
              );
              """
            : """
              SELECT EXISTS (
                  SELECT 1
                  FROM "Control"."KnowledgeChunks" k
                  WHERE NOT k."IsDeleted"
                    AND k."IsActive"
                    AND k."EmbeddingVector" IS NOT NULL
                    AND k."EmbeddingDimensions" = @embeddingDimensions
                    AND (k."CompanyId" = 0 OR k."CompanyId" = @companyId)
                  LIMIT 1
              );
              """;
        checkCmd.Parameters.AddWithValue("companyId", companyId);
        checkCmd.Parameters.AddWithValue("embeddingDimensions", dimensions);
        if (filterByModel)
        {
            checkCmd.Parameters.AddWithValue("embeddingModel", embeddingModel!);
        }

        object? scalar = await checkCmd.ExecuteScalarAsync(ct);
        return scalar is bool exists && exists;
    }

    private static async Task<(int TotalCandidates, int FilteredOut)> CountCandidatesAsync(
        NpgsqlConnection conn,
        DbTransaction? transaction,
        int companyId,
        bool isSuperAdmin,
        string[] allowedArray,
        int callerRank,
        CancellationToken ct)
    {
        await using var countCmd = conn.CreateCommand();
        countCmd.Transaction = transaction as NpgsqlTransaction;
        countCmd.CommandText = BuildCountCandidatesSql();
        countCmd.Parameters.AddWithValue("companyId", companyId);
        countCmd.Parameters.AddWithValue("isSuperAdmin", isSuperAdmin);
        countCmd.Parameters.Add(new NpgsqlParameter<string[]>("allowedScreens", NpgsqlDbType.Array | NpgsqlDbType.Text)
        {
            TypedValue = allowedArray
        });
        countCmd.Parameters.AddWithValue("callerRank", callerRank);

        await using var rdr = await countCmd.ExecuteReaderAsync(ct);
        if (await rdr.ReadAsync(ct))
        {
            return (rdr.GetInt32(0), rdr.GetInt32(1));
        }

        return (0, 0);
    }

    public static string BuildOrTsQuery(string? sanitizedQuery)
    {
        var tokens = RagKnowledgeService.ExtractQueryTokens(sanitizedQuery)
            .Select(SanitizeTsQueryToken)
            .Where(t => t.Length >= 2)
            .Distinct(StringComparer.Ordinal)
            .Take(16)
            .ToList();

        return tokens.Count == 0 ? string.Empty : string.Join(" | ", tokens);
    }

    private static string SanitizeTsQueryToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return string.Empty;

        var sb = new StringBuilder(token.Length);
        foreach (char c in token)
        {
            if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    public static string FormatPgVectorLiteral(IReadOnlyList<float> vec)
    {
        var sb = new StringBuilder(vec.Count * 10 + 4);
        sb.Append('[');
        for (int i = 0; i < vec.Count; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append(vec[i].ToString("G7", CultureInfo.InvariantCulture));
        }
        sb.Append(']');
        return sb.ToString();
    }
}
