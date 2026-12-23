using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Hierarchical sensitivity levels enforced before screen metadata, fields, or RAG context reach a caller or LLM.
/// </summary>
public static class ScreenSensitivityLevels
{
    public const string Public = "PUBLIC";
    public const string Internal = "INTERNAL";
    public const string Pii = "PII";
    public const string Restricted = "RESTRICTED";

    public static int GetRank(string? level)
    {
        if (string.IsNullOrWhiteSpace(level))
            return 1; // INTERNAL default

        return level.Trim().ToUpperInvariant() switch
        {
            Public => 0,
            Internal => 1,
            Pii => 2,
            Restricted => 3,
            _ => 1
        };
    }

    public static string Normalize(string? level)
    {
        return GetRank(level) switch
        {
            0 => Public,
            1 => Internal,
            2 => Pii,
            3 => Restricted,
            _ => Internal
        };
    }
}

/// <summary>
/// Canonical control manifest describing an ERP screen, its RBAC requirement, sensitivity floor, fields, actions, and rules.
/// </summary>
public class ScreenManifest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string ScreenKey { get; set; } = string.Empty;
    public int? MenuNodeId { get; set; }
    public string ModuleCode { get; set; } = string.Empty;
    public string RoutePath { get; set; } = string.Empty;
    public string TitleEs { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string PurposeEs { get; set; } = string.Empty;
    public string PurposeEn { get; set; } = string.Empty;
    public string RequiredPermission { get; set; } = string.Empty;
    public string MinSensitivityLevel { get; set; } = ScreenSensitivityLevels.Internal;
    public string Version { get; set; } = "1.0.0";
    public bool IsActive { get; set; } = true;

    public ICollection<ScreenFieldSpec> Fields { get; set; } = new List<ScreenFieldSpec>();
    public ICollection<ScreenActionSpec> Actions { get; set; } = new List<ScreenActionSpec>();
    public ICollection<ScreenBusinessRuleBinding> BusinessRuleBindings { get; set; } = new List<ScreenBusinessRuleBinding>();
    public ICollection<ScreenVisualGuide> VisualGuides { get; set; } = new List<ScreenVisualGuide>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Specification of a single field on a controlled screen, including DOM spotlight target, validation rule, and confidentiality tier.
/// </summary>
public class ScreenFieldSpec : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int ScreenManifestId { get; set; }
    public string FieldKey { get; set; } = string.Empty;
    public string DomTargetId { get; set; } = string.Empty;
    public string LabelEs { get; set; } = string.Empty;
    public string LabelEn { get; set; } = string.Empty;
    public string DataType { get; set; } = "string";
    public bool IsRequired { get; set; } = false;
    public string? ValidationRuleExpr { get; set; }
    public string? HelpTextEs { get; set; }
    public string? HelpTextEn { get; set; }
    public string SensitivityLevel { get; set; } = ScreenSensitivityLevels.Internal;
    public int DisplayOrder { get; set; } = 0;

    public ScreenManifest? ScreenManifest { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Specification of a user action available on a controlled screen with its DOM target and required RBAC verb.
/// </summary>
public class ScreenActionSpec : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int ScreenManifestId { get; set; }
    public string ActionKey { get; set; } = string.Empty;
    public string DomTargetId { get; set; } = string.Empty;
    public string LabelEs { get; set; } = string.Empty;
    public string LabelEn { get; set; } = string.Empty;
    public string RequiredRbacAction { get; set; } = "VIEW";
    public string? PreconditionsJson { get; set; }
    public int DisplayOrder { get; set; } = 0;

    public ScreenManifest? ScreenManifest { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Hybrid per-company feature flag (CompanyId = 0 is the global default; > 0 overrides per tenant).
/// </summary>
public class TenantFeatureFlag : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string FlagKey { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public string FlagValue { get; set; } = string.Empty;
    public string Category { get; set; } = "COPILOT";
    public string RolloutMode { get; set; } = "GLOBAL";
    public string DescriptionEs { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Human-readable business rule linked to a ScreenManifest (supports CompanyId = 0 global rules and tenant overrides).
/// </summary>
public class ScreenBusinessRuleBinding : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int ScreenManifestId { get; set; }
    public int CompanyId { get; set; }
    public string RuleKey { get; set; } = string.Empty;
    public string FriendlyTitleEs { get; set; } = string.Empty;
    public string FriendlyTitleEn { get; set; } = string.Empty;
    public string ExplanationEs { get; set; } = string.Empty;
    public string ExplanationEn { get; set; } = string.Empty;
    public string? ExpectedErrorMessageEs { get; set; }
    public string? ExpectedErrorMessageEn { get; set; }
    public bool IsActive { get; set; } = true;

    public ScreenManifest? ScreenManifest { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
