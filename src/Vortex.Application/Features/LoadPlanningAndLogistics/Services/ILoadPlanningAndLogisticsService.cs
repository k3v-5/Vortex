using Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.LoadPlanningAndLogistics.Services;

public interface ILoadPlanningAndLogisticsService
{

    Task<Result<LoadPlanningAndLogisticsKpiDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<LogisticsLoadPlanDto>>> GetLoadPlansAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<LogisticsLoadPlanDto>> GetLoadPlanByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<LogisticsLoadPlanDto>> CreateLoadPlanAsync(CreateLogisticsLoadPlanRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<LogisticsLoadPlanDto>> ValidateAndDispatchLoadPlanAsync(ValidateAndDispatchLoadPlanRequest request, int companyId, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<TransportOrderRequestDto>>> GetTransportOrdersAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<TransportOrderRequestDto>> CreateTransportOrderAsync(CreateTransportOrderRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<TransportOrderRequestDto>> AssignOrderToLoadPlanAsync(int orderId, int loadPlanId, int companyId, string userName, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<CarHaulerMadrinaYardItemDto>>> GetCarHaulersAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? operationalStatus = null, CancellationToken cancellationToken = default);
    Task<Result<CarHaulerMadrinaYardItemDto>> CreateCarHaulerAsync(CreateCarHaulerMadrinaYardItemRequest request, string userName, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<VehicleVinTrackingItemDto>>> GetTrackedVinsAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? vinNumber = null, CancellationToken cancellationToken = default);
    Task<Result<VehicleVinTrackingItemDto>> CreateVehicleVinAsync(CreateVehicleVinTrackingItemRequest request, string userName, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<CargoRiggingEquipmentAssignmentDto>>> GetEquipmentAssignmentsAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<CargoRiggingEquipmentAssignmentDto>> CreateEquipmentAssignmentAsync(CreateCargoRiggingEquipmentAssignmentRequest request, string userName, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<CargoTypeClassificationDto>>> GetCargoClassificationsAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<CargoTypeClassificationDto>> CreateCargoClassificationAsync(CreateCargoTypeClassificationRequest request, string userName, CancellationToken cancellationToken = default);
}
