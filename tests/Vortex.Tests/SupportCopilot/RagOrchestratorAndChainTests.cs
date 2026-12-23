using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;
using Xunit;

namespace Vortex.Tests.SupportCopilot;

public class RagOrchestratorAndChainTests
{
    [Fact]
    public void Reranker_BoostsActiveScreenAndTenantOverride_OverCrossScreenNoise()
    {
        var hits = new List<RagChunkHitDto>
        {
            BuildHit(1, 0, "Billing.CfdiInvoiceBrowser", "BUSINESS_RULE", "Comprobantes de viaje y viáticos", 0.58, 0.25),
            BuildHit(2, 0, "Fleet.TripLogisticsBrowser", "FIELD_MANIFEST", "Campo Unidad Tractocamión en bitácora de viaje", 0.52, 0.20),
            BuildHit(3, 1, "Fleet.TripLogisticsBrowser", "AUDITED_KNOWLEDGE", "Política verificada de bitácora de viaje", 0.50, 0.22)
        };

        var result = RagContextualReranker.RerankAndEvaluate(
            hits,
            "bitacora viaje unidad",
            "Fleet.TripLogisticsBrowser",
            companyId: 1,
            maxResults: 3,
            enableAbstentionGate: true);

        result.IsGrounded.Should().BeTrue();
        result.Hits.Should().HaveCount(3);
        result.Hits[0].ChunkId.Should().Be(3); // Tenant-verified override on active screen wins
        result.Hits[1].ChunkId.Should().Be(2); // Active screen field beats cross-screen hit
    }

    [Fact]
    public void Reranker_Abstains_WhenOnlyIrrelevantLowSignalHitsExist()
    {
        var noisyHits = new List<RagChunkHitDto>
        {
            BuildHit(10, 0, "Workshop.FixedassetManagement", "FIELD_MANIFEST", "Etiqueta patrimonial de herramienta", 0.28, 0.0),
            BuildHit(11, 0, "Billing.CreditNoteBrowser", "BUSINESS_RULE", "Notas de crédito CFDI", 0.31, 0.0)
        };

        var result = RagContextualReranker.RerankAndEvaluate(
            noisyHits,
            "Como configurar geocercas de temperatura",
            "Fleet.TripLogisticsBrowser",
            companyId: 1,
            maxResults: 5,
            enableAbstentionGate: true);

        result.IsGrounded.Should().BeFalse();
        result.Reason.Should().Be("INSUFFICIENT_GROUNDED_EVIDENCE");
        result.Hits.Should().BeEmpty();
    }

    [Fact]
    public void QueryRewriter_ExpandsDomainSynonyms_WithoutHistory()
    {
        string rewritten = CopilotQueryRewriter.RewriteForRetrieval(
            "No me deja asignar un chofer al tracto",
            history: null,
            screenKey: "Fleet.TripLogisticsBrowser");

        rewritten.Should().Contain("operador");
        rewritten.Should().Contain("unidad");
        rewritten.Should().Contain("tractocamion");
    }

    [Fact]
    public void Orchestrator_ClassifiesAllIntents_AndRestrictsToolsPerIntent()
    {
        CopilotOrchestrator.BuildPlan("Quiero hablar con soporte humano", null, "Fleet.UnitBrowser")
            .Intent.Should().Be(CopilotIntent.ExplicitEscalation);

        var permPlan = CopilotOrchestrator.BuildPlan("¿Qué permisos activos tengo?", null, "Fleet.UnitBrowser");
        permPlan.Intent.Should().Be(CopilotIntent.Permissions);
        permPlan.RequireDeterministic.Should().BeTrue();
        permPlan.AllowedMcpTools.Should().BeEmpty();
        permPlan.IncludePermissionsInPrompt.Should().BeTrue();

        var errPlan = CopilotOrchestrator.BuildPlan(
            "Error al registrar bitácora: La unidad motriz es obligatoria.", null, "Fleet.TripLogisticsBrowser");
        errPlan.Intent.Should().Be(CopilotIntent.ValidationError);
        errPlan.RequireDeterministic.Should().BeTrue();
        errPlan.IncludePermissionsInPrompt.Should().BeFalse();

        var livePlan = CopilotOrchestrator.BuildPlan("Muéstrame las últimas bitácoras de viaje", null, "Fleet.TripLogisticsBrowser");
        livePlan.Intent.Should().Be(CopilotIntent.LiveDataQuery);
        livePlan.AllowedMcpTools.Should().Contain("vortex_query_operational_records");

        var howToPlan = CopilotOrchestrator.BuildPlan("¿Cómo registro un viaje en esta pantalla?", null, "Fleet.TripLogisticsBrowser");
        howToPlan.Intent.Should().Be(CopilotIntent.ScreenHowTo);
        howToPlan.RestrictRagToActiveScreen.Should().BeTrue();
        howToPlan.AllowedMcpTools.Should().BeEquivalentTo(new[] { "vortex_get_screen_manifest", "vortex_get_visual_guides" });

        var policyPlan = CopilotOrchestrator.BuildPlan("¿Qué regla de empresa aplica para odómetro?", null, "Workshop.WorkOrderBrowser");
        policyPlan.Intent.Should().Be(CopilotIntent.CompanyPolicy);
        policyPlan.AllowedMcpTools.Should().Contain("vortex_get_company_rules");
    }

    [Fact]
    public void Orchestrator_AppendVerifiedUiActions_BlocksUnauthorizedNavLinks()
    {
        var hits = new List<RagChunkHitDto>
        {
            BuildHit(1, 0, "Fleet.TripLogisticsBrowser", "FIELD_MANIFEST", "Folio", 0.8, 0.4,
                uiHint: "[[UI_NAV:Master.UserBrowser|Ir a Usuarios]]"),
            BuildHit(2, 0, "Fleet.TripLogisticsBrowser", "FIELD_MANIFEST", "Folio", 0.8, 0.4,
                uiHint: "[[UI_NAV:Workshop.WorkOrderBrowser|Ir a Taller]]")
        };

        var ctx = new CopilotPromptContext(
            1, 3, "taller", "Workshop.WorkOrderBrowser", "Taller",
            "¿Cómo funciona esta pantalla?",
            Array.Empty<ScreenFieldIssueDto>(),
            Array.Empty<string>(),
            Array.Empty<ScreenKnowledgeDto>(),
            Array.Empty<string>(),
            "System",
            "es",
            AvailableModules: new[]
            {
                new CopilotNavigationSuggestionDto("Workshop.WorkOrderBrowser", "Taller", "Workshop", "Workshop")
            },
            RagHits: hits,
            ApprovedVisualGuideCode: "GUIDE_WO");

        var plan = CopilotOrchestrator.BuildPlan(ctx.UserPrompt, null, ctx.ScreenKey);
        string enriched = CopilotOrchestrator.AppendVerifiedUiActions("Respuesta base.", ctx, plan, isEnglish: false);

        enriched.Should().NotContain("Master.UserBrowser");
        enriched.Should().Contain("[[UI_NAV:Workshop.WorkOrderBrowser|Ir a Taller]]");
        enriched.Should().Contain("[[UI_GUIDE:GUIDE_WO|Ver Guía Visual Interactiva]]");
    }

    [Fact]
    public void CircuitBreaker_OpensAfterThreshold_AndHalfOpensAfterCooldown()
    {
        DateTime now = new(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc);
        var breaker = new LlmCircuitBreaker(failureThreshold: 3, windowSeconds: 60, cooldownSeconds: 30, () => now);

        breaker.CanAttempt("tier1").Should().BeTrue();
        breaker.RecordFailure("tier1");
        breaker.RecordFailure("tier1");
        breaker.CanAttempt("tier1").Should().BeTrue();
        breaker.RecordFailure("tier1");
        breaker.CanAttempt("tier1").Should().BeFalse();

        now = now.AddSeconds(31);
        breaker.CanAttempt("tier1").Should().BeTrue();
        breaker.RecordSuccess("tier1");
        breaker.CanAttempt("tier1").Should().BeTrue();
    }

    [Fact]
    public async Task LlmChainExecutor_FallsBackToSecondaryModel_AndSkipsOpenCircuit()
    {
        var calls = new List<string>();
        var openAiStub = new FakeProvider("OPENAI_COMPATIBLE", ctx =>
        {
            calls.Add(ctx.ConfiguredModelName ?? "default");
            if (ctx.ConfiguredModelName == "fast-broken")
                return new CopilotProviderReply(false, "OPENAI_COMPATIBLE", "err", 0m, null, 5, EscalationReason: "timeout");
            return new CopilotProviderReply(true, "OPENAI_COMPATIBLE", "Respuesta sólida del Tier 2.", 0.9m, "LLM_OK", 12);
        });
        var localStub = new FakeProvider("LOCAL_RULE_ENGINE", _ =>
            new CopilotProviderReply(true, "LOCAL_RULE_ENGINE", "Fallback determinista.", 0.85m, "LOCAL", 1));

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Copilot:ProviderChain:0:Name"] = "TIER1_FAST",
                ["Copilot:ProviderChain:0:ProviderKey"] = "OPENAI_COMPATIBLE",
                ["Copilot:ProviderChain:0:ModelName"] = "fast-broken",
                ["Copilot:ProviderChain:1:Name"] = "TIER2_STRONG",
                ["Copilot:ProviderChain:1:ProviderKey"] = "OPENAI_COMPATIBLE",
                ["Copilot:ProviderChain:1:ModelName"] = "strong-ok",
                ["Copilot:ProviderChain:2:Name"] = "TIER3_RULES",
                ["Copilot:ProviderChain:2:ProviderKey"] = "LOCAL_RULE_ENGINE"
            })
            .Build();

        var breaker = new LlmCircuitBreaker(failureThreshold: 1, windowSeconds: 60, cooldownSeconds: 60);
        var executor = new LlmChainExecutor(new ICopilotAiProvider[] { openAiStub, localStub }, config, breaker);

        var ctx = new CopilotPromptContext(
            1, 11, "qa.tester", "Fleet.TripLogisticsBrowser", "Bitácoras",
            "Explícame el flujo de captura de viaje",
            Array.Empty<ScreenFieldIssueDto>(),
            Array.Empty<string>(),
            Array.Empty<ScreenKnowledgeDto>(),
            Array.Empty<string>(),
            "System",
            "es",
            ActiveLlmMode: "LOCAL_LLM");
        var plan = CopilotOrchestrator.BuildPlan(ctx.UserPrompt, null, ctx.ScreenKey);

        var first = await executor.ExecuteAsync(ctx, plan, "OPENAI_COMPATIBLE", null);
        first.WinningNodeName.Should().Be("TIER2_STRONG");
        first.Reply.ReplyText.Should().Be("Respuesta sólida del Tier 2.");
        first.AttemptTrail.Should().Contain(t => t.StartsWith("TIER1_FAST:FAIL"));

        calls.Clear();
        var second = await executor.ExecuteAsync(ctx, plan, "OPENAI_COMPATIBLE", null);
        second.WinningNodeName.Should().Be("TIER2_STRONG");
        second.AttemptTrail.Should().Contain("TIER1_FAST:CIRCUIT_OPEN");
        calls.Should().Equal("strong-ok"); // Tier 1 skipped immediately!
    }

    [Fact]
    public void Reranker_RejectsGenericPolicyWords_ForOutOfDomainSatelliteQuery()
    {
        var activeRule = new List<RagChunkHitDto>
        {
            BuildHit(20, 0, "Fleet.TripLogisticsBrowser", "BUSINESS_RULE",
                "Política interna de evidencia de entrega para cerrar viaje", 0.35, 0.08)
        };

        var result = RagContextualReranker.RerankAndEvaluate(
            activeRule,
            "¿Cuál es la política interna para importar satélites espaciales orbitales?",
            "Fleet.TripLogisticsBrowser",
            companyId: 1,
            maxResults: 5,
            enableAbstentionGate: true);

        result.IsGrounded.Should().BeFalse();
        result.Hits.Should().BeEmpty();
    }

    [Fact]
    public async Task OpenAiProvider_LocalizesPrompt_StripsConflictsAndUiTags_AndPrefetchesLiveRecords()
    {
        var captured = new List<string>();
        var handler = new CaptureHandler((req, ct) =>
        {
            captured.Add(req.Content!.ReadAsStringAsync(ct).GetAwaiter().GetResult());
            return Task.FromResult(new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new System.Net.Http.StringContent(
                    "{\"choices\":[{\"finish_reason\":\"stop\",\"message\":{\"content\":\"Aquí tienes la unidad T-101.\"}}]}",
                    System.Text.Encoding.UTF8, "application/json")
            });
        });

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Copilot:LocalEndpointUrl"] = "http://localhost:11434/v1/chat/completions",
                ["Copilot:LocalModelName"] = "qwen2.5:3b"
            })
            .Build();

        var provider = new OpenAiCompatibleCopilotProvider(
            new System.Net.Http.HttpClient(handler),
            config,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<OpenAiCompatibleCopilotProvider>.Instance,
            operationalLookup: new StubUnitsLookup());

        // 1. Policy query in Spanish: strips "in English.", strips [[UI_FOCUS]], hides Live Metrics, localizes headers
        var policyCtx = new CopilotPromptContext(
            1, 11, "qa.tester", "Fleet.TripLogisticsBrowser", "Bitácoras Logísticas",
            "¿Qué regla aplica para cerrar un viaje?",
            Array.Empty<ScreenFieldIssueDto>(),
            new[] { "Bitácoras: Ver" },
            Array.Empty<ScreenKnowledgeDto>(),
            Array.Empty<string>(),
            "Guide the user accurately in English.",
            "es",
            LiveOperationalMetrics: new[] { new CopilotOperationalMetricDto("Viajes activos", "Active trips", "9") },
            RagHits: new[] { BuildHit(1, 0, "Fleet.TripLogisticsBrowser", "BUSINESS_RULE", "Evidencia obligatoria [[UI_FOCUS:Fleet.TripLogisticsBrowser::x|Enfocar]]", 0.8, 0.4) },
            ActiveLlmMode: "LOCAL_LLM");

        var policyReply = await provider.GenerateResponseAsync(policyCtx);
        policyReply.IsAvailable.Should().BeTrue();
        captured[0].Should().NotContain("in English.");
        captured[0].Should().NotContain("[[UI_FOCUS:");
        captured[0].Should().NotContain("Datos en vivo:");
        captured[0].Should().Contain("Pantalla: Bit");
        captured[0].Should().Contain("Fuentes verificadas:");

        // 2. LiveDataQuery: Retrieve-First prefetches records directly and skips brittle tool_calls schema
        var liveCtx = policyCtx with
        {
            UserPrompt = "Muéstrame la lista de unidades registradas",
            AllowRecordLevelLookup = true
        };
        var liveReply = await provider.GenerateResponseAsync(liveCtx);
        liveReply.IsAvailable.Should().BeTrue();
        captured[1].Should().Contain("Registros operativos verificados");
        captured[1].Should().Contain("T-101");
        captured[1].Should().NotContain("\"tools\":");
    }

    private sealed class CaptureHandler(
        Func<System.Net.Http.HttpRequestMessage, CancellationToken, Task<System.Net.Http.HttpResponseMessage>> fn)
        : System.Net.Http.HttpMessageHandler
    {
        protected override Task<System.Net.Http.HttpResponseMessage> SendAsync(
            System.Net.Http.HttpRequestMessage request, CancellationToken cancellationToken) => fn(request, cancellationToken);
    }

    private sealed class StubUnitsLookup : Vortex.Application.Features.ScreenControl.IOperationalRecordLookupService
    {
        public Task<Vortex.Common.Results.Result<Vortex.Application.Features.ScreenControl.OperationalRecordLookupResultDto>> QueryRecordsAsync(
            int userId, int companyId, bool isSuperAdmin, IReadOnlyCollection<string> roles,
            Vortex.Application.Features.ScreenControl.OperationalRecordLookupRequest request,
            CancellationToken ct = default, bool recordAuditAndQuota = true)
        {
            var rows = new List<Vortex.Application.Features.ScreenControl.OperationalRecordItemDto>
            {
                new("units", "T-101", "Kenworth T680", "DISPONIBLE", new Dictionary<string, string?>())
            };
            return Task.FromResult(Vortex.Common.Results.Result<Vortex.Application.Features.ScreenControl.OperationalRecordLookupResultDto>.Success(
                new Vortex.Application.Features.ScreenControl.OperationalRecordLookupResultDto("units", "Fleet.UnitBrowser", "INTERNAL", 1, 0, rows)));
        }
    }

    private static RagChunkHitDto BuildHit(
        int id,
        int companyId,
        string screenKey,
        string sourceType,
        string content,
        double vecScore,
        double lexScore,
        string? uiHint = null) =>
        new(
            ChunkId: id,
            CompanyId: companyId,
            ScreenKey: screenKey,
            SourceType: sourceType,
            SourceKey: $"KEY_{id}",
            SensitivityLevel: "PUBLIC",
            TitleEs: content,
            TitleEn: content,
            ContentEs: content,
            ContentEn: content,
            CitationLabel: content,
            UiActionHint: uiHint,
            Score: vecScore,
            VectorScore: vecScore,
            LexicalScore: lexScore,
            WasPiiRedacted: false,
            UiActionHintEn: uiHint);

    private sealed class FakeProvider(string key, Func<CopilotPromptContext, CopilotProviderReply> respond) : ICopilotAiProvider
    {
        public string ProviderKey => key;
        public Task<CopilotProviderReply> GenerateResponseAsync(CopilotPromptContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult(respond(context));
    }
}
