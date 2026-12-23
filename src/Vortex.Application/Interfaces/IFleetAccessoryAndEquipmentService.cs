using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface IFleetAccessoryAndEquipmentService
{
    Task<AccessoryDashboardKpiDto> GetDashboardKpisAsync(long companyId, CancellationToken ct = default);

    Task<PagedResult<FleetAccessorySummaryDto>> GetAccessoriesPagedAsync(
        long companyId,
        FleetAccessoryCategory? category,
        FleetAccessoryStatus? status,
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<FleetAccessorySummaryDto>> GetAccessoryByIdAsync(long companyId, long id, CancellationToken ct = default);

    Task<Result<FleetAccessorySummaryDto>> CreateAccessoryAsync(long companyId, CreateFleetAccessoryRequest request, string user, CancellationToken ct = default);

    Task<Result<FleetAccessorySummaryDto>> UpdateAccessoryAsync(long companyId, long id, UpdateFleetAccessoryRequest request, string user, CancellationToken ct = default);

    Task<Result<bool>> DeleteAccessoryAsync(long companyId, long id, string user, CancellationToken ct = default);

    Task<PagedResult<VehicleAccessoryAssignmentDto>> GetAssignmentsPagedAsync(
        long companyId,
        long? unitId,
        AccessoryAssignmentTargetType? targetType,
        AccessoryAssignmentStatus? status,
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<VehicleAccessoryAssignmentDto>> AssignAccessoryAsync(long companyId, AssignAccessoryRequest request, string user, CancellationToken ct = default);

    Task<Result<AccessoryTransferLogDto>> TransferAccessoryAsync(long companyId, TransferAccessoryRequest request, string user, CancellationToken ct = default);

    Task<Result<AccessoryTransferLogDto>> ReturnAccessoryToWarehouseAsync(long companyId, ReturnAccessoryRequest request, string user, CancellationToken ct = default);

    Task<PagedResult<AccessoryInspectionComplianceDto>> GetInspectionCompliancesPagedAsync(
        long companyId,
        long? unitId,
        string? status,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<AccessoryInspectionComplianceDto>> CreateInspectionComplianceAsync(long companyId, RecordInspectionComplianceRequest request, string user, CancellationToken ct = default);

    Task<VehicleDispatchCheckResultDto> ValidateUnitDispatchComplianceAsync(
        long companyId,
        long unitId,
        bool isRefrigerated,
        bool isHazardous,
        bool isCrossBorderCtpat,
        CancellationToken ct = default);

    Task<PagedResult<AccessoryTransferLogDto>> GetTransferHistoryPagedAsync(
        long companyId,
        long? assignmentId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<IReadOnlyList<EquipmentAssignmentConfigurationDto>> GetEquipmentConfigurationsAsync(
        long companyId,
        long assignmentId,
        CancellationToken ct = default);

    Task<Result<EquipmentAssignmentConfigurationDto>> GetEquipmentConfigurationByIdAsync(
        long companyId,
        long id,
        CancellationToken ct = default);

    Task<Result<EquipmentAssignmentConfigurationDto>> SaveEquipmentConfigurationAsync(
        long companyId,
        SaveEquipmentConfigurationRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteEquipmentConfigurationAsync(
        long companyId,
        long id,
        string user,
        CancellationToken ct = default);

    Task<IReadOnlyList<FleetAccessoryClassificationDto>> GetAccessoryClassificationsAsync(
        long companyId,
        string? kind = null,
        CancellationToken ct = default);

    Task<Result<FleetAccessoryClassificationDto>> GetAccessoryClassificationByIdAsync(
        long companyId,
        long id,
        CancellationToken ct = default);

    Task<Result<FleetAccessoryClassificationDto>> SaveAccessoryClassificationAsync(
        long companyId,
        SaveFleetAccessoryClassificationRequest request,
        string user,
        CancellationToken ct = default);

    Task<Result<string>> DeleteAccessoryClassificationAsync(
        long companyId,
        long id,
        string user,
        CancellationToken ct = default);
}
