using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ScreenControl.DTOs;

public record ScreenFieldSpecDto(
    int Id,
    string FieldKey,
    string DomTargetId,
    string LabelEs,
    string LabelEn,
    string DataType,
    bool IsRequired,
    string? ValidationRuleExpr,
    string? HelpTextEs,
    string? HelpTextEn,
    string SensitivityLevel,
    int DisplayOrder);

public record ScreenActionSpecDto(
    int Id,
    string ActionKey,
    string DomTargetId,
    string LabelEs,
    string LabelEn,
    string RequiredRbacAction,
    string? PreconditionsJson,
    int DisplayOrder,
    bool IsPermitted = true);

public record ScreenBusinessRuleBindingDto(
    int Id,
    int CompanyId,
    string RuleKey,
    string FriendlyTitleEs,
    string FriendlyTitleEn,
    string ExplanationEs,
    string ExplanationEn,
    string? ExpectedErrorMessageEs,
    string? ExpectedErrorMessageEn,
    bool IsActive,
    bool IsCompanyOverride = false);

public record ScreenManifestSummaryDto(
    int Id,
    string ScreenKey,
    int? MenuNodeId,
    string ModuleCode,
    string RoutePath,
    string TitleEs,
    string TitleEn,
    string PurposeEs,
    string PurposeEn,
    string RequiredPermission,
    string MinSensitivityLevel,
    string Version,
    bool IsActive,
    int FieldCount,
    int RestrictedOrPiiFieldCount,
    int ActionCount,
    int RuleCount);

public record ScreenManifestDetailDto(
    int Id,
    string ScreenKey,
    int? MenuNodeId,
    string ModuleCode,
    string RoutePath,
    string TitleEs,
    string TitleEn,
    string PurposeEs,
    string PurposeEn,
    string RequiredPermission,
    string MinSensitivityLevel,
    string Version,
    bool IsActive,
    IReadOnlyList<ScreenFieldSpecDto> Fields,
    IReadOnlyList<ScreenActionSpecDto> Actions,
    IReadOnlyList<ScreenBusinessRuleBindingDto> BusinessRules);

public record EffectiveFeatureFlagEntryDto(
    string FlagKey,
    bool IsEnabled,
    string FlagValue,
    string Category,
    string SourceScope,
    int SourceCompanyId,
    string DescriptionEs,
    string DescriptionEn);

public record EffectiveFeatureFlagsDto(
    int CompanyId,
    string LlmMode,
    bool RagEnabled,
    bool UiFocusEnabled,
    bool VisualGuidesEnabled,
    bool AllowRecordLevelLookup,
    bool PiiMaskingRequired,
    IReadOnlyList<EffectiveFeatureFlagEntryDto> Flags);

public record EffectiveScreenManifestDto(
    string ScreenKey,
    int? MenuNodeId,
    string ModuleCode,
    string RoutePath,
    string TitleEs,
    string TitleEn,
    string PurposeEs,
    string PurposeEn,
    string RequiredPermission,
    string MinSensitivityLevel,
    string CallerSensitivityLevel,
    int FilteredOutFieldCount,
    string Version,
    IReadOnlyList<ScreenFieldSpecDto> Fields,
    IReadOnlyList<ScreenActionSpecDto> Actions,
    IReadOnlyList<ScreenBusinessRuleBindingDto> BusinessRules,
    EffectiveFeatureFlagsDto EffectiveFlags);

public record TenantFeatureFlagDto(
    string FlagKey,
    string Category,
    string DescriptionEs,
    string DescriptionEn,
    bool GlobalIsEnabled,
    string GlobalValue,
    bool HasTenantOverride,
    bool? TenantIsEnabled,
    string? TenantValue,
    bool EffectiveIsEnabled,
    string EffectiveValue,
    string EffectiveScope,
    DateTime? UpdatedAtUtc);

public record UpsertScreenFieldSpecItem(
    string FieldKey,
    string DomTargetId,
    string LabelEs,
    string LabelEn,
    string DataType,
    bool IsRequired,
    string? ValidationRuleExpr,
    string? HelpTextEs,
    string? HelpTextEn,
    string SensitivityLevel,
    int DisplayOrder);

public record UpsertScreenActionSpecItem(
    string ActionKey,
    string DomTargetId,
    string LabelEs,
    string LabelEn,
    string RequiredRbacAction,
    string? PreconditionsJson,
    int DisplayOrder);

public record UpsertScreenRuleBindingItem(
    string RuleKey,
    string FriendlyTitleEs,
    string FriendlyTitleEn,
    string ExplanationEs,
    string ExplanationEn,
    string? ExpectedErrorMessageEs,
    string? ExpectedErrorMessageEn,
    bool IsActive);

public record UpsertScreenManifestRequest(
    int? MenuNodeId,
    string ModuleCode,
    string RoutePath,
    string TitleEs,
    string TitleEn,
    string PurposeEs,
    string PurposeEn,
    string RequiredPermission,
    string MinSensitivityLevel,
    string Version,
    bool IsActive,
    IReadOnlyList<UpsertScreenFieldSpecItem>? Fields,
    IReadOnlyList<UpsertScreenActionSpecItem>? Actions,
    IReadOnlyList<UpsertScreenRuleBindingItem>? BusinessRules);

public record UpsertTenantFeatureFlagRequest(
    bool IsEnabled,
    string FlagValue,
    string? Scope,
    string? Category,
    string? DescriptionEs,
    string? DescriptionEn);
