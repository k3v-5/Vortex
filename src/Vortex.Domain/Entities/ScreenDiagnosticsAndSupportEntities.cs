using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Tier-1 screen validation error and missing field telemetry record.
/// Tracks where users struggle across screens and fields per company.
/// </summary>
public class ScreenValidationTelemetry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public string ScreenKey { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string FieldLabel { get; set; } = string.Empty;
    public string RuleType { get; set; } = "REQUIRED";
    public string ErrorCode { get; set; } = "VAL-001";
    public string Severity { get; set; } = "ERROR"; // ERROR | WARNING | PRECONDITION
    public string ErrorMessage { get; set; } = string.Empty;
    public bool WasResolvedAtTier1 { get; set; } = false;
    public bool WasEscalatedToChat { get; set; } = false;
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Contextual knowledge base entry per screen and company.
/// Stores functional guidance, required field checklists, and official answers corrected by company executives.
/// </summary>
public class ScreenKnowledgeEntry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ScreenKey { get; set; } = string.Empty;
    public string Domain { get; set; } = "Fleet";
    public string TopicCode { get; set; } = string.Empty;
    public string QuestionPattern { get; set; } = string.Empty;
    public string OfficialGuidanceEs { get; set; } = string.Empty;
    public string OfficialGuidanceEn { get; set; } = string.Empty;
    public string RequiredFieldsChecklistJson { get; set; } = "[]";
    public string CommonValidationFixesJson { get; set; } = "[]";
    public int? SourceAuditedMessageId { get; set; }
    public bool IsCompanyVerifiedOverride { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Multi-tier support chat session scoped by user and company.
/// Transitions seamlessly from Tier-2 AI Copilot to Tier-3 Human Support Executive.
/// </summary>
public class SupportChatSession : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public int? AssignedExecutiveUserId { get; set; }
    public string? AssignedExecutiveName { get; set; }
    public string ScreenKey { get; set; } = string.Empty;
    public string ScreenTitle { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string CurrentTier { get; set; } = "TIER2_AI_COPILOT"; // TIER1_VALIDATOR | TIER2_AI_COPILOT | TIER3_HUMAN_EXECUTIVE
    public string Status { get; set; } = "AI_ACTIVE"; // AI_ACTIVE | ESCALATED_PENDING | EXECUTIVE_ACTIVE | RESOLVED | CLOSED
    public string Priority { get; set; } = "NORMAL"; // LOW | NORMAL | HIGH | CRITICAL
    public string? EscalationReason { get; set; }
    public string ActiveScreenErrorsSnapshotJson { get; set; } = "[]";
    public string ActiveUserPermissionsSnapshotJson { get; set; } = "{}";

    // End-User CSAT Feedback (1-5 stars)
    public int? UserCsatRating { get; set; }
    public string? UserFeedbackComment { get; set; }
    public DateTime? UserRatedAtUtc { get; set; }

    // Company / Executive QA Audit of the LLM (1-5 technical accuracy grade)
    public int? CompanyLlmQualityRating { get; set; }
    public string? CompanyLlmEvaluationTag { get; set; } // ACCURATE | MISSING_CONTEXT | RULE_MISINTERPRETED | HALLUCINATION | PROPERLY_ESCALATED
    public string? CompanyLlmAuditNotes { get; set; }
    public int? AuditedByExecutiveUserId { get; set; }
    public DateTime? CompanyAuditedAtUtc { get; set; }

    public DateTime LastActivityAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EscalatedAtUtc { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Individual chat message inside a SupportChatSession, carrying screen context and per-message dual ratings.
/// </summary>
public class SupportChatMessage : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SessionId { get; set; }
    public string SenderType { get; set; } = "USER"; // USER | AI_COPILOT | HUMAN_EXECUTIVE | SYSTEM_HANDOFF
    public int? SenderUserId { get; set; }
    public string SenderDisplayName { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public string SanitizedScreenContextJson { get; set; } = "{}";

    // AI Copilot Telemetry
    public string? AiProviderName { get; set; }
    public decimal? AiConfidenceScore { get; set; }
    public int? AiLatencyMs { get; set; }
    public string? MatchedRuleOrKnowledgeCode { get; set; }

    // User Per-Message Feedback
    public bool? IsHelpfulByUser { get; set; }
    public string? UserReactionNote { get; set; }

    // Company Per-Message Audit & Corrective Learning
    public int? CompanyMessageGrade { get; set; } // 1 to 5
    public string? CompanyDiagnosticTag { get; set; }
    public string? CorrectedOfficialAnswer { get; set; }

    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Per-company LLM Copilot configuration and automatic escalation policy thresholds.
/// </summary>
public class TenantCopilotSettings : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ActiveProvider { get; set; } = "OPENAI_COMPATIBLE"; // LOCAL_RULE_ENGINE | OPENAI_COMPATIBLE | AZURE_OPENAI | OLLAMA_LOCAL
    public string ModelName { get; set; } = "qwen2.5:3b";
    public string? EndpointUrl { get; set; } = "http://127.0.0.1:11434/v1/chat/completions";
    public decimal ConfidenceThreshold { get; set; } = 0.70m;
    public int MaxAiTurnsBeforeEscalation { get; set; } = 4;
    public bool AutoEscalateOnNegativeFeedback { get; set; } = true;
    public bool AutoEscalateOnProviderOffline { get; set; } = true;
    public string SystemPromptTemplate { get; set; } =
        "You are the Vortex ERP Context-Aware Operational Copilot. Use the provided screen context, active business rules, and current validation errors to guide the user accurately in the active user language.";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
