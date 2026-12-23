using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.AdvancedInventory.Dtos;
using Vortex.Common;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AdvancedInventory.Services;

public interface IAdvancedInventoryService
{

    Task<Result<AdvancedInventoryDashboardKpis>> GetDashboardKpisAsync(int companyId, CancellationToken ct = default);

    Task<PagedResult<PhysicalInventoryAuditDto>> GetPhysicalAuditsAsync(int companyId, int page, int pageSize, string? status = null, int? warehouseId = null, CancellationToken ct = default);
    Task<Result<PhysicalInventoryAuditDto>> GetPhysicalAuditByIdAsync(int companyId, int auditId, CancellationToken ct = default);
    Task<Result<PhysicalInventoryAuditDto>> CreatePhysicalAuditAsync(int companyId, CreatePhysicalInventoryAuditRequest request, CancellationToken ct = default);
    Task<Result<List<PhysicalInventoryDetailDto>>> GetAuditDetailsAsync(int companyId, int auditId, CancellationToken ct = default);
    Task<Result<PhysicalInventoryDetailDto>> CreatePhysicalCountItemAsync(int companyId, RecordPhysicalCountItemRequest request, CancellationToken ct = default);
    Task<Result<PhysicalInventoryAuditDto>> ReconcileAuditAsync(int companyId, ReconcileAuditRequest request, CancellationToken ct = default);
    Task<Result<PhysicalInventoryAuditDto>> ApplyAuditAdjustmentAsync(int companyId, ApplyAuditAdjustmentRequest request, CancellationToken ct = default);

    Task<PagedResult<WarehouseStockTransferDto>> GetStockTransfersAsync(int companyId, int page, int pageSize, string? status = null, CancellationToken ct = default);
    Task<Result<WarehouseStockTransferDto>> GetStockTransferByIdAsync(int companyId, int transferId, CancellationToken ct = default);
    Task<Result<WarehouseStockTransferDto>> CreateStockTransferAsync(int companyId, CreateStockTransferRequest request, CancellationToken ct = default);
    Task<Result<WarehouseStockTransferDto>> ReceiveStockTransferAsync(int companyId, ReceiveStockTransferRequest request, CancellationToken ct = default);

    Task<PagedResult<UreaTransferDispersionDto>> GetUreaDispersionsAsync(int companyId, int page, int pageSize, CancellationToken ct = default);
    Task<Result<UreaTransferDispersionDto>> DispatchUreaAsync(int companyId, DispatchUreaRequest request, CancellationToken ct = default);

    Task<PagedResult<InventoryValuationBatchDto>> GetValuationBatchesAsync(int companyId, int page, int pageSize, CancellationToken ct = default);
    Task<Result<InventoryValuationBatchDto>> ProcessValuationAsync(int companyId, RunInventoryValuationRequest request, CancellationToken ct = default);
    Task<Result<List<InventoryValuationItemDto>>> GetCriticalStockItemsAsync(int companyId, int warehouseId, CancellationToken ct = default);

    Task<PagedResult<WarehouseProductKitDto>> GetProductKitsAsync(int companyId, int page, int pageSize, string? category = null, CancellationToken ct = default);
    Task<Result<WarehouseProductKitDto>> CreateProductKitAsync(int companyId, CreateProductKitRequest request, CancellationToken ct = default);

    Task<PagedResult<WarehouseAdjustmentReceiptDto>> GetAdjustmentReceiptsAsync(int companyId, int page, int pageSize, string? adjustmentType = null, CancellationToken ct = default);
    Task<Result<WarehouseAdjustmentReceiptDto>> CreateAdjustmentReceiptAsync(int companyId, CreateAdjustmentReceiptRequest request, CancellationToken ct = default);

    Task<Result<List<WarehouseEvidenceDocumentDto>>> GetEvidenceDocumentsAsync(int companyId, string entityType, int entityId, CancellationToken ct = default);
    Task<Result<WarehouseEvidenceDocumentDto>> AttachEvidenceDocumentAsync(int companyId, AttachEvidenceDocumentRequest request, CancellationToken ct = default);

    Task<Result<StockReorderSimulationResult>> CalculateStockReorderAsync(int companyId, StockReorderSimulationRequest request, CancellationToken ct = default);

    Task<Result<InventoryMarbeteLookupDto>> LookupMarbeteByTagAsync(int companyId, int tagNumber, int? auditId = null, CancellationToken ct = default);
    Task<Result<CaptureInventoryMarbeteResultDto>> CaptureMarbeteCountAsync(int companyId, CaptureInventoryMarbeteRequest request, CancellationToken ct = default);
}
