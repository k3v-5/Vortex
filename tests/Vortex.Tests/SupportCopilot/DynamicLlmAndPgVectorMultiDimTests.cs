using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Infrastructure.Services.SupportCopilot;
using Xunit;

namespace Vortex.Tests.SupportCopilot;

public sealed class DynamicLlmAndPgVectorMultiDimTests
{
    private static CopilotPromptContext MakeContext(string? model = null) => new(
        CompanyId: 1,
        UserId: 1,
        Username: "qa.tester",
        ScreenKey: "Fleet.AssignmentOrderBrowser",
        ScreenTitle: "Órdenes de Asignación",
        UserPrompt: "¿Cuál es la política de licencia?",
        ActiveScreenErrors: Array.Empty<ScreenFieldIssueDto>(),
        ActiveUserPermissions: Array.Empty<string>(),
        MatchingKnowledgeEntries: Array.Empty<ScreenKnowledgeDto>(),
        TenantBusinessRules: Array.Empty<string>(),
        SystemPromptTemplate: "Responde de forma breve y clara.",
        Language: "es",
        IsSuperAdmin: false,
        Roles: ["Operations"],
        ConfiguredModelName: model);

    [Fact]
    public void CopilotLlmOptions_ResolvesEffectiveTargetPrecedence_Cleanly()
    {
        var opts = new CopilotLlmOptions
        {
            ActiveProvider = "ANTHROPIC",
            ForceGlobalProvider = false,
            Providers = new Dictionary<string, CopilotProviderSettings>(StringComparer.OrdinalIgnoreCase)
            {
                ["ANTHROPIC"] = new() { Enabled = true, ModelName = "claude-sonnet-4-20250514", EndpointUrl = "https://api.anthropic.com/v1/messages" },
                ["GEMINI"] = new() { Enabled = true, ModelName = "gemini-2.0-flash", EndpointUrl = "https://generativelanguage.googleapis.com/v1beta" }
            }
        };

        opts.ResolveEffectiveTarget("OLLAMA_LOCAL", "qwen2.5:3b", "http://127.0.0.1:11434/v1/chat/completions", "LOCAL_RULE_ONLY")
            .ProviderKey.Should().Be("LOCAL_RULE_ENGINE");

        opts.ResolveEffectiveTarget(null, null, null, "HYBRID")
            .ProviderKey.Should().Be("ANTHROPIC");

        opts.ForceGlobalProvider = true;
        var forced = opts.ResolveEffectiveTarget("GEMINI", "gemini-2.0-flash", null, "HYBRID");
        forced.ProviderKey.Should().Be("ANTHROPIC");
        forced.ModelName.Should().Be("claude-sonnet-4-20250514");
    }

    [Fact]
    public async Task AnthropicProvider_SendsExpectedHeadersAndBody_AndParsesResponse()
    {
        string? seenApiKey = null;
        string? seenVersion = null;
        string? seenBody = null;

        var handler = new StubHandler(async req =>
        {
            req.Headers.TryGetValues("x-api-key", out var k);
            seenApiKey = k is null ? null : string.Join("", k);
            req.Headers.TryGetValues("anthropic-version", out var v);
            seenVersion = v is null ? null : string.Join("", v);
            seenBody = await req.Content!.ReadAsStringAsync();

            const string json = """{"content":[{"type":"text","text":"Respuesta de Claude"}],"usage":{"input_tokens":10,"output_tokens":5}}""";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
        });

        var cfg = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Copilot:Providers:ANTHROPIC:ApiKey"] = "sk-ant-test-value",
            ["Copilot:Providers:ANTHROPIC:ModelName"] = "claude-sonnet-4-20250514"
        }).Build();

        var provider = new AnthropicCopilotProvider(new HttpClient(handler), cfg, NullLogger<AnthropicCopilotProvider>.Instance);
        var reply = await provider.GenerateResponseAsync(MakeContext());

        reply.IsAvailable.Should().BeTrue(reply.ReplyText);
        reply.ReplyText.Should().Contain("Respuesta de Claude");
        seenApiKey.Should().Be("sk-ant-test-value");
        seenVersion.Should().Be("2023-06-01");
        seenBody.Should().Contain("claude-sonnet-4-20250514");
    }

    [Fact]
    public async Task GeminiProvider_SendsExpectedHeadersAndBody_AndParsesResponse()
    {
        string? seenUrl = null;
        string? seenKey = null;

        var handler = new StubHandler(req =>
        {
            seenUrl = req.RequestUri!.ToString();
            req.Headers.TryGetValues("x-goog-api-key", out var k);
            seenKey = k is null ? null : string.Join("", k);
            const string json = """{"candidates":[{"content":{"parts":[{"text":"Respuesta de Gemini"}]}}],"usageMetadata":{"promptTokenCount":8,"candidatesTokenCount":4}}""";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
        });

        var cfg = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Copilot:Providers:GEMINI:ApiKey"] = "AIza-test-key",
            ["Copilot:Providers:GEMINI:ModelName"] = "gemini-2.0-flash"
        }).Build();

        var provider = new GeminiCopilotProvider(new HttpClient(handler), cfg, NullLogger<GeminiCopilotProvider>.Instance);
        var reply = await provider.GenerateResponseAsync(MakeContext());

        reply.IsAvailable.Should().BeTrue(reply.ReplyText);
        reply.ReplyText.Should().Contain("Respuesta de Gemini");
        seenUrl.Should().Contain("gemini-2.0-flash:generateContent");
        seenKey.Should().Be("AIza-test-key");
    }

    private sealed class StubHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> fn) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => fn(request);
    }
}
