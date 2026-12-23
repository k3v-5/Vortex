using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ISatCfdiUseLegacyService
{
    Task<Result<IReadOnlyList<SatCfdiUseLegacyDto>>> ListAsync(
        int companyId,
        string? search,
        string? status,
        CancellationToken ct = default);

    Task<Result<SatCfdiUseLegacyDto>> GetByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<SatCfdiUseLegacyDto>> SaveAsync(
        SaveSatCfdiUseLegacyRequest request,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteAsync(
        int companyId,
        int id,
        string actorUser,
        CancellationToken ct = default);
}

public interface IUserGovernanceLegacyService
{
    Task<Result<UserExpenseTargetSummaryDto>> GetExpenseTargetUserAsync(
        int companyId,
        int userId,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserExpenseComplementDto>>> GetUserExpenseComplementsAsync(
        int companyId,
        int userId,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserExpenseComplementDto>>> SyncUserExpenseConceptsAsync(
        SyncUserExpenseConceptsRequest request,
        CancellationToken ct = default);

    Task<Result<UserExpenseComplementDto>> LinkUserExpenseComplementAsync(
        SaveUserExpenseComplementRequest request,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteUserExpenseComplementAsync(
        int companyId,
        int userId,
        int assignmentId,
        string actorUser,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserLegacyListItemDto>>> ListUsersAsync(
        int companyId,
        string? search,
        string? profileName,
        string? status,
        CancellationToken ct = default);

    Task<Result<UserLegacyV2DetailDto>> GetUserV2DetailAsync(
        int companyId,
        int userId,
        CancellationToken ct = default);

    Task<Result<UserLegacyListItemDto>> SaveUserV1Async(
        SaveUserLegacyV1Request request,
        CancellationToken ct = default);

    Task<Result<UserLegacyV2DetailDto>> SaveUserV2Async(
        SaveUserLegacyV2Request request,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteUserAsync(
        int companyId,
        int userId,
        int? actorUserId,
        string actorUser,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserAlertSettingDto>>> GetUserAlertsAsync(
        int companyId,
        int userId,
        CancellationToken ct = default);

    Task<Result<UserAlertSettingDto>> SaveUserAlertAsync(
        SaveUserAlertSettingRequest request,
        CancellationToken ct = default);

    Task<Result<UserAlertSettingDto>> UpdateUserAlertParamAsync(
        UpdateUserAlertParamRequest request,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserRuleOverrideDto>>> GetUserRulesAsync(
        int companyId,
        int userId,
        CancellationToken ct = default);

    Task<Result<UserRuleOverrideDto>> SaveUserRuleAsync(
        SaveUserRuleOverrideRequest request,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserNotificationChannelDto>>> GetUserNotificationsAsync(
        int companyId,
        int userId,
        CancellationToken ct = default);

    Task<Result<UserNotificationChannelDto>> SaveUserNotificationAsync(
        SaveUserNotificationChannelRequest request,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserAutoReportSubscriptionDto>>> GetUserAutoReportsAsync(
        int companyId,
        int userId,
        CancellationToken ct = default);

    Task<Result<UserAutoReportSubscriptionDto>> AddUserAutoReportAsync(
        AddUserAutoReportSubscriptionRequest request,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteUserAutoReportAsync(
        int companyId,
        int userId,
        int subscriptionId,
        string actorUser,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<DistributorPortalCredentialDto>>> ListDistributorPortalUsersAsync(
        int companyId,
        string? search,
        CancellationToken ct = default);

    Task<Result<DistributorPortalCredentialDto>> SaveDistributorPortalUserAsync(
        SaveDistributorPortalCredentialRequest request,
        CancellationToken ct = default);
}

public interface IVacationIncidentLegacyService
{
    Task<Result<IReadOnlyList<VacationPeriodCatalogDto>>> ListVacationPeriodsAsync(
        int companyId,
        CancellationToken ct = default);

    Task<Result<VacationPeriodCatalogDto>> SaveVacationPeriodAsync(
        SaveVacationPeriodCatalogRequest request,
        CancellationToken ct = default);

    Task<Result<EmployeeVacationInfoDto>> GetEmployeeVacationInfoAsync(
        int companyId,
        int employeeId,
        CancellationToken ct = default);

    Task<Result<EmployeeVacationPeriodBalanceDto>> SaveEmployeePeriodBalanceAsync(
        SaveEmployeeVacationPeriodBalanceRequest request,
        CancellationToken ct = default);

    Task<Result<EmployeeVacationIncidentReportDto>> SaveVacationIncidentAsync(
        SaveEmployeeVacationIncidentRequest request,
        CancellationToken ct = default);

    Task<Result<EmployeeVacationIncidentReportDto>> GetVacationIncidentReportAsync(
        int companyId,
        int vacationRequestId,
        CancellationToken ct = default);

    Task<Result<EmployeeVacationIncidentReportDto>> DeauthorizeVacationIncidentAsync(
        DeauthorizeVacationIncidentRequest request,
        CancellationToken ct = default);
}
