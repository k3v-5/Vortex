using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.Screens.Services;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class ScreenSupportCopilotService : IScreenSupportCopilotService
{
    private readonly VortexDbContext _context;
    private readonly IEnumerable<ICopilotAiProvider> _aiProviders;
    private readonly ILogger<ScreenSupportCopilotService> _logger;
    private readonly IScreenNameResolver _screenNameResolver;
    private readonly IScreenControlService? _screenControlService;
    private readonly IRagKnowledgeService? _ragKnowledgeService;
    private readonly IVisualGuideService? _visualGuideService;
    private readonly IPiiRedactionGuard? _piiGuard;
    private readonly ITenantCopilotQuotaService? _quotaService;
    private readonly LlmChainExecutor? _llmChainExecutor;
    private readonly IOptionsMonitor<CopilotLlmOptions>? _llmOptions;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public ScreenSupportCopilotService(
        VortexDbContext context,
        IEnumerable<ICopilotAiProvider> aiProviders,
        ILogger<ScreenSupportCopilotService> logger,
        IScreenNameResolver? screenNameResolver = null,
        IScreenControlService? screenControlService = null,
        IRagKnowledgeService? ragKnowledgeService = null,
        IVisualGuideService? visualGuideService = null,
        IPiiRedactionGuard? piiGuard = null,
        ITenantCopilotQuotaService? quotaService = null,
        LlmChainExecutor? llmChainExecutor = null,
        IOptionsMonitor<CopilotLlmOptions>? llmOptions = null)
    {
        _context = context;
        _aiProviders = aiProviders;
        _logger = logger;
        _screenNameResolver = screenNameResolver ?? CanonicalScreenRegistry.Default;
        _screenControlService = screenControlService;
        _ragKnowledgeService = ragKnowledgeService;
        _visualGuideService = visualGuideService;
        _piiGuard = piiGuard;
        _quotaService = quotaService;
        _llmChainExecutor = llmChainExecutor;
        _llmOptions = llmOptions;
    }

    public async Task<Result<ScreenDiagnosticEvaluationResultDto>> EvaluateScreenDiagnosticsAsync(
        int companyId,
        int userId,
        EvaluateScreenDiagnosticsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var enrichedIssues = new List<ScreenFieldIssueDto>();
        int errorCount = 0;
        int warningCount = 0;

        foreach (var issue in request.Issues)
        {
            var severity = string.IsNullOrWhiteSpace(issue.Severity) ? "ERROR" : issue.Severity.ToUpperInvariant();
            if (severity == "ERROR") errorCount++;
            else warningCount++;

            var hint = !string.IsNullOrWhiteSpace(issue.RemediationHint)
                ? issue.RemediationHint
                : ResolveRemediationHint(issue.RuleType ?? string.Empty, issue.FieldLabel ?? issue.FieldName);

            var maskedRaw = !string.IsNullOrWhiteSpace(issue.CurrentRawValue)
                ? SecurityHelper.MaskSensitiveData(issue.CurrentRawValue)
                : null;

            enrichedIssues.Add(issue with
            {
                Severity = severity,
                RemediationHint = hint,
                CurrentRawValue = maskedRaw
            });

            if (request.RecordTelemetry)
            {
                var telemetry = new ScreenValidationTelemetry
                {
                    CompanyId = companyId,
                    UserId = userId,
                    ScreenKey = request.ScreenKey,
                    FieldName = issue.FieldName,
                    FieldLabel = issue.FieldLabel ?? issue.FieldName,
                    RuleType = issue.RuleType ?? "REQUIRED",
                    ErrorCode = issue.ErrorCode ?? "VAL-001",
                    Severity = severity,
                    ErrorMessage = issue.ErrorMessage,
                    WasResolvedAtTier1 = false,
                    WasEscalatedToChat = false,
                    OccurredAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = $"USER_{userId}"
                };
                await _context.ScreenValidationTelemetries.AddAsync(telemetry, cancellationToken);
            }
        }

        if (request.RecordTelemetry && request.Issues.Count > 0)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        var businessRules = await _context.TenantBusinessRules
            .Where(r => r.CompanyId == companyId && r.IsActive)
            .Select(r => $"{r.RuleKey}: {r.RuleValue}")
            .Take(5)
            .ToListAsync(cancellationToken);

        var isReady = errorCount == 0;
        var summaryStatus = isReady
            ? "Los campos de la pantalla son válidos y están listos para continuar."
            : $"Hay {errorCount} error(es) bloqueante(s) que deben corregirse antes de continuar.";

        var result = new ScreenDiagnosticEvaluationResultDto(
            ScreenKey: request.ScreenKey,
            IsReadyForSubmission: isReady,
            ErrorCount: errorCount,
            WarningCount: warningCount,
            SummaryStatus: summaryStatus,
            EnrichedIssues: enrichedIssues,
            ActiveBusinessRulesSummary: businessRules
        );

        return Result<ScreenDiagnosticEvaluationResultDto>.Success(result);
    }

    public async Task<Result<IReadOnlyList<ScreenKnowledgeDto>>> GetScreenKnowledgeAsync(
        int companyId,
        string screenKey,
        CancellationToken cancellationToken = default)
    {
        var entries = await _context.ScreenKnowledgeEntries
            .Where(k => (k.CompanyId == companyId || k.CompanyId == 0) && k.ScreenKey == screenKey && k.IsActive)
            .OrderByDescending(k => k.IsCompanyVerifiedOverride)
            .ToListAsync(cancellationToken);

        var dtos = entries.Select(MapToKnowledgeDto).ToList();
        return Result<IReadOnlyList<ScreenKnowledgeDto>>.Success(dtos);
    }

    private static string ResolveRemediationHint(string ruleType, string label)
    {
        return ruleType.ToUpperInvariant() switch
        {
            "REQUIRED" => $"El campo '{label}' es obligatorio. Captura un valor válido.",
            "RFC" => $"Ingresa un RFC mexicano válido de 12 o 13 caracteres sin espacios ni guiones.",
            "CURP" => $"Ingresa una CURP mexicana válida de 18 caracteres.",
            "POSTAL_CODE" or "ZIP" => $"Ingresa un código postal numérico de 5 dígitos reconocido por el SAT.",
            "ISO6346" => $"Ingresa un número de contenedor ISO válido de 11 caracteres (ej. CSQU3054383).",
            "UUID" => $"Ingresa un folio fiscal UUID válido de 36 caracteres hexadecimales.",
            "DECIMAL" or "NUMERIC" => $"Ingresa un importe o cantidad decimal positiva.",
            _ => $"Verifica que el valor cumpla con las reglas de captura del formulario."
        };
    }

    private ScreenKnowledgeDto MapToKnowledgeDto(ScreenKnowledgeEntry e)
    {
        var checklist = DeserializeStringList(e.RequiredFieldsChecklistJson);
        var fixes = DeserializeStringList(e.CommonValidationFixesJson);
        return new ScreenKnowledgeDto(
            Id: e.Id,
            CompanyId: e.CompanyId,
            ScreenKey: e.ScreenKey,
            Domain: e.Domain,
            TopicCode: e.TopicCode,
            QuestionPattern: e.QuestionPattern,
            OfficialGuidanceEn: e.OfficialGuidanceEn,
            RequiredFieldsChecklist: checklist,
            CommonValidationFixes: fixes,
            IsCompanyVerifiedOverride: e.IsCompanyVerifiedOverride,
            OfficialGuidanceEs: e.OfficialGuidanceEs
        );
    }

    private static SupportChatMessageDto MapToMessageDto(SupportChatMessage m)
    {
        return new SupportChatMessageDto(
            Id: m.Id,
            SessionId: m.SessionId,
            CompanyId: m.CompanyId,
            SenderType: m.SenderType,
            SenderUserId: m.SenderUserId,
            SenderDisplayName: m.SenderDisplayName,
            MessageText: m.MessageText,
            AiProviderName: m.AiProviderName,
            AiConfidenceScore: m.AiConfidenceScore,
            AiLatencyMs: m.AiLatencyMs,
            MatchedRuleOrKnowledgeCode: m.MatchedRuleOrKnowledgeCode,
            IsHelpfulByUser: m.IsHelpfulByUser,
            UserReactionNote: m.UserReactionNote,
            CompanyMessageGrade: m.CompanyMessageGrade,
            CompanyDiagnosticTag: m.CompanyDiagnosticTag,
            CorrectedOfficialAnswer: m.CorrectedOfficialAnswer,
            SentAtUtc: m.SentAtUtc
        );
    }

    private SupportChatSessionDetailDto MapToSessionDetailDto(SupportChatSession s, IReadOnlyList<SupportChatMessageDto> messages)
    {
        var issues = DeserializeIssues(s.ActiveScreenErrorsSnapshotJson);
        return new SupportChatSessionDetailDto(
            Id: s.Id,
            CompanyId: s.CompanyId,
            UserId: s.UserId,
            Username: s.Username,
            UserFullName: s.UserFullName,
            AssignedExecutiveUserId: s.AssignedExecutiveUserId,
            AssignedExecutiveName: s.AssignedExecutiveName,
            ScreenKey: s.ScreenKey,
            ScreenTitle: s.ScreenTitle,
            Subject: s.Subject,
            CurrentTier: s.CurrentTier,
            Status: s.Status,
            Priority: s.Priority,
            EscalationReason: s.EscalationReason,
            ActiveScreenErrors: issues,
            UserCsatRating: s.UserCsatRating,
            UserFeedbackComment: s.UserFeedbackComment,
            UserRatedAtUtc: s.UserRatedAtUtc,
            CompanyLlmQualityRating: s.CompanyLlmQualityRating,
            CompanyLlmEvaluationTag: s.CompanyLlmEvaluationTag,
            CompanyLlmAuditNotes: s.CompanyLlmAuditNotes,
            AuditedByExecutiveUserId: s.AuditedByExecutiveUserId,
            CompanyAuditedAtUtc: s.CompanyAuditedAtUtc,
            LastActivityAtUtc: s.LastActivityAtUtc,
            EscalatedAtUtc: s.EscalatedAtUtc,
            ResolvedAtUtc: s.ResolvedAtUtc,
            Messages: messages
        );
    }

    private static TenantCopilotSettingsDto MapToSettingsDto(TenantCopilotSettings s)
    {
        return new TenantCopilotSettingsDto(
            CompanyId: s.CompanyId,
            ActiveProvider: s.ActiveProvider,
            ModelName: s.ModelName,
            EndpointUrl: s.EndpointUrl,
            ConfidenceThreshold: s.ConfidenceThreshold,
            MaxAiTurnsBeforeEscalation: s.MaxAiTurnsBeforeEscalation,
            AutoEscalateOnNegativeFeedback: s.AutoEscalateOnNegativeFeedback,
            AutoEscalateOnProviderOffline: s.AutoEscalateOnProviderOffline,
            SystemPromptTemplate: s.SystemPromptTemplate,
            IsActive: s.IsActive
        );
    }

    private List<string> DeserializeStringList(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "[]") return new List<string>();
        try { return JsonSerializer.Deserialize<List<string>>(json, JsonOpts) ?? new List<string>(); }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to deserialize knowledge string list JSON.");
            return new List<string>();
        }
    }

    private List<ScreenFieldIssueDto> DeserializeIssues(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "[]") return new List<ScreenFieldIssueDto>();
        try { return JsonSerializer.Deserialize<List<ScreenFieldIssueDto>>(json, JsonOpts) ?? new List<ScreenFieldIssueDto>(); }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to deserialize active screen issues snapshot JSON.");
            return new List<ScreenFieldIssueDto>();
        }
    }
}
