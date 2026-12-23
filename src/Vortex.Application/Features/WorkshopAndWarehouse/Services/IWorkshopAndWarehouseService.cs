using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.WorkshopAndWarehouse.DTOs;
using Vortex.Common;
using Vortex.Common.Results;

namespace Vortex.Application.Features.WorkshopAndWarehouse.Services;

public interface IWorkshopAndWarehouseService
{

    Task<Result<WorkshopWorkOrderDto>> CreateWorkOrderAsync(CreateWorkshopWorkOrderPayload payload, int companyId, CancellationToken cancellationToken = default);
    Task<Result<WorkshopWorkOrderDto>> CompleteWorkOrderAsync(int workOrderId, string resolutionNotes, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<WorkshopWorkOrderDto>>> GetWorkOrdersAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<WorkshopWorkOrderDto>> GetWorkOrderByIdAsync(int workOrderId, int companyId, CancellationToken cancellationToken = default);

    Task<Result<WorkOrderPartRequisitionDto>> RequestPartForWorkOrderAsync(CreatePartRequisitionPayload payload, int companyId, CancellationToken cancellationToken = default);
    Task<Result<WorkOrderPartRequisitionDto>> DispatchPartRequisitionAsync(int requisitionId, decimal quantityToDispatch, string dispatchedBy, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<WorkOrderPartRequisitionDto>>> GetPartRequisitionsByWorkOrderAsync(int workOrderId, int companyId, CancellationToken cancellationToken = default);

    Task<Result<MechanicLaborActionDto>> CreateMechanicActionAsync(CreateMechanicLaborActionPayload payload, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<MechanicLaborActionDto>>> GetMechanicActionsByWorkOrderAsync(int workOrderId, int companyId, CancellationToken cancellationToken = default);

    Task<Result<WarehouseStorageLocationDto>> CreateWarehouseLocationAsync(CreateWarehouseStorageLocationPayload payload, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<WarehouseStorageLocationDto>>> GetWarehouseLocationsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<CatalogPartProductItemDto>> CreatePartProductAsync(CreateCatalogPartProductPayload payload, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CatalogPartProductItemDto>>> GetCatalogPartsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<PreconfiguredMaintenanceKitDto>> CreateMaintenanceKitAsync(CreateMaintenanceKitPayload payload, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<PreconfiguredMaintenanceKitDto>>> GetMaintenanceKitsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<WorkshopAndWarehouseKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);
}
