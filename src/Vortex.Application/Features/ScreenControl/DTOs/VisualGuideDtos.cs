using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ScreenControl.DTOs;

public record ScreenVisualGuideStepDto(
    int Id,
    int StepOrder,
    string DomTargetId,
    string TitleEs,
    string TitleEn,
    string InstructionEs,
    string InstructionEn,
    decimal HotspotXPercent,
    decimal HotspotYPercent,
    decimal HotspotWidthPercent,
    decimal HotspotHeightPercent,
    string SensitivityLevel);

public record ScreenVisualGuideDto(
    int Id,
    int ScreenManifestId,
    string ScreenKey,
    string ScreenTitleEs,
    int CompanyId,
    string GuideCode,
    string TitleEs,
    string TitleEn,
    string SummaryEs,
    string SummaryEn,
    string AssetUrl,
    string AssetObjectKey,
    int ViewportWidth,
    int ViewportHeight,
    string ApprovalStatus,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    int FilteredOutStepCount,
    IReadOnlyList<ScreenVisualGuideStepDto> Steps);

public record UpsertVisualGuideStepItem(
    int StepOrder,
    string DomTargetId,
    string TitleEs,
    string TitleEn,
    string InstructionEs,
    string InstructionEn,
    decimal HotspotXPercent,
    decimal HotspotYPercent,
    decimal HotspotWidthPercent,
    decimal HotspotHeightPercent,
    string SensitivityLevel);

public record UpsertVisualGuideRequest(
    string GuideCode,
    string TitleEs,
    string TitleEn,
    string SummaryEs,
    string SummaryEn,
    string? AssetObjectKey,
    int ViewportWidth,
    int ViewportHeight,
    string? ApprovalStatus,
    IReadOnlyList<UpsertVisualGuideStepItem> Steps);

public record ApproveVisualGuideRequest(
    string ApprovalStatus);
