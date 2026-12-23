using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Common;
using Vortex.Common.Results;

namespace Vortex.Application.Features.SystemAdministration.Services;

public interface ISystemAdministrationService
{
    Task<Result<SystemAdministrationKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SystemModuleItemDto>>> GetModulesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<SystemModuleItemDto>> CreateModuleAsync(CreateSystemModuleCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SecurityProfileRoleDto>>> GetSecurityProfilesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<SecurityProfileRoleDto>> CreateSecurityProfileAsync(CreateSecurityProfileCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ScreenPonderationWeightDto>>> GetScreenPonderationsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<ScreenPonderationWeightDto>> CreateScreenPonderationAsync(CreateScreenPonderationCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SystemBroadcastNoticeDto>>> GetActiveNoticesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<SystemBroadcastNoticeDto>> CreateNoticeAsync(CreateBroadcastNoticeCommand command, CancellationToken cancellationToken = default);
    Task<Result<bool>> AcknowledgeNoticeAsync(int companyId, int noticeId, string username, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TechnicalDocumentationDto>>> GetTechnicalDocumentationAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TechnicalDocumentationDto>> CreateTechnicalDocumentationAsync(CreateTechnicalDocumentationCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<PageVisitAuditLogDto>>> GetPageVisitLogsAsync(int companyId, int limit = 100, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreatePageVisitAsync(RecordPageVisitCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CompanyConfigurationParameterDto>>> GetConfigurationParametersAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateConfigurationParameterAsync(UpdateConfigurationParameterCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<WorkflowActiveValidationRuleDto>>> GetValidationRulesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<bool>> ToggleValidationRuleAsync(ToggleValidationRuleCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<StatusColorPaletteSchemeDto>>> GetStatusColorsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<StatusColorPaletteSchemeDto>> CreateStatusColorAsync(CreateStatusColorCommand command, CancellationToken cancellationToken = default);
    Task<Result<PasswordRecoveryResultDto>> RequestPasswordRecoveryAsync(PasswordRecoveryRequestCommand command, CancellationToken cancellationToken = default);

    Task<PagedResult<TrainingModuleUniverseItemDto>> SearchTrainingModuleUniverseAsync(ModuleHierarchySearchFilterRequest request, CancellationToken cancellationToken = default);
    Task<Result<AttachTrainingModulesResultDto>> AttachModulesToTrainingAsync(AttachTrainingModulesRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TrainingCourseModuleRelationDto>>> GetTrainingCourseModulesAsync(int companyId, int trainingCourseId, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.TechnicalModuleDocumentationDto>> SaveModuleDocumentationLegacyAsync(Vortex.Application.Dtos.SaveTechnicalModuleDocLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteModuleDocumentationLegacyAsync(int companyId, int docId, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TechnicalModuleDocumentationDto>>> GetModuleDocumentationsLegacyAsync(int companyId, string? referencia, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.LegacyStatusColorDto>> SaveLegacyStatusColorAsync(Vortex.Application.Dtos.LegacyStatusColorSaveRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.LegacyStatusColorDto>> DeleteLegacyStatusColorAsync(int id, int companyId, string user, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.LegacyStatusColorDto>> GetLegacyStatusColorByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SecurityProfileLegacyDto>>> GetLegacyProfilesAsync(int companyId, string? search, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SecurityProfileLegacyDto>> GetLegacyProfileByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SecurityProfileLegacyDto>> SaveLegacyProfileAsync(Vortex.Application.Dtos.SaveSecurityProfileLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SecurityProfileLegacyDto>> AssignProfileBranchPermissionsLegacyAsync(Vortex.Application.Dtos.AssignProfileBranchPermissionsLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacyProfileAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ScreenPonderationClassificationDto>>> GetPonderationClassificationsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.ScreenPonderationClassificationDto>> SavePonderationClassificationLegacyAsync(Vortex.Application.Dtos.SaveScreenPonderationClassificationRequest request, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<Vortex.Application.Dtos.ScreenPonderationLegacyRowDto>>> SearchScreenPonderationsLegacyAsync(Vortex.Application.Dtos.SearchScreenPonderationsLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.ScreenPonderationLegacyRowDto>> SaveScreenPonderationRowLegacyAsync(Vortex.Application.Dtos.SaveScreenPonderationRowLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SaveScreenPonderationsBatchResultDto>> SaveScreenPonderationsBatchLegacyAsync(Vortex.Application.Dtos.SaveScreenPonderationsBatchLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SaveScreenPonderationsBatchResultDto>> SaveScreenPonderationsMassiveLegacyAsync(Vortex.Application.Dtos.SaveScreenPonderationsMassiveLegacyRequest request, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.ActiveValidationsPanelLegacyDto>> GetActiveValidationsPanelLegacyAsync(int companyId, bool isAdminMode = false, string? areaFilter = null, CancellationToken ct = default);
    Task<Result<int>> SaveValidationRuleBatchStatusLegacyAsync(Vortex.Application.Dtos.SaveValidationRuleBatchStatusLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ValidationRuleExtendedLegacyDto>> UpdateCompanyParameterRuleValueLegacyAsync(Vortex.Application.Dtos.UpdateCompanyParameterRuleValueLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyDynamicValidationFlagLegacyDto>> ToggleCompanyConfigFlagLegacyAsync(Vortex.Application.Dtos.ToggleCompanyConfigFlagLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CustomScreenValidationLegacyDto>> UpdateCustomScreenValidationLegacyAsync(Vortex.Application.Dtos.UpdateCustomScreenValidationLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> SetUserValidationOverrideLegacyAsync(Vortex.Application.Dtos.SetUserValidationOverrideLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ValidationRuleEvaluationResultDto>> EvaluateValidationRuleLegacyAsync(Vortex.Application.Dtos.EvaluateValidationRuleLegacyRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.SystemAboutInfoLegacyDto>> GetSystemAboutInfoLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SystemReleaseNoteLegacyDto>>> GetSystemReleaseNotesLegacyAsync(int companyId, string? moduleTag = null, bool onlyPublished = true, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SystemReleaseNoteLegacyDto>> SaveSystemReleaseNoteLegacyAsync(Vortex.Application.Dtos.SaveSystemReleaseNoteLegacyRequest request, CancellationToken ct = default);
}
