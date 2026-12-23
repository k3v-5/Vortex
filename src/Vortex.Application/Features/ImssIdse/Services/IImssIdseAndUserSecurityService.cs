using Vortex.Application.Features.ImssIdse.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ImssIdse.Services;

public interface IImssIdseAndUserSecurityService
{
    Task<Result<ImssIdseSummaryKpiDto>> GetImssIdseSummaryKpiAsync(int companyId, CancellationToken ct = default);

    Task<Result<PagedResult<ImssAfiliatoryMovementDto>>> GetAfiliatoryMovementsPagedAsync(
        int companyId,
        string? movementType,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<Result<ImssAfiliatoryMovementDto>> CreateAfiliatoryMovementAsync(
        RegisterAfiliatoryMovementRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<ImssIdseBatchResultDto>> GenerateDispmagBatchAsync(
        GenerateDispmagBatchRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<PagedResult<ImssIdseBatchResultDto>>> GetBatchHeadersPagedAsync(
        int companyId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<Result<ImssIdseBatchResultDto>> GetBatchByIdAsync(int id, CancellationToken ct = default);

    Task<Result<PagedResult<AppUserDto>>> GetAppUsersPagedAsync(
        int companyId,
        string? role,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<Result<AppUserDto>> GetAppUserByIdAsync(int id, CancellationToken ct = default);

    Task<Result<AppUserDto>> CreateOrUpdateAppUserAsync(
        CreateOrUpdateAppUserRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<bool>> ToggleUserActiveStatusAsync(int id, string user, CancellationToken ct = default);

    Task<Result<PagedResult<UserAutomaticReportScheduleDto>>> GetUserReportSchedulesPagedAsync(
        int companyId,
        int? userId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<Result<UserAutomaticReportScheduleDto>> CreateReportScheduleAsync(
        CreateReportScheduleRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<List<UserOperationalKpiMetricDto>>> GetUserOperationalKpisAsync(
        int companyId,
        string period,
        CancellationToken ct = default);

    Task<Result<List<MonthlyCollectionCutoffDto>>> GetMonthlyCollectionCutoffAsync(
        int companyId,
        string period,
        CancellationToken ct = default);

    Task<Result<PagedResult<GenericReportExecutionDto>>> GetGenericReportExecutionsPagedAsync(
        int companyId,
        string? reportKey,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<Result<GenericReportExecutionDto>> LogGenericReportExecutionAsync(
        int companyId,
        string reportKey,
        string reportName,
        string user,
        string format,
        CancellationToken ct = default);
}
