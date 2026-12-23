using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.ScreenControl;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.ScreenControl;

namespace Vortex.Tests.SupportCopilot.IdealBehavior;

public sealed class IdealEmbeddingsAndBilingualIndexingTests
{
    [Fact]
    public async Task OllamaMode_ProducesNative768DimL2NormalizedVectors_AndAppliesTaskPrefixes()
    {
        var raw768 = Enumerable.Range(1, 768).Select(i => (float)(i % 17 + 1)).ToArray();
        var handler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, _, _) =>
            Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(
                HttpStatusCode.OK,
                new { embeddings = new[] { raw768 } })));

        var config = IdealBehaviorTestHarness.BuildConfig(new Dictionary<string, string?>
        {
            ["Embeddings:Provider"] = "OLLAMA",
            ["Embeddings:ModelName"] = "nomic-embed-text",
            ["Embeddings:EndpointUrl"] = IdealBehaviorTestHarness.OllamaEmbedUrl
        });

        var provider = HybridNeuralEmbeddingProvider.CreateWithHttpClient(
            config,
            new DeterministicLocalEmbeddingProvider(),
            NullLogger<HybridNeuralEmbeddingProvider>.Instance,
            new HttpClient(handler));

        provider.ProviderType.Should().Be("OLLAMA");
        provider.Dimensions.Should().Be(768);
        provider.ModelName.Should().Be("ollama:nomic-embed-text@768");

        var docResult = await provider.GenerateEmbeddingDetailedAsync("Orden de asignación flota", EmbeddingInputKind.Document);
        var queryResult = await provider.GenerateEmbeddingDetailedAsync("How to dispatch a trip", EmbeddingInputKind.Query);

        docResult.Dimensions.Should().Be(768);
        docResult.Vector.Length.Should().Be(768);
        docResult.IsDegradedFallback.Should().BeFalse();
        docResult.ModelName.Should().Be("ollama:nomic-embed-text@768");

        double norm = Math.Sqrt(docResult.Vector.Sum(v => (double)v * v));
        norm.Should().BeApproximately(1.0, 1e-4);

        handler.Requests.Should().HaveCount(2);
        using var docJson = JsonDocument.Parse(handler.Requests[0].Body);
        docJson.RootElement.GetProperty("input")[0].GetString().Should().StartWith("search_document: ");

        using var qJson = JsonDocument.Parse(handler.Requests[1].Body);
        qJson.RootElement.GetProperty("input")[0].GetString().Should().StartWith("search_query: ");

        // Idempotent if prefix already exists
        await provider.GenerateEmbeddingDetailedAsync("search_query: already prefixed", EmbeddingInputKind.Query);
        using var idempJson = JsonDocument.Parse(handler.Requests[2].Body);
        idempJson.RootElement.GetProperty("input")[0].GetString().Should().Be("search_query: already prefixed");
    }

    [Fact]
    public async Task OllamaMode_RealLocalOllama_Returns768DimNormalizedVector_WhenAvailable()
    {
        bool available = await IdealBehaviorTestHarness.IsOllamaModelAvailableAsync("nomic-embed-text");
        available.Should().BeTrue("local Ollama nomic-embed-text model must be reachable for real 768-dim verification");

        var config = IdealBehaviorTestHarness.BuildConfig(new Dictionary<string, string?>
        {
            ["Embeddings:Provider"] = "OLLAMA",
            ["Embeddings:ModelName"] = "nomic-embed-text",
            ["Embeddings:EndpointUrl"] = IdealBehaviorTestHarness.OllamaEmbedUrl,
            ["Embeddings:Dimensions"] = "768"
        });

        var provider = HybridNeuralEmbeddingProvider.CreateWithHttpClient(
            config,
            new DeterministicLocalEmbeddingProvider(),
            NullLogger<HybridNeuralEmbeddingProvider>.Instance,
            new HttpClient());

        var doc = await provider.GenerateEmbeddingDetailedAsync("Registro de tractocamión y vigencia SCT", EmbeddingInputKind.Document);
        var query = await provider.GenerateEmbeddingDetailedAsync("tractor registration and SCT inspection", EmbeddingInputKind.Query);

        doc.IsDegradedFallback.Should().BeFalse();
        doc.Dimensions.Should().Be(768);
        doc.Vector.Length.Should().Be(768);
        doc.ModelName.Should().Be("ollama:nomic-embed-text@768");

        query.IsDegradedFallback.Should().BeFalse();
        query.Vector.Length.Should().Be(768);

        double norm = Math.Sqrt(query.Vector.Sum(v => (double)v * v));
        norm.Should().BeApproximately(1.0, 1e-4);
    }

    [Fact]
    public void SyncGenerateEmbedding_ThrowsInOllamaMode_AndWorksInLocalHashMode()
    {
        var ollamaConfig = IdealBehaviorTestHarness.BuildConfig(new Dictionary<string, string?>
        {
            ["Embeddings:Provider"] = "OLLAMA",
            ["Embeddings:ModelName"] = "nomic-embed-text"
        });

        var ollamaProvider = new HybridNeuralEmbeddingProvider(
            ollamaConfig,
            new DeterministicLocalEmbeddingProvider(),
            NullLogger<HybridNeuralEmbeddingProvider>.Instance);

        Action act = () => ollamaProvider.GenerateEmbedding("test text");
        act.Should().Throw<NotSupportedException>();

        var hashConfig = IdealBehaviorTestHarness.BuildConfig(new Dictionary<string, string?>
        {
            ["Embeddings:Provider"] = "LOCAL_HASH"
        });
        var hashProvider = new HybridNeuralEmbeddingProvider(
            hashConfig,
            new DeterministicLocalEmbeddingProvider(),
            NullLogger<HybridNeuralEmbeddingProvider>.Instance);

        var vec = hashProvider.GenerateEmbedding("local hash embedding");
        vec.Length.Should().Be(256);
    }

    [Fact]
    public async Task UpstreamFailure_LabelsFallbackAsLocalHash256_ReportsDegraded_AndSelfHealsOnRecovery()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        db.ScreenManifests.Add(new ScreenManifest
        {
            ScreenKey = "Fleet.UnitBrowser",
            ModuleCode = "FLEET",
            RoutePath = "/fleet/units",
            TitleEs = "Tractocamiones",
            TitleEn = "Tractors & Fleet Units",
            PurposeEs = "Gestión de unidades motrices",
            PurposeEn = "Master catalog of powered units",
            RequiredPermission = "FLEET_MASTER_VIEW",
            MinSensitivityLevel = ScreenSensitivityLevels.Internal,
            IsActive = true
        });
        await db.SaveChangesAsync();

        bool failUpstream = true;
        var handler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, body, _) =>
        {
            if (failUpstream)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
            }

            using var doc = JsonDocument.Parse(body);
            int count = doc.RootElement.GetProperty("input").GetArrayLength();
            var list = Enumerable.Range(0, count)
                .Select(i => IdealBehaviorTestHarness.Deterministic768EmbeddingProvider.BuildVector($"item_{i}"))
                .ToArray();
            return Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(
                HttpStatusCode.OK,
                new { embeddings = list }));
        });

        var config = IdealBehaviorTestHarness.BuildConfig(new Dictionary<string, string?>
        {
            ["Embeddings:Provider"] = "OLLAMA",
            ["Embeddings:ModelName"] = "nomic-embed-text",
            ["Embeddings:EndpointUrl"] = IdealBehaviorTestHarness.OllamaEmbedUrl
        });

        var provider = HybridNeuralEmbeddingProvider.CreateWithHttpClient(
            config,
            new DeterministicLocalEmbeddingProvider(),
            NullLogger<HybridNeuralEmbeddingProvider>.Instance,
            new HttpClient(handler));

        var (_, rag, _, _, _) = IdealBehaviorTestHarness.BuildStack(db, embeddingProvider: provider);

        var degradedRun = await rag.ReindexAsync(0, "SYSTEM");
        degradedRun.IsSuccess.Should().BeTrue();
        degradedRun.Value.ChunksInserted.Should().Be(1);

        var storedDegraded = await db.KnowledgeChunks.SingleAsync();
        storedDegraded.EmbeddingModel.Should().Be("VORTEX_LOCAL_HASH_256");
        storedDegraded.EmbeddingDimensions.Should().Be(256);
        storedDegraded.EmbeddingModel.Should().NotContain("nomic-embed-text");

        var degradedStatus = await rag.GetIndexStatusAsync(0);
        degradedStatus.IsSuccess.Should().BeTrue();
        degradedStatus.Value.IsDegraded.Should().BeTrue();
        degradedStatus.Value.DegradedFallbackChunks.Should().Be(1);
        degradedStatus.Value.ActiveProviderType.Should().Be("OLLAMA");
        degradedStatus.Value.ActiveDimensions.Should().Be(768);

        // Recover upstream and verify self-healing
        failUpstream = false;
        var healedRun = await rag.ReindexAsync(0, "SYSTEM");
        healedRun.IsSuccess.Should().BeTrue();
        healedRun.Value.ChunksUpdated.Should().Be(1);

        var storedHealed = await db.KnowledgeChunks.SingleAsync();
        storedHealed.EmbeddingModel.Should().Be("ollama:nomic-embed-text@768");
        storedHealed.EmbeddingDimensions.Should().Be(768);

        var healthyStatus = await rag.GetIndexStatusAsync(0);
        healthyStatus.IsSuccess.Should().BeTrue();
        healthyStatus.Value.IsDegraded.Should().BeFalse();
        healthyStatus.Value.DegradedFallbackChunks.Should().Be(0);
    }

    [Fact]
    public async Task BilingualContentHash_MutatesOnEnglishTitleContentOrCitationChange()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        var manifest = new ScreenManifest
        {
            ScreenKey = "Billing.CfdiInvoiceBrowser",
            ModuleCode = "BILLING",
            RoutePath = "/billing/invoices",
            TitleEs = "Facturas CFDI",
            TitleEn = "CFDI Invoices",
            PurposeEs = "Timbrado fiscal CFDI 4.0",
            PurposeEn = "SAT CFDI 4.0 invoicing",
            RequiredPermission = "BILLING_VIEW",
            MinSensitivityLevel = ScreenSensitivityLevels.Pii,
            IsActive = true
        };
        db.ScreenManifests.Add(manifest);
        await db.SaveChangesAsync();

        var (_, rag, _, _, _) = IdealBehaviorTestHarness.BuildStack(db);
        await rag.ReindexAsync(0, "SYSTEM");

        var chunk = await db.KnowledgeChunks.AsNoTracking().SingleAsync();
        string initialHash = chunk.ContentHash;

        // Mutate English TitleEn only -> ContentHash must change
        manifest.TitleEn = "CFDI 4.0 Freight Invoices & Waybill";
        await db.SaveChangesAsync();

        var update1 = await rag.ReindexAsync(0, "SYSTEM");
        update1.Value.ChunksUpdated.Should().Be(1);
        string hashAfterTitleEn = (await db.KnowledgeChunks.AsNoTracking().SingleAsync()).ContentHash;
        hashAfterTitleEn.Should().NotBe(initialHash);

        // Mutate English PurposeEn (ContentEn) only -> ContentHash must change again
        manifest.PurposeEn = "SAT CFDI 4.0 stamping with Carta Porte 3.1 supplement validation";
        await db.SaveChangesAsync();

        var update2 = await rag.ReindexAsync(0, "SYSTEM");
        update2.Value.ChunksUpdated.Should().Be(1);
        var chunkAfterContentEn = await db.KnowledgeChunks.AsNoTracking().SingleAsync();
        chunkAfterContentEn.ContentHash.Should().NotBe(hashAfterTitleEn);
        chunkAfterContentEn.SearchableTokens.Should().Contain("supplement");
    }

    [Fact]
    public async Task VisualGuide_IndexesRealEnglishSteps_AndEnglishUiActionHintEn()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        var manifest = new ScreenManifest
        {
            ScreenKey = "Fleet.AssignmentOrderBrowser",
            ModuleCode = "FLEET",
            RoutePath = "/fleet/assignment-orders",
            TitleEs = "Órdenes de Asignación",
            TitleEn = "Assignment Orders",
            PurposeEs = "Programación de viajes",
            PurposeEn = "Trip dispatch scheduling",
            RequiredPermission = "FLEET_DISPATCH_VIEW",
            MinSensitivityLevel = ScreenSensitivityLevels.Internal,
            IsActive = true
        };
        db.ScreenManifests.Add(manifest);
        await db.SaveChangesAsync();

        var guide = new ScreenVisualGuide
        {
            ScreenManifestId = manifest.Id,
            CompanyId = 0,
            GuideCode = "GUIDE_FLEET_DISPATCH",
            TitleEs = "Guía de Despacho",
            TitleEn = "Dispatch Walkthrough Guide",
            SummaryEs = "Pasos para despachar un viaje.",
            SummaryEn = "Steps to dispatch a freight trip.",
            ApprovalStatus = VisualGuideApprovalStatuses.Approved,
            IsActive = true,
            Steps = new List<ScreenVisualGuideStep>
            {
                new()
                {
                    StepOrder = 1,
                    DomTargetId = "fleet.assignment.unitId",
                    TitleEs = "Seleccionar Tractocamión",
                    TitleEn = "Select Tractor Unit",
                    InstructionEs = "Elige una unidad disponible.",
                    InstructionEn = "Pick an available tractor unit.",
                    SensitivityLevel = ScreenSensitivityLevels.Internal
                },
                new()
                {
                    StepOrder = 2,
                    DomTargetId = "fleet.assignment.btnDispatch",
                    TitleEs = "Confirmar Despacho",
                    TitleEn = "Confirm Trip Dispatch",
                    InstructionEs = "Presiona Despachar.",
                    InstructionEn = "Click Dispatch Trip.",
                    SensitivityLevel = ScreenSensitivityLevels.Internal
                }
            }
        };
        db.ScreenVisualGuides.Add(guide);
        await db.SaveChangesAsync();

        var (_, rag, _, _, _) = IdealBehaviorTestHarness.BuildStack(db);
        await rag.ReindexAsync(0, "SYSTEM");

        var guideChunk = await db.KnowledgeChunks
            .AsNoTracking()
            .SingleAsync(c => c.SourceType == RagSourceTypes.VisualGuide);

        guideChunk.ContentEs.Should().Contain("Pasos visuales: 1. Seleccionar Tractocamión -> 2. Confirmar Despacho");
        guideChunk.ContentEn.Should().Contain("Visual steps: 1. Select Tractor Unit -> 2. Confirm Trip Dispatch");
        guideChunk.ContentEn.Should().NotContain("Seleccionar Tractocamión");
        guideChunk.UiActionHint.Should().Be("[[UI_GUIDE:GUIDE_FLEET_DISPATCH|Abrir Guía de Despacho]]");
        guideChunk.UiActionHintEn.Should().Be("[[UI_GUIDE:GUIDE_FLEET_DISPATCH|Open Dispatch Walkthrough Guide]]");
    }
}
