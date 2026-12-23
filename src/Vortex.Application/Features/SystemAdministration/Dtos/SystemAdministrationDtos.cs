using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.SystemAdministration.Dtos;

public record SystemAdministrationKpisDto(
    int TotalActiveModulesCount,
    int RegisteredSecurityProfilesCount,
    int ActiveSystemNoticesCount,
    int TodayPageVisitsCount,
    int ActiveValidationRulesCount
);

public record SystemModuleItemDto(
    int Id,
    int CompanyId,
    string ModuleCode,
    string DisplayName,
    string? Description,
    string? NavigationPath,
    string? TargetFrame,
    int? ParentModuleId,
    string? ParentModuleName,
    int DisplayOrder,
    string ImplementationStatus,
    string Classification,
    int PonderationPoints,
    bool ReleasedForClient,
    bool ReleasedForQa,
    string? IconName
);

public record CreateSystemModuleCommand(
    int CompanyId,
    string ModuleCode,
    string DisplayName,
    string? Description,
    string? NavigationPath,
    string? TargetFrame,
    int? ParentModuleId,
    int DisplayOrder,
    string Classification,
    int PonderationPoints,
    string? IconName
);

public record SecurityProfileRoleDto(
    int Id,
    int CompanyId,
    string ProfileCode,
    string ProfileName,
    string? Description,
    string SecurityLevel,
    bool CanAuthorizeExpenses,
    bool CanModifyAgreements,
    bool CanCancelInvoices,
    bool IsRestrictedToAssignedBranch,
    int AssignedUsersCount,
    bool IsActive
);

public record CreateSecurityProfileCommand(
    int CompanyId,
    string ProfileCode,
    string ProfileName,
    string? Description,
    string SecurityLevel,
    bool CanAuthorizeExpenses,
    bool CanModifyAgreements,
    bool CanCancelInvoices,
    bool IsRestrictedToAssignedBranch
);

public record ScreenPonderationWeightDto(
    int Id,
    int CompanyId,
    int SystemModuleId,
    string ScreenReference,
    string MenuOptionName,
    string MenuParentName,
    string MenuGrandparentName,
    int PonderationPoints,
    string OperationalRiskLevel,
    string FunctionalArea,
    string ResponsiblePerson
);

public record CreateScreenPonderationCommand(
    int CompanyId,
    int SystemModuleId,
    string ScreenReference,
    string MenuOptionName,
    string MenuParentName,
    string MenuGrandparentName,
    int PonderationPoints,
    string OperationalRiskLevel,
    string FunctionalArea,
    string ResponsiblePerson
);

public record SystemBroadcastNoticeDto(
    int Id,
    int CompanyId,
    string NoticeCode,
    string Title,
    string MessageBody,
    string Severity,
    DateTime ValidFromUtc,
    DateTime ValidToUtc,
    bool RequiresAcknowledgment,
    string TargetAudience,
    bool IsActive,
    int AcknowledgmentsCount
);

public record CreateBroadcastNoticeCommand(
    int CompanyId,
    string Title,
    string MessageBody,
    string Severity,
    int ValidityDays,
    bool RequiresAcknowledgment,
    string TargetAudience
);

public record TechnicalDocumentationDto(
    int Id,
    int CompanyId,
    int SystemModuleId,
    string ModuleCode,
    string DocumentTitle,
    string DocumentSummary,
    string TechnicalArchitectureNotes,
    string PrimaryStoredProceduresList,
    string VersionNumber,
    string AuthorEngineer,
    DateTime LastUpdatedDateUtc
);

public record CreateTechnicalDocumentationCommand(
    int CompanyId,
    int SystemModuleId,
    string ModuleCode,
    string DocumentTitle,
    string DocumentSummary,
    string TechnicalArchitectureNotes,
    string PrimaryStoredProceduresList,
    string VersionNumber,
    string AuthorEngineer
);

public record PageVisitAuditLogDto(
    int Id,
    int CompanyId,
    string ScreenReference,
    string MenuOptionName,
    string Username,
    string UserIpAddress,
    DateTime AccessTimestampUtc,
    int DurationSeconds,
    string HttpMethod,
    int ResponseStatusCode
);

public record RecordPageVisitCommand(
    int CompanyId,
    string ScreenReference,
    string MenuOptionName,
    string Username,
    string UserIpAddress,
    string UserAgent,
    int DurationSeconds
);

public record CompanyConfigurationParameterDto(
    int Id,
    int CompanyId,
    string ParameterKey,
    string ParameterValue,
    string ValueType,
    string ParameterCategory,
    string? Description,
    bool RequiresSuperAdmin
);

public record UpdateConfigurationParameterCommand(
    int CompanyId,
    string ParameterKey,
    string ParameterValue
);

public record WorkflowActiveValidationRuleDto(
    int Id,
    int CompanyId,
    string WorkflowArea,
    string ValidationRuleCode,
    string ValidationRuleName,
    string ValidationBehavior,
    bool IsActiveForCompany,
    string ErrorMessageText
);

public record ToggleValidationRuleCommand(
    int CompanyId,
    string ValidationRuleCode,
    bool IsActive
);

public record StatusColorPaletteSchemeDto(
    int Id,
    int CompanyId,
    string ContextCategory,
    string StatusCode,
    string StatusLabel,
    string HexColorCode,
    string HexBackgroundCode,
    string BadgeVariant,
    int PriorityOrder
);

public record CreateStatusColorCommand(
    int CompanyId,
    string ContextCategory,
    string StatusCode,
    string StatusLabel,
    string HexColorCode,
    string HexBackgroundCode,
    string BadgeVariant,
    int PriorityOrder
);

public record PasswordRecoveryRequestCommand(
    int CompanyId,
    string Username,
    string Email,
    string ClientIp
);

public record PasswordRecoveryResultDto(
    bool Success,
    string Message,
    string? TokenHash,
    DateTime? ExpiresAtUtc
);

public record ModuleHierarchySearchFilterRequest(
    int CompanyId,
    string? GrandparentFilter,
    string? ParentFilter,
    string? OptionNameFilter,
    int PageIndex = 1,
    int PageSize = 20,
    int? TrainingCourseId = null
);

public record TrainingModuleUniverseItemDto(
    int SystemModuleId,
    string ModuleCode,
    string OptionName,
    string? ScreenReference,
    int? ParentModuleId,
    string ParentName,
    string GrandparentName,
    bool IsParent,
    bool AlreadyAssigned
);

public record AttachTrainingModulesRequest(
    int CompanyId,
    int TrainingCourseId,
    List<int> SelectedModuleIds,
    string RequestedBy
);

public record TrainingCourseModuleRelationDto(
    int Id,
    int CompanyId,
    int TrainingCourseId,
    int SystemModuleId,
    string ModuleCode,
    string DisplayName,
    string? NavigationPath,
    string Status,
    string CreatedBy,
    DateTime CreatedAtUtc
);

public record AttachTrainingModulesResultDto(
    int TrainingCourseId,
    int AttachedCount,
    int SkippedDuplicatesCount,
    IReadOnlyList<TrainingCourseModuleRelationDto> AttachedItems
);
