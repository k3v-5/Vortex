using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public static class RagSourceTypes
{
    public const string ScreenManifest = "SCREEN_MANIFEST";
    public const string FieldSpec = "FIELD_SPEC";
    public const string BusinessRule = "BUSINESS_RULE";
    public const string VisualGuide = "VISUAL_GUIDE";
    public const string AuditedKnowledge = "AUDITED_KNOWLEDGE";
}

/// <summary>
/// Indexed knowledge unit stored in "Control"."KnowledgeChunks" with pre-filterable RBAC/sensitivity metadata
/// and hybrid lexical + dense vector representation.
/// </summary>
public class KnowledgeChunk : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ScreenKey { get; set; } = string.Empty;
    public string SourceType { get; set; } = RagSourceTypes.ScreenManifest;
    public string SourceKey { get; set; } = string.Empty;
    public string RequiredPermission { get; set; } = string.Empty;
    public string SensitivityLevel { get; set; } = ScreenSensitivityLevels.Internal;
    public string TitleEs { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string ContentEs { get; set; } = string.Empty;
    public string ContentEn { get; set; } = string.Empty;
    public string CitationLabel { get; set; } = string.Empty;
    public string? UiActionHint { get; set; }
    public string? UiActionHintEn { get; set; }
    public string ContentHash { get; set; } = string.Empty;
    public string EmbeddingModel { get; set; } = "ollama:nomic-embed-text@768";
    public int EmbeddingDimensions { get; set; } = 768;
    public string EmbeddingVectorJson { get; set; } = "[]";
    public string SearchableTokens { get; set; } = string.Empty;
    public DateTime IndexedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
