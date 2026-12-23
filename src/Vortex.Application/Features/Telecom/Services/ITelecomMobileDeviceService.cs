using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.Telecom.DTOs;


namespace Vortex.Application.Features.Telecom.Services;

public interface ITelecomMobileDeviceService
{
    Task<Result<TelecomSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelecomAccountDto>>> GetAccountsAsync(CancellationToken cancellationToken = default);
    Task<Result<TelecomAccountDto>> CreateOrUpdateAccountAsync(CreateOrUpdateTelecomAccountPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelecomDataPlanDto>>> GetDataPlansAsync(int? accountId = null, CancellationToken cancellationToken = default);
    Task<Result<TelecomDataPlanDto>> CreateOrUpdateDataPlanAsync(CreateOrUpdateTelecomDataPlanPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelecomMobileDeviceDto>>> GetDevicesAsync(string? status = null, string? search = null, CancellationToken cancellationToken = default);
    Task<Result<TelecomMobileDeviceDto>> GetDeviceByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<TelecomMobileDeviceDto>> CreateOrUpdateDeviceAsync(CreateOrUpdateTelecomMobileDevicePayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelecomSimCardDto>>> GetSimCardsAsync(string? status = null, string? search = null, CancellationToken cancellationToken = default);
    Task<Result<TelecomSimCardDto>> CreateOrUpdateSimCardAsync(CreateOrUpdateTelecomSimCardPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelecomAccessoryDto>>> GetAccessoriesAsync(CancellationToken cancellationToken = default);
    Task<Result<TelecomAccessoryDto>> CreateOrUpdateAccessoryAsync(CreateOrUpdateTelecomAccessoryPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelecomAssignmentDto>>> GetAssignmentsAsync(string? status = null, string? search = null, CancellationToken cancellationToken = default);
    Task<Result<TelecomAssignmentDto>> AssignTerminalAsync(AssignTelecomTerminalPayload payload, string user, CancellationToken cancellationToken = default);
    Task<Result<TelecomAssignmentDto>> ReturnTerminalAsync(ReturnTelecomTerminalPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelecomBusinessLineDto>>> GetBusinessLinesAsync(CancellationToken cancellationToken = default);
    Task<Result<TelecomBusinessLineDto>> CreateOrUpdateBusinessLineAsync(CreateOrUpdateTelecomBusinessLinePayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelecomMobileAppAccessDto>>> GetAppAccessesAsync(CancellationToken cancellationToken = default);
    Task<Result<TelecomMobileAppAccessDto>> ConfigureAppAccessAsync(ConfigureTelecomMobileAppAccessPayload payload, string user, CancellationToken cancellationToken = default);
    Task<Result<bool>> ValidateAppLoginAsync(string username, string incomingImei, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.BusinessLineOwnerLegacyOptionDto>>> GetBusinessLineOwnersLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.BusinessLineLegacyDto>>> ListBusinessLinesLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.BusinessLineLegacyDto>> GetBusinessLineByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.BusinessLineLegacyDto>> SaveBusinessLineLegacyAsync(int companyId, Vortex.Application.Dtos.SaveBusinessLineLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBusinessLineLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.BusinessSubLinesCatalogLegacyDto>> ListBusinessSubLinesLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.BusinessSubLineLegacyDto>> GetBusinessSubLineByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SaveBusinessSubLineLegacyResultDto>> SaveBusinessSubLineLegacyAsync(int companyId, Vortex.Application.Dtos.SaveBusinessSubLineLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBusinessSubLineLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.VortexMobileAccessDetailLegacyDto>>> ListVortexMobileAccessesLegacyAsync(int companyId, bool? onlyActive = null, string? search = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.VortexMobileAccessDetailLegacyDto>> GetVortexMobileAccessByWorkerLegacyAsync(int companyId, int workerId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.VortexMobileAccessDetailLegacyDto>> SaveVortexMobileAccessLegacyAsync(Vortex.Application.Dtos.SaveVortexMobileAccessLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.RegenerateMobileTokenResultDto>> RegenerateVortexMobileTokenLegacyAsync(int companyId, int workerId, string? user = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.UnlinkMobileDeviceResultDto>> UnlinkVortexMobileDeviceLegacyAsync(int companyId, int workerId, string? user = null, CancellationToken cancellationToken = default);
}
