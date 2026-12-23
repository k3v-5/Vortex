using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public partial interface IWarehouseInventoryService
{

    Task<WarehouseDashboardSummaryDto> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<List<WarehouseStoreDto>> GetWarehouseStoresAsync(int companyId, CancellationToken ct = default);
    Task<WarehouseStoreDto> GetWarehouseStoreByIdAsync(long id, CancellationToken ct = default);
    Task<WarehouseStoreDto> CreateWarehouseStoreAsync(CreateWarehouseStoreDto request, CancellationToken ct = default);

    Task<List<WarehouseStockItemDto>> GetStockItemsAsync(int companyId, int? warehouseStoreId, string? search, bool? belowReorderPoint, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<WarehouseStockItemDto> CreateOrUpdateStockItemAsync(CreateWarehouseStockItemDto request, CancellationToken ct = default);

    Task<List<WarehouseInboundReceiptDto>> GetInboundReceiptsAsync(int companyId, int? warehouseStoreId, WarehouseInboundStatus? status, string? search, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<WarehouseInboundReceiptDto> GetInboundReceiptByIdAsync(long id, CancellationToken ct = default);
    Task<WarehouseInboundReceiptDto> CreateInboundReceiptAsync(CreateWarehouseInboundReceiptDto request, CancellationToken ct = default);
    Task<WarehouseInboundReceiptDto> ReceiveAndStockInboundReceiptAsync(long id, string inspectedBy, CancellationToken ct = default);

    Task<List<WarehouseOutboundDispatchDto>> GetOutboundDispatchesAsync(int companyId, int? warehouseStoreId, WarehouseDispatchStatus? status, WarehouseDispatchType? dispatchType, string? search, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<WarehouseOutboundDispatchDto> GetOutboundDispatchByIdAsync(long id, CancellationToken ct = default);
    Task<WarehouseOutboundDispatchDto> CreateOutboundDispatchAsync(CreateWarehouseOutboundDispatchDto request, CancellationToken ct = default);
    Task<WarehouseOutboundDispatchDto> DispatchAndRelieveStockAsync(long id, string dispatchedBy, CancellationToken ct = default);

    Task<List<PhysicalInventoryAuditDto>> GetPhysicalAuditsAsync(int companyId, int? warehouseStoreId, PhysicalAuditStatus? status, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<PhysicalInventoryAuditDto> GetPhysicalAuditByIdAsync(long id, CancellationToken ct = default);
    Task<PhysicalInventoryAuditDto> CreatePhysicalAuditAsync(CreatePhysicalInventoryAuditDto request, CancellationToken ct = default);
    Task<PhysicalInventoryAuditDto> ReconcilePhysicalAuditAsync(ReconcilePhysicalAuditDto request, CancellationToken ct = default);

    Task<List<InventoryKardexMovementDto>> GetKardexMovementsAsync(int companyId, int? warehouseStoreId, string? productCode, int pageNumber = 1, int pageSize = 50, CancellationToken ct = default);

    Task<Result<WarehouseKpiSummaryDto>> GetKpiSummaryAsync(long companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WarehouseSummaryDto>>> GetWarehousesAsync(long companyId, bool? activeOnly = null, CancellationToken ct = default);
    Task<Result<WarehouseSummaryDto>> GetWarehouseByIdAsync(long id, CancellationToken ct = default);
    Task<Result<WarehouseSummaryDto>> CreateWarehouseAsync(CreateWarehouseRequest request, CancellationToken ct = default);
    Task<Result<WarehouseSummaryDto>> UpdateWarehouseAsync(UpdateWarehouseRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteWarehouseAsync(long id, long companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WarehouseStockItemDto>>> GetStockItemsAsync(long companyId, long? warehouseId = null, string? search = null, CancellationToken ct = default);
    Task<Result<WarehouseStockItemDto>> GetStockItemDetailAsync(long stockItemId, CancellationToken ct = default);
    Task<Result<WarehouseStockItemDto>> CreateOrUpdateStockItemAsync(CreateOrUpdateStockItemRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WarehouseMovementSummaryDto>>> GetMovementsAsync(
        long companyId,
        WarehouseMovementDocumentType? docType = null,
        WarehouseMovementStatus? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken ct = default);
    Task<Result<WarehouseMovementDetailDto>> GetMovementByIdAsync(long id, CancellationToken ct = default);
    Task<Result<WarehouseMovementDetailDto>> CreateExpressIssueAsync(RegisterExpressIssueRequest request, CancellationToken ct = default);
    Task<Result<WarehouseMovementDetailDto>> CreateReceiptPurchaseOrderAsync(RegisterReceiptPurchaseOrderRequest request, CancellationToken ct = default);
    Task<Result<WarehouseMovementDetailDto>> CreateInterWarehouseTransferAsync(CreateInterWarehouseTransferRequest request, CancellationToken ct = default);
    Task<Result<WarehouseMovementDetailDto>> ConfirmTransferReceiptAsync(ConfirmTransferReceiptRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WarehouseCyclicAuditSummaryDto>>> GetCyclicAuditsAsync(
        long companyId,
        long? warehouseId = null,
        WarehouseCyclicAuditStatus? status = null,
        CancellationToken ct = default);
    Task<Result<WarehouseCyclicAuditDetailDto>> GetCyclicAuditByIdAsync(long id, CancellationToken ct = default);
    Task<Result<WarehouseCyclicAuditDetailDto>> ScheduleCyclicAuditAsync(ScheduleCyclicAuditRequest request, CancellationToken ct = default);
    Task<Result<WarehouseCyclicAuditDetailDto>> CreateCyclicAuditCountsAsync(RecordCyclicAuditCountsRequest request, CancellationToken ct = default);
    Task<Result<WarehouseCyclicAuditDetailDto>> CloseCyclicAuditAsync(CloseCyclicAuditRequest request, CancellationToken ct = default);

    Task<Result<WarehouseReceiptAdjustmentLegacyDto>> SaveWarehouseReceiptAdjustmentLegacyAsync(SaveWarehouseReceiptAdjustmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteWarehouseReceiptAdjustmentLegacyAsync(int companyId, long id, string user, CancellationToken ct = default);
    Task<Result<WarehouseReceiptAdjustmentLegacyDto>> GetWarehouseReceiptAdjustmentByIdLegacyAsync(int companyId, long id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<WarehouseReceiptAdjustmentLegacyDto>>> GetWarehouseReceiptAdjustmentsLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.LegacyWarehouseStockAdjustmentDto>> SaveWarehouseStockAdjustmentLegacyAsync(Vortex.Application.Dtos.LegacyWarehouseStockAdjustmentRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyProductExchangeRateDto>> GetProductExchangeRateLegacyAsync(int companyId, int productId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyWarehouseStockAdjustmentDto>> GetWarehouseStockAdjustmentByIdLegacyAsync(int companyId, long id, CancellationToken ct = default);

    Task<Result<ProductMasterLegacyResultDto>> SaveProductMasterLegacyAsync(SaveProductMasterLegacyRequest request, CancellationToken ct = default);
    Task<Result<ProductMasterLegacyResultDto>> ReactivateProductMasterLegacyAsync(int companyId, int productId, string user, CancellationToken ct = default);
    Task<Result<ProductMasterLegacyRecord>> GetProductMasterByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteProductMasterLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductWarehouseAssignmentDto>>> ListProductWarehousesLegacyAsync(int companyId, int productId, CancellationToken ct = default);
    Task<Result<ProductWarehouseAssignmentDto>> AssignProductWarehouseLegacyAsync(AssignProductWarehouseRequest request, CancellationToken ct = default);
    Task<Result<string>> UnassignProductWarehouseLegacyAsync(int companyId, int productId, int warehouseId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductBarcodeLegacyDto>>> ListProductBarcodesLegacyAsync(int companyId, int productId, CancellationToken ct = default);
    Task<Result<ProductBarcodeLegacyDto>> AddProductBarcodeLegacyAsync(AddProductBarcodeLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteProductBarcodeLegacyAsync(int companyId, int barcodeId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductTaxAssignmentLegacyDto>>> ListProductTaxesLegacyAsync(int companyId, int productId, CancellationToken ct = default);
    Task<Result<ProductTaxAssignmentLegacyDto>> AddProductTaxLegacyAsync(AddProductTaxAssignmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteProductTaxLegacyAsync(int companyId, int assignmentId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CyclicAuditSessionLegacyRowDto>>> GetCyclicAuditSessionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<string>> StartCyclicAuditCountLegacyAsync(StartCyclicAuditCountLegacyRequest request, CancellationToken ct = default);
    Task<Result<CyclicAuditDetailHeaderLegacyDto>> GetCyclicAuditDetailLegacyAsync(int companyId, long auditId, bool onlyPending = false, bool onlyDifferences = false, CancellationToken ct = default);
    Task<Result<CyclicAuditDetailLineLegacyDto>> UpdateCyclicAuditSingleLineLegacyAsync(UpdateCyclicAuditSingleLineLegacyRequest request, CancellationToken ct = default);
    Task<Result<CyclicAuditDetailHeaderLegacyDto>> BulkImportCyclicAuditCountsLegacyAsync(BulkImportCyclicAuditCountsLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> CloseCyclicAuditLegacyAsync(CloseCyclicAuditLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CyclicAuditDetailLineLegacyDto>>> ExportCyclicAuditLinesLegacyAsync(int companyId, long auditId, bool onlyPending = false, bool isClosingReport = false, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CyclicAuditProductCardPdfItemDto>>> GenerateCyclicAuditProductCardsPdfLegacyAsync(int companyId, long auditId, IReadOnlyList<long>? lineIds = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<WarehouseAdjustmentProductRowDto>>> ListWarehouseAdjustmentProductsLegacyAsync(int companyId, string? code = null, string? name = null, CancellationToken ct = default);
    Task<Result<WarehouseProductAuthorizationResultDto>> AuthorizeWarehouseAdjustmentProductLegacyAsync(int companyId, int productId, string actor, CancellationToken ct = default);
    Task<Result<WarehouseProductAuthorizationResultDto>> RejectWarehouseAdjustmentProductLegacyAsync(int companyId, int productId, string actor, CancellationToken ct = default);

    // Sub-lot D-01.186: L998 brwProductoCodigoBarras.aspx & L999 brwProductosAlmacenesGeneral.aspx
    Task<Result<IReadOnlyList<ProductFamilyOptionLegacyDto>>> ListProductBarcodeFamiliesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductBarcodeSearchItemLegacyDto>>> SearchProductBarcodesLegacyAsync(int companyId, string? code = null, string? partNo = null, string? description = null, string? familyName = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductBarcodeLabelItemLegacyDto>>> GenerateProductBarcodeLabelsLegacyAsync(int companyId, IReadOnlyList<int> productIds, CancellationToken ct = default);
    Task<Result<IReadOnlyList<GeneralWarehouseStockItemLegacyDto>>> QueryGeneralWarehouseStockLegacyAsync(int companyId, int? productId = null, int? warehouseId = null, string? warehouseName = null, CancellationToken ct = default);

    // Sub-lot D-01.189: L1016 brwRefaccionesAsociadasAFactura.aspx
    Task<Result<IReadOnlyList<InvoiceSparePartCatalogItemLegacyDto>>> QueryInvoiceSparePartsCatalogLegacyAsync(int companyId, string? code = null, string? partName = null, string? warehouseCode = null, bool onlyWithStock = true, CancellationToken ct = default);
    Task<Result<IReadOnlyList<InvoiceAssociatedPartItemLegacyDto>>> ListInvoiceAssociatedPartsLegacyAsync(int companyId, int invoiceMasterId, CancellationToken ct = default);
    Task<Result<InvoiceAssociatedPartItemLegacyDto>> AddPartToInvoiceLegacyAsync(AddInvoiceAssociatedPartLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> RemovePartFromInvoiceLegacyAsync(RemoveInvoiceAssociatedPartLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.199: L1080 brwReportedeReorden.aspx
    Task<Result<IReadOnlyList<ReorderPointItemLegacyDto>>> QueryReorderPointReportLegacyAsync(int companyId, string? productFilter = null, decimal? maxCurrentStock = null, bool onlyNegativeStock = false, CancellationToken ct = default);
    Task<Result<GenerateReorderRequisitionResultLegacyDto>> GenerateReorderRequisitionLegacyAsync(GenerateReorderRequisitionLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.200: L1084 brwReporteEntradaAlmacen.aspx & L1087 brwReporteExistenciaPorAlmacen.aspx
    Task<Result<WarehouseInboundReportResultLegacyDto>> QueryWarehouseInboundReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, long? receiptId = null, string? purchaseOrderFolio = null, string? supplierName = null, string? productCode = null, string? partDescription = null, long? warehouseStoreId = null, CancellationToken ct = default);
    Task<Result<WarehouseStockByWarehouseReportResultLegacyDto>> QueryWarehouseStockByWarehouseReportLegacyAsync(int companyId, string? productDescription = null, string? productCode = null, string? warehouseCode = null, string? binLocation = null, string? aisle = null, string? rack = null, string? shelf = null, string? familyCategory = null, CancellationToken ct = default);

    // Wave 2 (L1140 brwReporteRequisicionesPorUsuario.aspx)
    Task<Result<RequisitionsByUserReportWave02Dto>> QueryRequisitionsByUserWave02Async(int companyId, string? mode = "SOLICITADOS", string? requestedBy = null, string? articleSearch = null, string? destination = null, long? requisitionId = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);

    // Wave 3 (L1183 brwSalidaAlmacen & L1184 brwSalidaAlmacenMaster)
    Task<Result<WarehouseOutboundReportWave03Dto>> QueryWarehouseOutboundReportWave03Async(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? unitCode = null, string? requestedBy = null, string? status = null, CancellationToken ct = default);
    Task<Result<WarehouseOutboundMasterReportWave03Dto>> QueryWarehouseOutboundMasterReportWave03Async(int companyId, string? groupBy = "UNIT", DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);

    // Wave 4 (L1213, L1224, L1226, L1238)
    Task<Result<IReadOnlyList<FulfillRequisitionBrowserRowWave04Dto>>> GetRequisitionsToFulfillWave04Async(int companyId, int? warehouseId = null, string? status = null, CancellationToken ct = default);
    Task<Result<FulfillRequisitionResultWave04Dto>> FulfillRequisitionWave04Async(int companyId, FulfillRequisitionWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<InterWarehouseTransferRowWave04Dto>>> GetInterWarehouseTransfersWave04Async(int companyId, int? sourceWarehouseId = null, int? destinationWarehouseId = null, string? status = null, CancellationToken ct = default);
    Task<Result<InterWarehouseTransferResultWave04Dto>> CreateInterWarehouseTransferWave04Async(int companyId, CreateInterWarehouseTransferWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<InventoryValuationResponseWave04Dto>> GetInventoryValuationWave04Async(int companyId, long? warehouseId = null, string? category = null, string? search = null, CancellationToken ct = default);
}
