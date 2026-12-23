using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;

namespace Vortex.Tests.SupportCopilot.IdealBehavior;

public sealed class IdealCopilotLlmMultiTurnAndFeedbackTests
{
    [Fact]
    public async Task DefaultFlagsAndTenantCopilotSettings_UseLocalLlmAndQwen25_3b()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 101;
        db.Companies.Add(new Company(tenantId, "Vortex Logística S.A.", "Vortex Logística", "VLO200101AA1", "VLO-101"));
        await db.SaveChangesAsync();

        var seeder = new DataSeederService(db, NullLogger<DataSeederService>.Instance, IdealBehaviorTestHarness.BuildConfig());
        await seeder.SeedCoreAsync();

        var (control, _, _, copilot, _) = IdealBehaviorTestHarness.BuildStack(db);

        var flags = await control.GetEffectiveFlagsAsync(tenantId);
        flags.IsSuccess.Should().BeTrue();
        flags.Value.LlmMode.Should().Be("LOCAL_LLM");
        flags.Value.AllowRecordLevelLookup.Should().BeTrue();

        var settingsRes = await copilot.GetTenantCopilotSettingsAsync(tenantId);
        settingsRes.IsSuccess.Should().BeTrue();
        settingsRes.Value.ActiveProvider.Should().Be("OPENAI_COMPATIBLE");
        settingsRes.Value.ModelName.Should().Be("qwen2.5:3b");
        settingsRes.Value.EndpointUrl.Should().Be(IdealBehaviorTestHarness.OllamaChatUrl);
    }

    [Fact]
    public async Task RealOllamaQwen25_3b_SynthesizesGroundedEsAndEnRepliesWithinInteractiveLatency()
    {
        bool available = await IdealBehaviorTestHarness.IsOllamaModelAvailableAsync("qwen2.5:3b");
        available.Should().BeTrue("local Ollama qwen2.5:3b model must be reachable for real LLM verification");

        var config = IdealBehaviorTestHarness.BuildConfig(new Dictionary<string, string?>
        {
            ["Copilot:LocalEndpointUrl"] = IdealBehaviorTestHarness.OllamaChatUrl,
            ["Copilot:LocalModelName"] = "qwen2.5:3b",
            ["Copilot:TimeoutSeconds"] = "15"
        });

        var pii = new PiiRedactionGuard();
        var provider = new OpenAiCompatibleCopilotProvider(
            new HttpClient(),
            config,
            NullLogger<OpenAiCompatibleCopilotProvider>.Instance,
            pii);

        var hits = new List<RagChunkHitDto>
        {
            new(1, 0, "Billing.CfdiInvoiceBrowser", RagSourceTypes.BusinessRule, "SAT_CFDI_40_MATCH",
                ScreenSensitivityLevels.Pii,
                "Coincidencia RFC y Código Postal SAT", "SAT RFC & Postal Code Match",
                "En CFDI 4.0 el RFC receptor, régimen fiscal y código postal de 5 dígitos deben coincidir con la constancia SAT.",
                "CFDI 4.0 requires exact match of customer RFC, tax regime, and 5-digit postal code from the SAT tax certificate.",
                "Regla SAT · SAT_CFDI_40_MATCH", null, 0.032, 0.85, 0.90, false, null)
        };

        foreach (string lang in new[] { "es", "en" })
        {
            string prompt = lang == "es"
                ? "¿Por qué falla el timbrado CFDI 4.0 por código postal?"
                : "Why does CFDI 4.0 stamping fail because of postal code?";

            var ctx = new CopilotPromptContext(
                CompanyId: 101,
                UserId: 10,
                Username: "billing.spec",
                ScreenKey: "Billing.CfdiInvoiceBrowser",
                ScreenTitle: lang == "es" ? "Facturas de Flete" : "Freight Invoices",
                UserPrompt: prompt,
                ActiveScreenErrors: Array.Empty<ScreenFieldIssueDto>(),
                ActiveUserPermissions: new[] { "View", "Execute" },
                MatchingKnowledgeEntries: Array.Empty<ScreenKnowledgeDto>(),
                TenantBusinessRules: Array.Empty<string>(),
                SystemPromptTemplate: "You are the Vortex ERP operational assistant.",
                Language: lang,
                RagHits: hits,
                ActiveLlmMode: "LOCAL_LLM",
                ConfiguredModelName: "qwen2.5:3b",
                ConfiguredEndpointUrl: IdealBehaviorTestHarness.OllamaChatUrl,
                ConfiguredProviderKey: "OPENAI_COMPATIBLE");

            var sw = Stopwatch.StartNew();
            var reply = await provider.GenerateResponseAsync(ctx);
            sw.Stop();

            reply.IsAvailable.Should().BeTrue();
            reply.ReplyText.Should().NotBeNullOrWhiteSpace();
            sw.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(15));
            reply.ReplyText.Should().NotContain("RAG");
            reply.ReplyText.Should().NotMatchRegex(@"(?i)\bfase\s+\d+");
            reply.ReplyText.ToLowerInvariant().Should().ContainAny("cfdi", "rfc", "postal", "sat", "código");
        }
    }

    [Fact]
    public async Task MultiProviderRouting_SupportsCloudHybridAzureOllamaLocalRuleAndGracefulFallback()
    {
        var handler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, body, _) =>
        {
            if (body.Contains("TRIGGER_500", StringComparison.Ordinal))
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
            }
            return Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(
                HttpStatusCode.OK,
                new { choices = new[] { new { message = new { content = "Grounded multi-provider answer." } } } }));
        });

        var config = IdealBehaviorTestHarness.BuildConfig(new Dictionary<string, string?>
        {
            ["Copilot:EndpointUrl"] = "https://cloud.vortex-llm.local/v1/chat/completions",
            ["Copilot:ApiKey"] = "test-cloud-key-placeholder",
            ["Copilot:ModelName"] = "gpt-4o-mini",
            ["Copilot:LocalEndpointUrl"] = IdealBehaviorTestHarness.OllamaChatUrl,
            ["Copilot:LocalModelName"] = "qwen2.5:3b"
        });

        var pii = new PiiRedactionGuard();
        var openAi = new OpenAiCompatibleCopilotProvider(
            new HttpClient(handler), config, NullLogger<OpenAiCompatibleCopilotProvider>.Instance, pii);

        // 1. CLOUD_HYBRID: sends Bearer token and redacts PII in prompt before sending
        var cloudCtx = new CopilotPromptContext(
            101, 10, "tester", "Fleet.UnitBrowser", "Units",
            "Revisa correo user@company.com y teléfono 55-1234-5678",
            Array.Empty<ScreenFieldIssueDto>(), Array.Empty<string>(),
            Array.Empty<ScreenKnowledgeDto>(), Array.Empty<string>(),
            "System prompt", "es", ActiveLlmMode: "CLOUD_HYBRID");

        var cloudReply = await openAi.GenerateResponseAsync(cloudCtx);
        cloudReply.IsAvailable.Should().BeTrue();
        handler.Requests.Last().Uri!.ToString().Should().Be("https://cloud.vortex-llm.local/v1/chat/completions");
        handler.Requests.Last().Headers["Authorization"].Should().Be("Bearer test-cloud-key-placeholder");
        handler.Requests.Last().Body.Should().NotContain("user@company.com");
        handler.Requests.Last().Body.Should().Contain("[CORREO_REDACTADO]");
        handler.Requests.Last().Body.Should().Contain("[TELEFONO_REDACTADO]");

        // 2. AZURE_OPENAI: uses api-key header instead of Bearer
        var azureCtx = cloudCtx with
        {
            ActiveLlmMode = "CLOUD_HYBRID",
            ConfiguredProviderKey = "AZURE_OPENAI",
            ConfiguredEndpointUrl = "https://vortex-test.openai.azure.com/openai/deployments/gpt4/chat/completions?api-version=2024-06-01",
            ConfiguredModelName = "gpt-4o-mini"
        };
        var azureReply = await openAi.GenerateResponseAsync(azureCtx);
        azureReply.IsAvailable.Should().BeTrue();
        handler.Requests.Last().Headers.Should().ContainKey("api-key");
        handler.Requests.Last().Headers.Should().NotContainKey("Authorization");

        // 3. OLLAMA_LOCAL: routes to local Ollama endpoint with qwen2.5:3b
        var ollamaCtx = cloudCtx with
        {
            ActiveLlmMode = "LOCAL_LLM",
            ConfiguredProviderKey = "OLLAMA_LOCAL",
            ConfiguredEndpointUrl = null,
            ConfiguredModelName = "vortex-rule-copilot-v1"
        };
        var ollamaReply = await openAi.GenerateResponseAsync(ollamaCtx);
        ollamaReply.IsAvailable.Should().BeTrue();
        handler.Requests.Last().Uri!.ToString().Should().Be(IdealBehaviorTestHarness.OllamaChatUrl);
        using (var doc = JsonDocument.Parse(handler.Requests.Last().Body))
        {
            doc.RootElement.GetProperty("model").GetString().Should().Be("qwen2.5:3b");
        }

        // 4. Service orchestration: LOCAL_RULE_ONLY uses LOCAL_RULE_ENGINE, and HTTP 500 falls back to LOCAL_RULE_ENGINE
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 101;
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, 10, "op", "FLEET_MANAGER", new[] { 121 });
        db.TenantFeatureFlags.Add(new TenantFeatureFlag
        {
            CompanyId = tenantId, FlagKey = "Copilot.LlmMode", IsEnabled = true, FlagValue = "LOCAL_LLM", Category = "COPILOT"
        });
        db.TenantCopilotSettings.Add(new TenantCopilotSettings
        {
            CompanyId = tenantId, ActiveProvider = "OPENAI_COMPATIBLE", ModelName = "qwen2.5:3b",
            EndpointUrl = IdealBehaviorTestHarness.OllamaChatUrl, ConfidenceThreshold = 0.70m, IsActive = true
        });
        await db.SaveChangesAsync();

        var (_, _, _, copilot, _) = IdealBehaviorTestHarness.BuildStack(
            db,
            aiProviders: new ICopilotAiProvider[] { new RuleAwareDiagnosticAiProvider(), openAi },
            configuration: config);

        var sessionRes = await copilot.CreateSessionAsync(tenantId, 10, "op", "Op User",
            new CreateSupportSessionRequestDto("Fleet.UnitBrowser", "Units", "Error 500", "TRIGGER_500 fallback test", null, "es"));
        sessionRes.IsSuccess.Should().BeTrue();
        sessionRes.Value.Messages.Should().Contain(m => m.SenderType == "AI_COPILOT" && m.AiProviderName == "LOCAL_RULE_ENGINE");
    }

    [Fact]
    public async Task MultiTurnConversationHistory_AndQueryRewriter_ResolveAnaphoricFollowUps()
    {
        var history = new List<CopilotConversationTurnDto>
        {
            new("user", "¿Cómo doy de alta una unidad tractocamión con VIN y placas?"),
            new("assistant", "Captura número económico, placas y VIN de 17 caracteres.")
        };

        string rewrittenEs = CopilotQueryRewriter.RewriteForRetrieval(
            "¿Y cuáles son sus campos obligatorios?", history, "Fleet.UnitBrowser", "Tractocamiones");
        rewrittenEs.Should().Contain("tractocamion");
        rewrittenEs.Should().Contain("vin");

        var historyEn = new List<CopilotConversationTurnDto>
        {
            new("user", "How do I stamp a CFDI freight invoice with Carta Porte?"),
            new("assistant", "Verify recipient RFC, tax regime, and postal code.")
        };
        string rewrittenEn = CopilotQueryRewriter.RewriteForRetrieval(
            "What about its validation rules?", historyEn, "Billing.CfdiInvoiceBrowser", "Freight Invoices");
        rewrittenEn.Should().Contain("cfdi");
        rewrittenEn.Should().Contain("carta");

        // End-to-end multi-turn history forwarded to OpenAiCompatibleCopilotProvider
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 105;
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, 15, "dispatch", "FLEET_MANAGER", new[] { 121 });

        var handler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, _, _) =>
            Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(
                HttpStatusCode.OK,
                new { choices = new[] { new { message = new { content = "El VIN de 17 caracteres y las placas son obligatorios." } } } })));

        var openAi = new OpenAiCompatibleCopilotProvider(
            new HttpClient(handler),
            IdealBehaviorTestHarness.BuildConfig(),
            NullLogger<OpenAiCompatibleCopilotProvider>.Instance);

        var (_, _, _, copilot, _) = IdealBehaviorTestHarness.BuildStack(
            db,
            aiProviders: new ICopilotAiProvider[] { new RuleAwareDiagnosticAiProvider(), openAi });

        var created = await copilot.CreateSessionAsync(tenantId, 15, "dispatch", "Dispatch User",
            new CreateSupportSessionRequestDto("Fleet.UnitBrowser", "Tractocamiones", "Alta unidad", "¿Cómo registro un tractocamión?", null, "es"));
        created.IsSuccess.Should().BeTrue();

        var followUp = await copilot.SendUserMessageAsync(tenantId, 15, "dispatch", "Dispatch User",
            new SendSupportMessageRequestDto(created.Value.Id, "¿Y cuáles son sus campos obligatorios?", "Fleet.UnitBrowser", null, "es"));
        followUp.IsSuccess.Should().BeTrue();

        handler.Requests.Should().HaveCount(2);
        using var secondReq = JsonDocument.Parse(handler.Requests[1].Body);
        var rolesInPayload = secondReq.RootElement.GetProperty("messages").EnumerateArray()
            .Select(m => m.GetProperty("role").GetString())
            .ToList();
        rolesInPayload.Should().ContainInOrder("system", "user", "assistant", "user");
    }

    [Fact]
    public async Task FeedbackLoop_CorrectedOfficialAnswer_TriggersReindex_StoresBilingual_AndPreservesMultipleCorrections()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 109;
        const int userId = 20;
        const int execId = 99;
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, userId, "billing.user", "BILLING_SPECIALIST", new[] { 311 });

        db.MenuNavigationNodes.Add(new MenuNavigationNode(
            311, "ITM_BILLING_INVOICES", 310, "CFDI Invoices", "Facturas CFDI", "FileText",
            "Billing.CfdiInvoiceBrowser", "/billing/invoices", 1, "Billing"));

        db.ScreenManifests.Add(new ScreenManifest
        {
            MenuNodeId = 311,
            ScreenKey = "Billing.CfdiInvoiceBrowser",
            ModuleCode = "BILLING",
            RoutePath = "/billing/invoices",
            TitleEs = "Facturas CFDI",
            TitleEn = "CFDI Invoices",
            PurposeEs = "Emisión CFDI 4.0",
            PurposeEn = "CFDI 4.0 invoicing",
            RequiredPermission = "BILLING_VIEW",
            MinSensitivityLevel = ScreenSensitivityLevels.Internal,
            IsActive = true
        });
        await db.SaveChangesAsync();

        var (_, rag, _, copilot, _) = IdealBehaviorTestHarness.BuildStack(db);
        await rag.ReindexAsync(tenantId, "SYSTEM");

        var session = await copilot.CreateSessionAsync(tenantId, userId, "billing.user", "Billing User",
            new CreateSupportSessionRequestDto("Billing.CfdiInvoiceBrowser", "Facturas CFDI", "Regimen fiscal", "¿Qué régimen fiscal aplica para carta porte?", null, "es"));
        session.IsSuccess.Should().BeTrue();
        int aiMsg1Id = session.Value.Messages.First(m => m.SenderType == "AI_COPILOT").Id;

        var turn2 = await copilot.SendUserMessageAsync(tenantId, userId, "billing.user", "Billing User",
            new SendSupportMessageRequestDto(session.Value.Id, "¿Y qué código postal usar para sucursales?", "Billing.CfdiInvoiceBrowser", null, "es"));
        turn2.IsSuccess.Should().BeTrue();
        int aiMsg2Id = turn2.Value.Id;

        // Audit #1 (Spanish answer) -> must trigger immediate ReindexAsync & bilingual distinct fields
        var audit1 = await copilot.SubmitCompanyLlmAuditAsync(tenantId, execId, new SubmitCompanyLlmAuditRequestDto(
            session.Value.Id,
            aiMsg1Id,
            LlmQualityRating: 3,
            EvaluationTag: "MISSING_CONTEXT",
            AuditNotes: "Aclarar clave de régimen 624",
            QuestionPattern: "Regimen fiscal coordinados carta porte",
            CorrectedOfficialAnswer: "Para autotransporte coordinado se debe capturar el régimen fiscal 624 en la factura CFDI 4.0."));
        audit1.IsSuccess.Should().BeTrue();

        var entriesAfterFirst = await db.ScreenKnowledgeEntries.Where(k => k.CompanyId == tenantId).ToListAsync();
        entriesAfterFirst.Should().HaveCount(1);
        entriesAfterFirst[0].OfficialGuidanceEs.Should().Contain("régimen fiscal 624");
        entriesAfterFirst[0].OfficialGuidanceEn.Should().NotBe(entriesAfterFirst[0].OfficialGuidanceEs);
        entriesAfterFirst[0].OfficialGuidanceEn.Should().Contain("Verified company policy");

        // Immediately searchable without manual reindex call
        var search1 = await rag.SearchAsync(userId, tenantId, new RagSearchRequest("régimen fiscal 624 coordinado"), false, new[] { "BILLING_SPECIALIST" });
        search1.IsSuccess.Should().BeTrue();
        search1.Value.Hits.Should().Contain(h => h.SourceType == RagSourceTypes.AuditedKnowledge && h.ContentEs.Contains("624"));

        // Audit #2 on SAME (CompanyId, ScreenKey) for a different message -> must NOT overwrite entry #1
        var audit2 = await copilot.SubmitCompanyLlmAuditAsync(tenantId, execId, new SubmitCompanyLlmAuditRequestDto(
            session.Value.Id,
            aiMsg2Id,
            LlmQualityRating: 4,
            EvaluationTag: "MISSING_CONTEXT",
            AuditNotes: "Aclarar código postal de expedición",
            QuestionPattern: "Codigo postal expedicion sucursal",
            CorrectedOfficialAnswer: null,
            CorrectedOfficialAnswerEs: "Use el código postal de la sucursal matriz 64000 como lugar de expedición.",
            CorrectedOfficialAnswerEn: "Use headquarters branch postal code 64000 as the CFDI place of issuance."));
        audit2.IsSuccess.Should().BeTrue();

        var entriesAfterSecond = await db.ScreenKnowledgeEntries
            .Where(k => k.CompanyId == tenantId && k.ScreenKey == "Billing.CfdiInvoiceBrowser")
            .OrderBy(k => k.Id)
            .ToListAsync();

        entriesAfterSecond.Should().HaveCount(2);
        entriesAfterSecond[0].OfficialGuidanceEs.Should().Contain("624");
        entriesAfterSecond[1].OfficialGuidanceEs.Should().Contain("64000");
        entriesAfterSecond[1].OfficialGuidanceEn.Should().Contain("headquarters branch postal code 64000");

        var search2 = await rag.SearchAsync(userId, tenantId, new RagSearchRequest("headquarters branch postal code 64000"), false, new[] { "BILLING_SPECIALIST" });
        search2.IsSuccess.Should().BeTrue();
        search2.Value.Hits.Should().Contain(h => h.SourceType == RagSourceTypes.AuditedKnowledge && h.ContentEn.Contains("64000"));

        var knowledgeRes = await copilot.GetScreenKnowledgeAsync(tenantId, "Billing.CfdiInvoiceBrowser");
        knowledgeRes.IsSuccess.Should().BeTrue();
        knowledgeRes.Value.Should().HaveCount(2);
        knowledgeRes.Value.Should().OnlyContain(k => !string.IsNullOrWhiteSpace(k.OfficialGuidanceEs));
        knowledgeRes.Value.Should().Contain(k => k.OfficialGuidanceEs!.Contains("624"));
        knowledgeRes.Value.Should().Contain(k => k.OfficialGuidanceEs!.Contains("64000"));
    }
}
