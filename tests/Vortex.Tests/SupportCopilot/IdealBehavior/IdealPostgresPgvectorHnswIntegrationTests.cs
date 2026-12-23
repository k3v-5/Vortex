using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using NpgsqlTypes;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;

namespace Vortex.Tests.SupportCopilot.IdealBehavior;

public sealed class PostgresPgvectorFixture : IAsyncLifetime
{
    public string TempDbName { get; } = $"vortex_ideal_it_{Guid.NewGuid():N}"[..28];
    public string AdminConnString => "Host=127.0.0.1;Port=5432;Database=postgres;Username=vortex_user;Include Error Detail=true;";
    public string TestConnString { get; private set; } = string.Empty;
    public bool PgAvailable { get; private set; }
    public string? InitError { get; private set; }

    public VortexDbContext CreateContext()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseNpgsql(TestConnString)
            .Options;
        return new VortexDbContext(opts);
    }

    public async Task InitializeAsync()
    {
        TestConnString = $"Host=127.0.0.1;Port=5432;Database={TempDbName};Username=vortex_user;Include Error Detail=true;";
        try
        {
            await using var adminConn = new NpgsqlConnection(AdminConnString);
            await adminConn.OpenAsync();

            await using var createCmd = adminConn.CreateCommand();
            createCmd.CommandText = $"CREATE DATABASE \"{TempDbName}\" OWNER \"vortex_user\";";
            await createCmd.ExecuteNonQueryAsync();

            await using var db = CreateContext();
            await db.Database.EnsureCreatedAsync();

            string sqlDir = ResolveSqlDirectory();
            foreach (var scriptName in new[]
            {
                "012_create_rag_knowledge_chunks.sql",
                "014_pgvector_hybrid_rag_sync.sql",
                "015_upgrade_rag_bilingual_768_hnsw.sql",
                "016_pgvector_multi_dim_embeddings.sql"
            })
            {
                string sql = await File.ReadAllTextAsync(Path.Combine(sqlDir, scriptName));
                await ExecuteRawPgScriptAsync(db, sql);
            }

            var seeder = new DataSeederService(
                db,
                NullLogger<DataSeederService>.Instance,
                IdealBehaviorTestHarness.BuildConfig(),
                new IdealBehaviorTestHarness.Deterministic768EmbeddingProvider());
            await seeder.SeedCoreAsync();

            await ExecuteRawPgScriptAsync(db, "ANALYZE \"Control\".\"KnowledgeChunks\";");
            PgAvailable = true;
        }
        catch (Exception ex) when (ex is NpgsqlException or InvalidOperationException or IOException)
        {
            PgAvailable = false;
            InitError = ex.ToString();
        }
    }

    public async Task DisposeAsync()
    {
        try
        {
            NpgsqlConnection.ClearAllPools();
            await using var adminConn = new NpgsqlConnection(AdminConnString);
            await adminConn.OpenAsync();

            await using var termCmd = adminConn.CreateCommand();
            termCmd.CommandText = """
                SELECT pg_terminate_backend(pid)
                FROM pg_stat_activity
                WHERE datname = @dbName AND pid <> pg_backend_pid();
                """;
            termCmd.Parameters.AddWithValue("dbName", TempDbName);
            await termCmd.ExecuteNonQueryAsync();

            await using var dropCmd = adminConn.CreateCommand();
            dropCmd.CommandText = $"DROP DATABASE IF EXISTS \"{TempDbName}\";";
            await dropCmd.ExecuteNonQueryAsync();
        }
        catch (NpgsqlException ex)
        {
            System.Diagnostics.Trace.TraceWarning($"Cleanup warning for {TempDbName}: {ex.Message}");
        }
    }

    private static async Task ExecuteRawPgScriptAsync(VortexDbContext db, string sql)
    {
        var conn = (NpgsqlConnection)db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }

    private static string ResolveSqlDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            string candidate = Path.Combine(dir.FullName, "scripts", "sql");
            if (Directory.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Could not locate scripts/sql directory from test base path.");
    }
}

public sealed class IdealPostgresPgvectorHnswIntegrationTests : IClassFixture<PostgresPgvectorFixture>
{
    private readonly PostgresPgvectorFixture _fx;

    public IdealPostgresPgvectorHnswIntegrationTests(PostgresPgvectorFixture fx)
    {
        _fx = fx;
    }

    [Fact]
    public async Task ExplainAnalyze_ConfirmsHnswIndexScan_WithoutSequentialScanOnVecRaw()
    {
        _fx.PgAvailable.Should().BeTrue($"PostgreSQL 17 + pgvector must be running locally on 127.0.0.1:5432. Init error: {_fx.InitError}");
        await using var db = _fx.CreateContext();

        int activeWithVec = await db.Database
            .SqlQueryRaw<int>("SELECT COUNT(*)::int AS \"Value\" FROM \"Control\".\"KnowledgeChunks\" WHERE NOT \"IsDeleted\" AND \"IsActive\" AND \"EmbeddingVector\" IS NOT NULL")
            .SingleAsync();
        activeWithVec.Should().BeGreaterThan(200);

        float[] qVec = IdealBehaviorTestHarness.Deterministic768EmbeddingProvider.BuildVector("vigencia licencia federal operador tractocamion");
        string orTerms = PostgresVectorRagStore.BuildOrTsQuery("vigencia licencia federal operador");

        var conn = (NpgsqlConnection)db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();

        await using var tx = await conn.BeginTransactionAsync();
        await using (var bulkCmd = conn.CreateCommand())
        {
            bulkCmd.Transaction = tx;
            bulkCmd.CommandTimeout = 180;
            bulkCmd.CommandText = """
                INSERT INTO "Control"."KnowledgeChunks"
                    ("CompanyId","ScreenKey","SourceType","SourceKey","RequiredPermission","SensitivityLevel",
                     "TitleEs","TitleEn","ContentEs","ContentEn","CitationLabel","ContentHash","EmbeddingModel",
                     "EmbeddingDimensions","EmbeddingVectorJson","SearchableTokens","EmbeddingVector",
                     "IndexedAtUtc","CreatedAtUtc","IsActive","IsDeleted","CreatedBy")
                SELECT 0, 'Fleet.Perf' || g, 'SCREEN_MANIFEST', 'PERF_' || g, 'VIEW', 'INTERNAL',
                       'Perf ' || g, 'Perf ' || g, 'Contenido ' || g, 'Content ' || g, 'Perf', md5('perf_' || g),
                       'ollama:nomic-embed-text@768', 768, '[]', 'perf',
                       (SELECT "EmbeddingVector" FROM "Control"."KnowledgeChunks" WHERE "EmbeddingVector" IS NOT NULL LIMIT 1),
                       NOW(), NOW(), TRUE, FALSE, 'PERF_SEED'
                FROM generate_series(1, 28000) g;
                ANALYZE "Control"."KnowledgeChunks";
                SET LOCAL hnsw.iterative_scan = strict_order;
                SET LOCAL hnsw.ef_search = 100;
                """;
            await bulkCmd.ExecuteNonQueryAsync();
        }

        await using var explainCmd = conn.CreateCommand();
        explainCmd.Transaction = tx;
        explainCmd.CommandTimeout = 60;
        explainCmd.CommandText = "EXPLAIN (ANALYZE, BUFFERS, FORMAT TEXT)\n" + PostgresVectorRagStore.BuildHybridSearchSql();
        explainCmd.Parameters.AddWithValue("companyId", 0);
        explainCmd.Parameters.AddWithValue("isSuperAdmin", true);
        explainCmd.Parameters.Add(new NpgsqlParameter<string[]>("allowedScreens", NpgsqlDbType.Array | NpgsqlDbType.Text)
        {
            TypedValue = Array.Empty<string>()
        });
        explainCmd.Parameters.AddWithValue("callerRank", 3);
        explainCmd.Parameters.AddWithValue("hasQueryText", true);
        explainCmd.Parameters.AddWithValue("orTerms", orTerms);
        explainCmd.Parameters.AddWithValue("probeLimit", 40);
        explainCmd.Parameters.AddWithValue("rrfK", PostgresVectorRagStore.RrfK);
        explainCmd.Parameters.AddWithValue("topK", 5);
        explainCmd.Parameters.AddWithValue("hasActiveScreen", false);
        explainCmd.Parameters.AddWithValue("activeScreenKey", string.Empty);
        explainCmd.Parameters.AddWithValue("restrictToActiveScreen", false);
        explainCmd.Parameters.AddWithValue("queryVec", PostgresVectorRagStore.FormatPgVectorLiteral(qVec));
        explainCmd.Parameters.AddWithValue("embeddingDimensions", PostgresVectorRagStore.PgVectorDimensions);

        var planSb = new StringBuilder();
        await using (var reader = await explainCmd.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
                planSb.AppendLine(reader.GetString(0));
        }

        await tx.RollbackAsync();

        string plan = planSb.ToString();
        int lexBranchIdx = plan.IndexOf("->  Hash  (", StringComparison.Ordinal);
        string vecBranch = lexBranchIdx > 0 ? plan[..lexBranchIdx] : plan;

        plan.Should().Contain("IX_KnowledgeChunks_Embedding_Hnsw_768");
        plan.Should().Contain("Index Scan");
        vecBranch.Should().Contain("IX_KnowledgeChunks_Embedding_Hnsw_768");
        vecBranch.Should().NotContain("Seq Scan");
    }

    [Fact]
    public async Task BilingualSearchAndUnifiedRrf_And256DimFallbackLexicalSafety_WorkOnPg17()
    {
        _fx.PgAvailable.Should().BeTrue($"Init error: {_fx.InitError}");
        await using var db = _fx.CreateContext();
        const int tenantId = 101;
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, 61, "pg.user", "SUPER_ADMIN", Array.Empty<int>(), isSuperAdmin: true);

        var (_, rag768, _, _, _) = IdealBehaviorTestHarness.BuildStack(
            db,
            embeddingProvider: new IdealBehaviorTestHarness.Deterministic768EmbeddingProvider());

        var esRes = await rag768.SearchAsync(61, tenantId, new RagSearchRequest("vigencia licencia federal operador", TopK: 5), true, new[] { "SUPER_ADMIN" });
        esRes.IsSuccess.Should().BeTrue();
        esRes.Value.Hits.Should().NotBeEmpty();
        esRes.Value.Hits.Should().Contain(h => h.ScreenKey == "Fleet.AssignmentOrderBrowser" && h.LexicalScore > 0);
        // Weighted contextual RRF ceiling: (2 / (60 + 1)) * activeScreen(1.45) * tenant(1.25) * sourceType(1.20)
        esRes.Value.Hits[0].Score.Should().BeLessThanOrEqualTo(Math.Round((2.0 / (60.0 + 1.0)) * 1.45 * 1.25 * 1.20, 6));
        esRes.Value.Hits[0].Score.Should().BeGreaterThan(Math.Round(1.0 / (60.0 + 1.0), 6));

        var enRes = await rag768.SearchAsync(61, tenantId, new RagSearchRequest("CFDI stamping postal code", TopK: 5), true, new[] { "SUPER_ADMIN" });
        enRes.IsSuccess.Should().BeTrue();
        enRes.Value.Hits.Should().NotBeEmpty();
        enRes.Value.Hits.Should().Contain(h => h.ScreenKey == "Billing.CfdiInvoiceBrowser" && h.LexicalScore > 0);

        var (_, rag256, _, _, _) = IdealBehaviorTestHarness.BuildStack(
            db,
            embeddingProvider: new DeterministicLocalEmbeddingProvider());

        var fallbackRes = await rag256.SearchAsync(61, tenantId, new RagSearchRequest("federal driver license expiration", TopK: 5), true, new[] { "SUPER_ADMIN" });
        fallbackRes.IsSuccess.Should().BeTrue();
        fallbackRes.Value.Hits.Should().NotBeEmpty();
        fallbackRes.Value.Hits.Should().OnlyContain(h => h.VectorScore == 0d && h.LexicalScore > 0d);
    }

    [Fact]
    public async Task DegradedChunksHaveNullPgVector_SelfHealOnReindex_AndFeedbackLoopWorksOnPg17()
    {
        _fx.PgAvailable.Should().BeTrue($"Init error: {_fx.InitError}");
        await using var db = _fx.CreateContext();
        const int tenantId = 112;
        const int userId = 62;
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, userId, "pg.billing", "BILLING_SPECIALIST", new[] { 311 });

        var offlineHandler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, _, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        var ollamaConfig = IdealBehaviorTestHarness.BuildConfig(new Dictionary<string, string?>
        {
            ["Embeddings:Provider"] = "OLLAMA",
            ["Embeddings:ModelName"] = "nomic-embed-text",
            ["Embeddings:EndpointUrl"] = IdealBehaviorTestHarness.OllamaEmbedUrl
        });
        var failingProvider = HybridNeuralEmbeddingProvider.CreateWithHttpClient(
            ollamaConfig, new DeterministicLocalEmbeddingProvider(),
            NullLogger<HybridNeuralEmbeddingProvider>.Instance, new HttpClient(offlineHandler));

        var (_, ragDegraded, _, _, _) = IdealBehaviorTestHarness.BuildStack(db, embeddingProvider: failingProvider);
        var (_, _, _, copilotDegraded, _) = IdealBehaviorTestHarness.BuildStack(db, embeddingProvider: failingProvider);

        var session = await copilotDegraded.CreateSessionAsync(tenantId, userId, "pg.billing", "PG Billing",
            new CreateSupportSessionRequestDto("Billing.CfdiInvoiceBrowser", "Invoices", "Carta Porte", "¿Cómo validar carta porte?", null, "es"));
        session.IsSuccess.Should().BeTrue();
        int aiMsgId = session.Value.Messages.First(m => m.SenderType == "AI_COPILOT").Id;

        var auditRes = await copilotDegraded.SubmitCompanyLlmAuditAsync(tenantId, 99, new SubmitCompanyLlmAuditRequestDto(
            session.Value.Id, aiMsgId, 4, "MISSING_CONTEXT", "PG17 test", "Validacion carta porte mercancías peligrosas",
            "Para mercancías peligrosas en Carta Porte 3.1 es obligatorio capturar clave de material peligroso y póliza ambiental."));
        auditRes.IsSuccess.Should().BeTrue();

        var statusDegraded = await ragDegraded.GetIndexStatusAsync(tenantId);
        statusDegraded.Value.IsDegraded.Should().BeTrue();
        statusDegraded.Value.DegradedFallbackChunks.Should().BeGreaterThan(0);

        int nullVecCount = await db.Database
            .SqlQueryRaw<int>("SELECT COUNT(*)::int AS \"Value\" FROM \"Control\".\"KnowledgeChunks\" WHERE \"EmbeddingModel\" LIKE 'VORTEX_LOCAL_HASH%' AND \"EmbeddingVector\" IS NULL")
            .SingleAsync();
        nullVecCount.Should().BeGreaterThan(0);

        ITextEmbeddingProvider healProvider = await IdealBehaviorTestHarness.IsOllamaModelAvailableAsync("nomic-embed-text")
            ? HybridNeuralEmbeddingProvider.CreateWithHttpClient(
                ollamaConfig, new DeterministicLocalEmbeddingProvider(),
                NullLogger<HybridNeuralEmbeddingProvider>.Instance, new HttpClient())
            : new IdealBehaviorTestHarness.Deterministic768EmbeddingProvider();

        var (_, ragHealthy, _, _, _) = IdealBehaviorTestHarness.BuildStack(db, embeddingProvider: healProvider);
        var healRun = await ragHealthy.ReindexAsync(tenantId, "SYSTEM");
        healRun.IsSuccess.Should().BeTrue();

        var statusHealed = await ragHealthy.GetIndexStatusAsync(tenantId);
        statusHealed.Value.IsDegraded.Should().BeFalse();
        statusHealed.Value.DegradedFallbackChunks.Should().Be(0);

        var pgSearch = await ragHealthy.SearchAsync(
            userId, tenantId, new RagSearchRequest("material peligroso póliza ambiental carta porte", TopK: 5),
            false, new[] { "BILLING_SPECIALIST" });
        pgSearch.IsSuccess.Should().BeTrue();
        pgSearch.Value.Hits.Should().Contain(h => h.SourceType == RagSourceTypes.AuditedKnowledge && h.ContentEs.Contains("material peligroso"));
    }
}
