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
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Infrastructure.Services.SupportCopilot;
using Xunit;

namespace Vortex.Tests.SupportCopilot;

public class CopilotHardeningTests
{
    private const string PastedTripErrorEs =
        "Tengo este error[ERR-500] Error en Bitácoras y Monitoreo Logístico Error al registrar bitácora: La unidad motriz es obligatoria.; El operador titular es obligatorio.";

    [Fact]
    public void OutputGuard_BlocksInternalToolNameLeak_AndTriggersFallback()
    {
        var leaked = "Puedes usar la función vortex_query_operational_records para buscar unidades.";
        var result = CopilotOutputGuard.Evaluate(leaked, "stop", includeTechnicalReferences: false, isEnglish: false);

        result.IsSafe.Should().BeFalse();
        result.ShouldFallbackToRuleEngine.Should().BeTrue();
        result.ViolationReason.Should().Be("INTERNAL_TOOL_NAME_LEAK");
    }

    [Fact]
    public void OutputGuard_BlocksDatabaseJargonAndPseudoCommands_ForEndUsers()
    {
        var dbReply = "Revisa la tabla de unidades motrices y la tabla de empleados para asignar la unidad.";
        var result = CopilotOutputGuard.Evaluate(dbReply, "stop", includeTechnicalReferences: false, isEnglish: false);

        result.IsSafe.Should().BeFalse();
        result.ShouldFallbackToRuleEngine.Should().BeTrue();
        result.ViolationReason.Should().Be("DATABASE_OR_COMMAND_JARGON_LEAK");

        var fenceReply = "Ejecuta:\n```bash\ncurl /api/v1/units\n```";
        var fenceResult = CopilotOutputGuard.Evaluate(fenceReply, "stop", includeTechnicalReferences: false, isEnglish: false);

        fenceResult.IsSafe.Should().BeFalse();
        fenceResult.ShouldFallbackToRuleEngine.Should().BeTrue();
        fenceResult.ViolationReason.Should().Be("PSEUDO_COMMAND_CODE_FENCE_LEAK");
    }

    [Fact]
    public void OutputGuard_TrimsTruncatedCompletion_ToLastCompleteSentence()
    {
        var truncated = "Primero selecciona la unidad desde el catálogo. Después elige al operador titular. Por ejemplo, podrías usar el siguiente";
        var result = CopilotOutputGuard.Evaluate(truncated, "length", includeTechnicalReferences: false, isEnglish: false);

        result.IsSafe.Should().BeTrue();
        result.ShouldFallbackToRuleEngine.Should().BeFalse();
        result.SanitizedText.Should().Be("Primero selecciona la unidad desde el catálogo. Después elige al operador titular.");
    }

    [Fact]
    public void OutputGuard_RemovesTrailingIncompleteColonLine()
    {
        var colonEnded = "Verifica los campos obligatorios del viaje.\nPor ejemplo, podrías consultar unidades así:";
        var result = CopilotOutputGuard.Evaluate(colonEnded, "stop", includeTechnicalReferences: false, isEnglish: false);

        result.IsSafe.Should().BeTrue();
        result.SanitizedText.Should().Be("Verifica los campos obligatorios del viaje.");
    }

    [Fact]
    public void OutputGuard_StripsEchoedOperationalPolicyBracketTags_WithoutBreakingUiActions()
    {
        var echoed = "[Operational Policy] Debes validar la licencia federal antes de despachar.\n[Política operativa] Revisa el odómetro.\n[[UI_GUIDE:GUIDE_ASSIGN|Abrir Guía]]";
        var result = CopilotOutputGuard.Evaluate(echoed, "stop", includeTechnicalReferences: false, isEnglish: false);

        result.IsSafe.Should().BeTrue();
        result.SanitizedText.Should().NotContain("[Operational Policy]");
        result.SanitizedText.Should().NotContain("[Política operativa]");
        result.SanitizedText.Should().Contain("Debes validar la licencia federal antes de despachar.");
        result.SanitizedText.Should().Contain("[[UI_GUIDE:GUIDE_ASSIGN|Abrir Guía]]");
    }

    [Fact]
    public void PastedErrorParser_ExtractsStructuredValidationIssues_FromTripLogError()
    {
        CopilotPastedErrorParser.IsPastedValidationErrorPrompt(PastedTripErrorEs).Should().BeTrue();

        var issues = CopilotPastedErrorParser.Parse(PastedTripErrorEs, "es");
        issues.Should().HaveCount(2);
        issues[0].ErrorCode.Should().Be("VAL-400");
        issues[0].RuleType.Should().Be("REQUIRED");
        issues[0].FieldLabel.Should().Be("Unidad motriz");
        issues[0].RemediationHint.Should().Contain("selector del catálogo");
        issues[1].FieldLabel.Should().Be("Operador titular");
        issues[1].RemediationHint.Should().Contain("selector del catálogo");
    }

    [Fact]
    public void ToolAndPermissionGating_DisablesToolsAndPermissions_OnErrorAndHowToPrompts()
    {
        var errorCtx = BuildContext(PastedTripErrorEs);
        CopilotPastedErrorParser.ShouldAttachOperationalTools(errorCtx).Should().BeFalse();
        CopilotPastedErrorParser.ShouldIncludePermissionsInLlmPrompt(errorCtx).Should().BeFalse();

        var lookupCtx = BuildContext("Muéstrame los últimos folios de órdenes de trabajo");
        CopilotPastedErrorParser.ShouldAttachOperationalTools(lookupCtx).Should().BeTrue();
        CopilotPastedErrorParser.ShouldIncludePermissionsInLlmPrompt(lookupCtx).Should().BeFalse();

        var permCtx = BuildContext("¿Qué permisos activos tengo?");
        CopilotPastedErrorParser.ShouldAttachOperationalTools(permCtx).Should().BeFalse();
        CopilotPastedErrorParser.ShouldIncludePermissionsInLlmPrompt(permCtx).Should().BeTrue();
    }

    [Fact]
    public async Task RuleAwareProvider_AnswersPastedValidationError_WithoutServerOutageOrJargon()
    {
        var parsedIssues = CopilotPastedErrorParser.Parse(PastedTripErrorEs, "es");
        var context = BuildContext(PastedTripErrorEs, parsedIssues);
        var provider = new RuleAwareDiagnosticAiProvider();

        var reply = await provider.GenerateResponseAsync(context);

        reply.IsAvailable.Should().BeTrue();
        reply.MatchedRuleOrTopicCode.Should().Be("SCREEN_VALIDATION_REQUIRED");
        reply.ReplyText.Should().Contain("validación de formulario");
        reply.ReplyText.Should().Contain("Unidad motriz");
        reply.ReplyText.Should().Contain("Operador titular");
        reply.ReplyText.Should().NotContain("vortex_query_operational_records");
        reply.ReplyText.Should().NotContain("tabla de");
        reply.ReplyText.Should().NotContain("Resumen operativo en vivo");
    }

    [Fact]
    public async Task OpenAiProvider_OmitsToolNameFromPrompt_GatesTools_AndFallsBackOnLeak()
    {
        string? capturedPayload = null;
        var handler = new StubHttpMessageHandler((req, ct) =>
        {
            capturedPayload = req.Content!.ReadAsStringAsync(ct).GetAwaiter().GetResult();
            var responseBody = JsonSerializer.Serialize(new
            {
                choices = new[]
                {
                    new
                    {
                        finish_reason = "stop",
                        message = new
                        {
                            role = "assistant",
                            content = "Usa vortex_query_operational_records para buscar unidades."
                        }
                    }
                }
            });
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            });
        });

        var httpClient = new HttpClient(handler);
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Copilot:LocalEndpointUrl"] = "http://localhost:11434/v1/chat/completions",
                ["Copilot:LocalModelName"] = "qwen2.5:3b"
            })
            .Build();

        var provider = new OpenAiCompatibleCopilotProvider(
            httpClient,
            config,
            NullLogger<OpenAiCompatibleCopilotProvider>.Instance,
            operationalLookup: new DummyOperationalLookup());

        var context = BuildContext(PastedTripErrorEs) with
        {
            ActiveLlmMode = "LOCAL_LLM",
            ConfiguredProviderKey = "OLLAMA_LOCAL",
            AllowRecordLevelLookup = true
        };

        var reply = await provider.GenerateResponseAsync(context);

        capturedPayload.Should().NotBeNull();
        capturedPayload.Should().NotContain("vortex_query_operational_records");
        capturedPayload.Should().NotContain("\"tools\":");
        capturedPayload.Should().NotContain("Granted User Permissions");
        capturedPayload.Should().Contain("\"max_tokens\":640");

        // Output guardrail must reject the leaked tool name so orchestrator falls back to LOCAL_RULE_ENGINE
        reply.IsAvailable.Should().BeFalse();
        reply.EscalationReason.Should().Contain("INTERNAL_TOOL_NAME_LEAK");
    }

    private static CopilotPromptContext BuildContext(
        string prompt,
        IReadOnlyList<ScreenFieldIssueDto>? issues = null) =>
        new(
            CompanyId: 1,
            UserId: 11,
            Username: "qa.tester",
            ScreenKey: "Fleet.TripLogisticsBrowser",
            ScreenTitle: "Bitácoras Logísticas & Monitoreo de Tráfico",
            UserPrompt: prompt,
            ActiveScreenErrors: issues ?? Array.Empty<ScreenFieldIssueDto>(),
            ActiveUserPermissions: new[] { "Bitácoras Logísticas: Ver, Crear, Editar" },
            MatchingKnowledgeEntries: Array.Empty<ScreenKnowledgeDto>(),
            TenantBusinessRules: Array.Empty<string>(),
            SystemPromptTemplate: "Eres un asistente de soporte empresarial.",
            Language: "es",
            AllowRecordLevelLookup: true);

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            handler(request, cancellationToken);
    }

    private sealed class DummyOperationalLookup : IOperationalRecordLookupService
    {
        public Task<Vortex.Common.Results.Result<OperationalRecordLookupResultDto>> QueryRecordsAsync(
            int userId,
            int companyId,
            bool isSuperAdmin,
            IReadOnlyCollection<string> roles,
            OperationalRecordLookupRequest request,
            CancellationToken ct = default,
            bool recordAuditAndQuota = true) =>
            Task.FromResult(Vortex.Common.Results.Result<OperationalRecordLookupResultDto>.Failure("Not used"));
    }
}
