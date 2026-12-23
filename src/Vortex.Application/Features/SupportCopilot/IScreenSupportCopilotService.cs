using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Features.SupportCopilot;

public record ScreenFieldIssueDto(
    string FieldName,
    string FieldLabel,
    string RuleType,
    string ErrorCode,
    string Severity,
    string ErrorMessage,
    string? CurrentRawValue = null,
    string? RemediationHint = null
);

public record EvaluateScreenDiagnosticsRequestDto(
    string ScreenKey,
    string ScreenTitle,
    IReadOnlyList<ScreenFieldIssueDto> Issues,
    bool RecordTelemetry = true
);

public record ScreenDiagnosticEvaluationResultDto(
    string ScreenKey,
    bool IsReadyForSubmission,
    int ErrorCount,
    int WarningCount,
    string SummaryStatus,
    IReadOnlyList<ScreenFieldIssueDto> EnrichedIssues,
    IReadOnlyList<string> ActiveBusinessRulesSummary
);

public record ScreenKnowledgeDto(
    int Id,
    int CompanyId,
    string ScreenKey,
    string Domain,
    string TopicCode,
    string QuestionPattern,
    string OfficialGuidanceEn,
    IReadOnlyList<string> RequiredFieldsChecklist,
    IReadOnlyList<string> CommonValidationFixes,
    bool IsCompanyVerifiedOverride,
    string? OfficialGuidanceEs = null
);

public record LiveScreenSnapshotDto(
    string? ActiveTab = null,
    IReadOnlyDictionary<string, string>? ActiveFiltersSummary = null,
    IReadOnlyList<string>? MissingRequiredFields = null,
    string? SelectedEntityLabel = null,
    string? UpdatedAtIso = null
);

public record CreateSupportSessionRequestDto(
    string ScreenKey,
    string ScreenTitle,
    string Subject,
    string InitialMessage,
    IReadOnlyList<ScreenFieldIssueDto>? ActiveScreenIssues = null,
    string? Language = null,
    LiveScreenSnapshotDto? LiveSnapshot = null
);

public record SendSupportMessageRequestDto(
    int SessionId,
    string MessageText,
    string ScreenKey,
    IReadOnlyList<ScreenFieldIssueDto>? ActiveScreenIssues = null,
    string? Language = null,
    LiveScreenSnapshotDto? LiveSnapshot = null
);

public record EscalateSupportSessionRequestDto(
    int SessionId,
    string Reason,
    IReadOnlyList<ScreenFieldIssueDto>? ActiveScreenIssues = null,
    string? Language = null
);

public record SubmitUserSupportFeedbackRequestDto(
    int SessionId,
    int? MessageId,
    bool? IsHelpfulByUser,
    string? UserReactionNote,
    int? SessionCsatRating,
    string? SessionFeedbackComment,
    string? Language = null
);

public record SubmitCompanyLlmAuditRequestDto(
    int SessionId,
    int? MessageId,
    int LlmQualityRating,
    string EvaluationTag,
    string? AuditNotes,
    string? QuestionPattern,
    string? CorrectedOfficialAnswer,
    string? CorrectedOfficialAnswerEs = null,
    string? CorrectedOfficialAnswerEn = null
);

public record ExecutiveReplyRequestDto(
    int SessionId,
    string MessageText,
    bool MarkAsResolved = false
);

public record TenantCopilotSettingsDto(
    int CompanyId,
    string ActiveProvider,
    string ModelName,
    string? EndpointUrl,
    decimal ConfidenceThreshold,
    int MaxAiTurnsBeforeEscalation,
    bool AutoEscalateOnNegativeFeedback,
    bool AutoEscalateOnProviderOffline,
    string SystemPromptTemplate,
    bool IsActive
);

public record ScreenErrorHeatmapItemDto(
    string ScreenKey,
    string FieldName,
    string FieldLabel,
    string RuleType,
    int OccurrenceCount,
    int EscalatedCount,
    decimal EscalationRatePercentage,
    DateTime LastOccurredAtUtc
);

public record SupportGovernanceDashboardDto(
    int TotalScreenIssuesDetected,
    int Tier1ContainedCount,
    decimal Tier1ContainmentRate,
    int Tier2AiHandledCount,
    decimal Tier2ResolutionRate,
    int Tier3ExecutiveEscalatedCount,
    decimal Tier3EscalationRate,
    decimal AverageUserCsatRating,
    int TotalCsatResponses,
    decimal AverageCompanyLlmGrade,
    int TotalCompanyLlmAudits,
    IReadOnlyList<ScreenErrorHeatmapItemDto> ScreenErrorHeatmap,
    IReadOnlyList<TenantCopilotSettingsDto> CompanySettings
);

public record SupportChatMessageDto(
    int Id,
    int SessionId,
    int CompanyId,
    string SenderType,
    int? SenderUserId,
    string SenderDisplayName,
    string MessageText,
    string? AiProviderName,
    decimal? AiConfidenceScore,
    int? AiLatencyMs,
    string? MatchedRuleOrKnowledgeCode,
    bool? IsHelpfulByUser,
    string? UserReactionNote,
    int? CompanyMessageGrade,
    string? CompanyDiagnosticTag,
    string? CorrectedOfficialAnswer,
    DateTime SentAtUtc
);

public record SupportChatSessionDetailDto(
    int Id,
    int CompanyId,
    int UserId,
    string Username,
    string UserFullName,
    int? AssignedExecutiveUserId,
    string? AssignedExecutiveName,
    string ScreenKey,
    string ScreenTitle,
    string Subject,
    string CurrentTier,
    string Status,
    string Priority,
    string? EscalationReason,
    IReadOnlyList<ScreenFieldIssueDto> ActiveScreenErrors,
    int? UserCsatRating,
    string? UserFeedbackComment,
    DateTime? UserRatedAtUtc,
    int? CompanyLlmQualityRating,
    string? CompanyLlmEvaluationTag,
    string? CompanyLlmAuditNotes,
    int? AuditedByExecutiveUserId,
    DateTime? CompanyAuditedAtUtc,
    DateTime LastActivityAtUtc,
    DateTime? EscalatedAtUtc,
    DateTime? ResolvedAtUtc,
    IReadOnlyList<SupportChatMessageDto> Messages
);

public record CopilotScreenMetadataDto(
    string ScreenKey,
    string DisplayTitleEs,
    string DisplayTitleEn,
    string Domain,
    string? ModuleTitleEs,
    string? RoutePath,
    string? LegacyScreen,
    string? StoredProcedure,
    string PurposeSummaryEs,
    string PurposeSummaryEn,
    IReadOnlyList<string> WorkflowStepsEs,
    IReadOnlyList<string> WorkflowStepsEn
);

public record CopilotOperationalMetricDto(
    string LabelEs,
    string LabelEn,
    string ValueText
);

public record CopilotNavigationSuggestionDto(
    string RouteKey,
    string TitleEs,
    string TitleEn,
    string Domain
);

public record CopilotConversationTurnDto(
    string Role,
    string Content
);

public record CopilotOperationalRecordSummaryDto(
    string Domain,
    string Identifier,
    string Summary,
    string Status
);

public record CopilotPromptContext(
    int CompanyId,
    int UserId,
    string Username,
    string ScreenKey,
    string ScreenTitle,
    string UserPrompt,
    IReadOnlyList<ScreenFieldIssueDto> ActiveScreenErrors,
    IReadOnlyList<string> ActiveUserPermissions,
    IReadOnlyList<ScreenKnowledgeDto> MatchingKnowledgeEntries,
    IReadOnlyList<string> TenantBusinessRules,
    string SystemPromptTemplate,
    string Language = "es",
    CopilotScreenMetadataDto? ScreenMetadata = null,
    IReadOnlyList<CopilotOperationalMetricDto>? LiveOperationalMetrics = null,
    IReadOnlyList<CopilotNavigationSuggestionDto>? AvailableModules = null,
    IReadOnlyList<Vortex.Application.Features.ScreenControl.DTOs.RagChunkHitDto>? RagHits = null,
    string? ActiveLlmMode = null,
    string? ApprovedVisualGuideCode = null,
    string? ApprovedVisualGuideTitle = null,
    bool IncludeTechnicalReferences = false,
    IReadOnlyList<CopilotConversationTurnDto>? ConversationHistory = null,
    string? RewrittenQuery = null,
    bool AllowRecordLevelLookup = false,
    bool IsSuperAdmin = false,
    IReadOnlyCollection<string>? Roles = null,
    IReadOnlyList<CopilotOperationalRecordSummaryDto>? LiveOperationalRecords = null,
    string? ConfiguredModelName = null,
    string? ConfiguredEndpointUrl = null,
    string? ConfiguredProviderKey = null,
    LiveScreenSnapshotDto? LiveSnapshot = null
);

public record CopilotProviderReply(
    bool IsAvailable,
    string ProviderKey,
    string ReplyText,
    decimal ConfidenceScore,
    string? MatchedRuleOrTopicCode,
    int LatencyMs,
    bool RecommendExecutiveEscalation = false,
    string? EscalationReason = null
);

public interface ICopilotAiProvider
{
    string ProviderKey { get; }
    Task<CopilotProviderReply> GenerateResponseAsync(CopilotPromptContext context, CancellationToken cancellationToken = default);
}

public interface IScreenSupportCopilotService
{
    Task<Result<ScreenDiagnosticEvaluationResultDto>> EvaluateScreenDiagnosticsAsync(int companyId, int userId, EvaluateScreenDiagnosticsRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ScreenKnowledgeDto>>> GetScreenKnowledgeAsync(int companyId, string screenKey, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SupportChatSessionDetailDto>>> GetUserSessionsAsync(int companyId, int userId, CancellationToken cancellationToken = default);
    Task<Result<SupportChatSessionDetailDto>> GetSessionByIdAsync(int companyId, int sessionId, int? requestingUserId = null, CancellationToken cancellationToken = default);
    Task<Result<SupportChatSessionDetailDto>> CreateSessionAsync(int companyId, int userId, string username, string userFullName, CreateSupportSessionRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<SupportChatMessageDto>> SendUserMessageAsync(int companyId, int userId, string username, string userFullName, SendSupportMessageRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<SupportChatSessionDetailDto>> EscalateSessionToExecutiveAsync(int companyId, int userId, EscalateSupportSessionRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<bool>> SubmitUserFeedbackAsync(int companyId, int userId, SubmitUserSupportFeedbackRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SupportChatSessionDetailDto>>> GetCompanySupportQueueAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<SupportChatSessionDetailDto>> ClaimSessionAsExecutiveAsync(int companyId, int executiveUserId, string executiveName, int sessionId, CancellationToken cancellationToken = default);
    Task<Result<SupportChatMessageDto>> SendExecutiveReplyAsync(int companyId, int executiveUserId, string executiveName, ExecutiveReplyRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<bool>> SubmitCompanyLlmAuditAsync(int companyId, int executiveUserId, SubmitCompanyLlmAuditRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<SupportGovernanceDashboardDto>> GetGovernanceDashboardMetricsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TenantCopilotSettingsDto>> GetTenantCopilotSettingsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TenantCopilotSettingsDto>> UpdateTenantCopilotSettingsAsync(int companyId, TenantCopilotSettingsDto request, CancellationToken cancellationToken = default);
}
