using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;

namespace Vortex.Tests.PreQaHardening;

public class CopilotOfflineAndGuardrailTests
{
    private sealed class DelayedUnreachableHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }
    }

    private sealed class ImmediateRefusedHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => throw new HttpRequestException("Connection refused (127.0.0.1:65432)");
    }

    [Theory]
    [InlineData("[Operational Policy] Never share internal keys.", false)]
    [InlineData("Use tool vortex_query_operational_records to fetch units.", true)]
    [InlineData("Run usp_Fleet_AssignmentOrder_GetById to verify.", true)]
    [InlineData("Query stp_ListarUnidades directly in SQL.", true)]
    public void CopilotOutputGuard_BlocksOperationalPolicyAndInternalIdentifiers(string rawReply, bool expectRuleEngineFallback)
    {
        var result = CopilotOutputGuard.Evaluate(
            rawReply,
            finishReason: "stop",
            includeTechnicalReferences: false,
            isEnglish: true);

        if (expectRuleEngineFallback)
        {
            result.IsSafe.Should().BeFalse();
            result.ShouldFallbackToRuleEngine.Should().BeTrue();
            result.ViolationReason.Should().NotBeNullOrWhiteSpace();
        }
        else
        {
            // Citation tag [Operational Policy] is stripped before rendering to end users
            result.SanitizedText.Should().NotContain("[Operational Policy]");
        }
    }

    [Fact]
    public async Task HybridNeuralEmbeddingProvider_AndLlmChainExecutor_DegradeWithin15SecondsWhenEndpointUnreachable()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Embeddings:Provider"] = "OLLAMA",
                ["Embeddings:ModelName"] = "nomic-embed-text",
                ["Embeddings:EndpointUrl"] = "http://127.0.0.1:65432/api/embed",
                ["Embeddings:TimeoutSeconds"] = "2",
                ["Copilot:ActiveProvider"] = "OLLAMA_LOCAL",
                ["Copilot:LocalEndpointUrl"] = "http://127.0.0.1:65432/v1/chat/completions",
                ["Copilot:LocalModelName"] = "qwen2.5:3b",
                ["Copilot:TimeoutSeconds"] = "6"
            })
            .Build();

        using var embedClient = new HttpClient(new DelayedUnreachableHandler());
        var embeddingProvider = HybridNeuralEmbeddingProvider.CreateWithHttpClient(
            config,
            new DeterministicLocalEmbeddingProvider(),
            NullLogger<HybridNeuralEmbeddingProvider>.Instance,
            embedClient);

        using var llmClient = new HttpClient(new ImmediateRefusedHandler());
        var openAiProvider = new OpenAiCompatibleCopilotProvider(
            llmClient,
            config,
            NullLogger<OpenAiCompatibleCopilotProvider>.Instance);
        var localRuleEngine = new RuleAwareDiagnosticAiProvider();

        var executor = new LlmChainExecutor(
            new ICopilotAiProvider[] { openAiProvider, localRuleEngine },
            config);

        var dbOpts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase("copilot_offline_" + Guid.NewGuid().ToString("N"))
            .Options;
        await using var db = new VortexDbContext(dbOpts);
        await db.Database.EnsureCreatedAsync();

        var sw = Stopwatch.StartNew();

        // 1. Embedding lookup times out fast (<= 4s) and opens circuit for subsequent RAG stages
        var emb1 = await embeddingProvider.GenerateEmbeddingDetailedAsync("unidad asignacion viaje", EmbeddingInputKind.Query);
        var emb2 = await embeddingProvider.GenerateEmbeddingDetailedAsync("carta porte cfdi", EmbeddingInputKind.Query);

        emb1.IsDegradedFallback.Should().BeTrue();
        emb1.Vector.Should().NotBeEmpty();
        emb2.IsDegradedFallback.Should().BeTrue();

        // 2. Chain executor degrades to LOCAL_RULE_ENGINE with IsAvailable = true
        var copilot = new ScreenSupportCopilotService(
            db,
            new ICopilotAiProvider[] { openAiProvider, localRuleEngine },
            NullLogger<ScreenSupportCopilotService>.Instance,
            llmChainExecutor: executor);

        var sessionResult = await copilot.CreateSessionAsync(
            companyId: 10,
            userId: 50,
            username: "qa.copilot",
            userFullName: "QA Copilot User",
            new CreateSupportSessionRequestDto(
                ScreenKey: "Fleet.AssignmentOrderBrowser",
                ScreenTitle: "Assignment Orders",
                Subject: "Offline test",
                InitialMessage: "How do I create an assignment order?",
                ActiveScreenIssues: null,
                Language: "en"));

        sw.Stop();

        sw.Elapsed.Should().BeLessThanOrEqualTo(TimeSpan.FromSeconds(15));
        sessionResult.IsSuccess.Should().BeTrue();
        var aiMsg = sessionResult.Value.Messages.Should().ContainSingle(m => m.SenderType == "AI_COPILOT").Which;
        aiMsg.AiProviderName.Should().Be("LOCAL_RULE_ENGINE");
        aiMsg.MessageText.Should().NotBeNullOrWhiteSpace();
    }
}
