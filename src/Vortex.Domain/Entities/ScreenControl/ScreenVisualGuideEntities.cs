using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Approval status values for ScreenVisualGuide lifecycle.
/// </summary>
public static class VisualGuideApprovalStatuses
{
    public const string Draft = "DRAFT";
    public const string Approved = "APPROVED";
    public const string Archived = "ARCHIVED";
}

/// <summary>
/// Visual walkthrough guide attached to a ScreenManifest, backed by protected S3/SeaweedFS PNG assets and interactive DOM steps.
/// </summary>
public class ScreenVisualGuide : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int ScreenManifestId { get; set; }
    public int CompanyId { get; set; }
    public string GuideCode { get; set; } = string.Empty;
    public string TitleEs { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string SummaryEs { get; set; } = string.Empty;
    public string SummaryEn { get; set; } = string.Empty;
    public string AssetBucket { get; set; } = "visual-guides";
    public string AssetObjectKey { get; set; } = string.Empty;
    public int ViewportWidth { get; set; } = 1440;
    public int ViewportHeight { get; set; } = 900;
    public string ApprovalStatus { get; set; } = VisualGuideApprovalStatuses.Approved;
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public ScreenManifest? ScreenManifest { get; set; }
    public ICollection<ScreenVisualGuideStep> Steps { get; set; } = new List<ScreenVisualGuideStep>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Numbered hotspot step within a ScreenVisualGuide pointing both to an image percentage box and a live DOM target.
/// </summary>
public class ScreenVisualGuideStep : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int ScreenVisualGuideId { get; set; }
    public int StepOrder { get; set; }
    public string DomTargetId { get; set; } = string.Empty;
    public string TitleEs { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string InstructionEs { get; set; } = string.Empty;
    public string InstructionEn { get; set; } = string.Empty;
    public decimal HotspotXPercent { get; set; }
    public decimal HotspotYPercent { get; set; }
    public decimal HotspotWidthPercent { get; set; }
    public decimal HotspotHeightPercent { get; set; }
    public string SensitivityLevel { get; set; } = ScreenSensitivityLevels.Internal;

    public ScreenVisualGuide? ScreenVisualGuide { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
