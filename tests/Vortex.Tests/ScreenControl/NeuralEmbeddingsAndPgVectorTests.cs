using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Xunit;

namespace Vortex.Tests.ScreenControl;

public class NeuralEmbeddingsAndPgVectorTests
{
    private sealed class StubHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> handler) : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            if (request.Content != null)
            {
                LastBody = await request.Content.ReadAsStringAsync(cancellationToken);
            }
            return handler(request);
        }
    }

    private static VortexDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task HybridNeuralEmbeddingProvider_OllamaMode_ShouldBatchEmbedAndReturnNative768Vector()
    {
        var rawVecA = Enumerable.Range(0, 768).Select(i => (float)Math.Sin(i * 0.13)).ToArray();
        var rawVecB = Enumerable.Range(0, 768).Select(i => (float)Math.Cos(i * 0.07)).ToArray();

        var handler = new StubHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { model = "nomic-embed-text", embeddings = new[] { rawVecA, rawVecB } }),
                Encoding.UTF8,
                "application/json")
        });

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Embeddings:Provider"] = "OLLAMA",
                ["Embeddings:EndpointUrl"] = "http://127.0.0.1:11434/api/embed",
                ["Embeddings:ModelName"] = "nomic-embed-text"
            })
            .Build();

        var provider = HybridNeuralEmbeddingProvider.CreateWithHttpClient(
            config,
            new DeterministicLocalEmbeddingProvider(),
            NullLogger<HybridNeuralEmbeddingProvider>.Instance,
            new HttpClient(handler));

        provider.ProviderType.Should().Be("OLLAMA");
        provider.ModelName.Should().Be("ollama:nomic-embed-text@768");

        var vectors = await provider.GenerateEmbeddingsBatchAsync(["cruce fronterizo carta porte", "conciliación bancaria"]);
        vectors.Should().HaveCount(2);
        vectors[0].Should().HaveCount(768);
        vectors[1].Should().HaveCount(768);

        double norm0 = Math.Sqrt(vectors[0].Sum(v => (double)v * v));
        norm0.Should().BeApproximately(1.0, 1e-4);
        handler.LastRequest!.RequestUri!.AbsolutePath.Should().Be("/api/embed");
        handler.LastBody.Should().Contain("nomic-embed-text");
    }

    [Fact]
    public async Task HybridNeuralEmbeddingProvider_OpenAiMode_ShouldSendBearerAuthAndFallbackOnUpstreamFailure()
    {
        var openAiVec = Enumerable.Range(0, 256).Select(i => (i % 5 + 1) * 0.1f).ToArray();
        bool fail = false;

        var handler = new StubHttpHandler(_ =>
        {
            if (fail)
            {
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            }
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(new { data = new[] { new { index = 0, embedding = openAiVec } } }),
                    Encoding.UTF8,
                    "application/json")
            };
        });

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Embeddings:Provider"] = "OPENAI_COMPATIBLE",
                ["Embeddings:EndpointUrl"] = "https://embeddings.example.test/v1/embeddings",
                ["Embeddings:ModelName"] = "text-embedding-3-small",
                ["Embeddings:Dimensions"] = "256",
                ["Embeddings:ApiKey"] = "unit-test-ephemeral-token"
            })
            .Build();

        var local = new DeterministicLocalEmbeddingProvider();
        var provider = HybridNeuralEmbeddingProvider.CreateWithHttpClient(
            config, local, NullLogger<HybridNeuralEmbeddingProvider>.Instance, new HttpClient(handler));

        var okVec = await provider.GenerateEmbeddingAsync("pedimento exportación");
        okVec.Should().HaveCount(256);
        handler.LastRequest!.Headers.Authorization!.Scheme.Should().Be("Bearer");
        handler.LastBody.Should().Contain("\"dimensions\":256");

        // Trigger upstream error -> seamless fallback to deterministic local vector
        fail = true;
        var fallbackVec = await provider.GenerateEmbeddingAsync("pedimento exportación");
        fallbackVec.Should().BeEquivalentTo(local.GenerateEmbedding("pedimento exportación"));
    }

    [Fact]
    public void PostgresVectorRagStore_HybridSql_ShouldEnforcePreFilterAndPgVectorOperators()
    {
        string sql = PostgresVectorRagStore.BuildHybridSearchSql();

        sql.Should().Contain("WITH vec_raw AS");
        sql.Should().Contain("k.\"CompanyId\" = 0 OR k.\"CompanyId\" = @companyId");
        sql.Should().Contain("k.\"ScreenKey\" = ANY(@allowedScreens)");
        sql.Should().Contain("<= @callerRank");
        sql.Should().Contain("DISTINCT ON");
        sql.Should().Contain("CAST(@queryVec AS vector(768))");
        sql.Should().Contain("<=>");
        sql.Should().Contain("k.\"SearchTsvEs\" @@ to_tsquery('spanish', @orTerms)");
        sql.Should().Contain("k.\"SearchTsvEn\" @@ to_tsquery('english', @orTerms)");
        sql.Should().Contain("1.0 / (@rrfK + v.rank_vec)");
        sql.Should().Contain("LIMIT @topK");

        string literal = PostgresVectorRagStore.FormatPgVectorLiteral([0.5f, -0.25f, 1.0f]);
        literal.Should().Be("[0.5,-0.25,1]");
    }

    [Fact]
    public async Task RagService_OverAll201Screens_ShouldRetrieveExtendedScreensViaNodePermission_AndBlockPublicRole()
    {
        await using var db = CreateDbContext();
        var seeder = new DataSeederService(db);
        await seeder.SeedCoreAsync();

        var permMock = new Mock<IPermissionService>();
        var matrix = new PermissionMatrixDto
        {
            UserId = 90,
            CompanyId = 1,
            Nodes = new Dictionary<int, PermissionMatrixDto>
            {
                [111] = new PermissionMatrixDto { CanView = true }
            }
        };
        permMock.Setup(p => p.GetUserPermissionsAsync(90, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PermissionMatrixDto>.Success(matrix));

        var cache = new MemoryCache(new MemoryCacheOptions());
        var control = new ScreenControlService(db, permMock.Object, cache);
        var rag = new RagKnowledgeService(db, permMock.Object, control, new DeterministicLocalEmbeddingProvider(), new PiiRedactionGuard());

        var status = await rag.GetIndexStatusAsync(companyId: 1);
        status.IsSuccess.Should().BeTrue();
        status.Value.CoveredScreenCount.Should().BeGreaterThanOrEqualTo(201);
        status.Value.TotalActiveChunks.Should().BeGreaterThan(1000);
        status.Value.EmbeddingModel.Should().Be("VORTEX_LOCAL_HASH_256");

        // Operator with Node 111 permission can search extended Fleet.BordercrossingtransferManagement
        var allowedSearch = await rag.SearchAsync(
            90, 1, new RagSearchRequest("cruce fronterizo pedimento", "Fleet.BordercrossingtransferManagement", TopK: 5),
            isSuperAdmin: false, roles: ["OPERADOR"]);

        allowedSearch.IsSuccess.Should().BeTrue();
        allowedSearch.Value.Hits.Should().Contain(h => h.ScreenKey == "Fleet.BordercrossingtransferManagement");
        allowedSearch.Value.Hits.Should().NotContain(h => h.ScreenKey.StartsWith("Billing."));

        // Read-only viewer (PUBLIC sensitivity) must get 0 INTERNAL hits even on allowed Node 111
        var publicSearch = await rag.SearchAsync(
            90, 1, new RagSearchRequest("cruce fronterizo pedimento", "Fleet.BordercrossingtransferManagement", TopK: 5),
            isSuperAdmin: false, roles: ["VIEWER"]);

        publicSearch.IsSuccess.Should().BeTrue();
        publicSearch.Value.CallerSensitivityLevel.Should().Be("PUBLIC");
        publicSearch.Value.FilteredOutBySecurityCount.Should().BeGreaterThan(1000);
        publicSearch.Value.Hits.Should().BeEmpty();
    }

    [Fact]
    public async Task RuleAwareProvider_EndUserMode_ShouldHideRagAndInternalRuleCodes_WhileSupportKeepsRuleCode()
    {
        var provider = new Vortex.Infrastructure.Services.SupportCopilot.RuleAwareDiagnosticAiProvider();
        var ragHit = new RagChunkHitDto(
            ChunkId: 1,
            CompanyId: 0,
            ScreenKey: "Workshop.WorkOrderBrowser",
            SourceType: "BUSINESS_RULE",
            SourceKey: "WO_ODOMETER_CHECK",
            SensitivityLevel: "INTERNAL",
            TitleEs: "Regla Coherencia de Odómetro (WO_ODOMETER_CHECK)",
            TitleEn: "Rule Odometer Consistency (WO_ODOMETER_CHECK)",
            ContentEs: "El odómetro no puede ser menor al último registrado.",
            ContentEn: "Odometer cannot be lower than last validated reading.",
            CitationLabel: "Regla Global · WO_ODOMETER_CHECK",
            UiActionHint: null,
            Score: 0.92,
            VectorScore: 0.9,
            LexicalScore: 0.9,
            WasPiiRedacted: false);

        var endUserCtx = new Vortex.Application.Features.SupportCopilot.CopilotPromptContext(
            1, 10, "operador1", "Workshop.WorkOrderBrowser", "Órdenes Preventivas y Correctivas",
            "¿Por qué bloquea el odómetro?", [], ["VIEW"], [], [], "sys", "es",
            RagHits: [ragHit], IncludeTechnicalReferences: false);

        var endUserReply = await provider.GenerateResponseAsync(endUserCtx);
        endUserReply.ReplyText.Should().Contain("Guía y políticas relevantes");
        endUserReply.ReplyText.Should().NotContain("RAG");
        endUserReply.ReplyText.Should().NotContain("WO_ODOMETER_CHECK");

        var supportReply = await provider.GenerateResponseAsync(endUserCtx with { IncludeTechnicalReferences = true });
        supportReply.ReplyText.Should().Contain("WO_ODOMETER_CHECK");
        supportReply.ReplyText.Should().NotContain("RAG");
    }
}
