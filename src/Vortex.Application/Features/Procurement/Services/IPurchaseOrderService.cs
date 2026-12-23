using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Procurement.Services;

public partial interface IPurchaseOrderService
{
    Task<Result<IReadOnlyList<PurchaseOrderSummaryDto>>> ListAsync(int companyId, string? status, CancellationToken cancellationToken = default);
    Task<Result<PurchaseOrderDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<int>> CreateAsync(CreatePurchaseOrderRequest request, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateItemAsync(int orderId, AddPurchaseOrderItemRequest request, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<bool>> AuthorizeAsync(int orderId, string approver, CancellationToken cancellationToken = default);
    Task<Result<bool>> MarkReceivedAsync(int orderId, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<bool>> CancelAsync(int orderId, string reason, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateStatusAsync(int orderId, UpdatePurchaseOrderStatusRequest request, string currentUser, CancellationToken cancellationToken = default);

    // Sub-lote D-01.83 (AbcOrdenDeCompra.aspx)
    Task<Result<Vortex.Application.Dtos.PurchaseOrderRequisitionValidationResultDto>> ValidateRequisitionDateLegacyAsync(Vortex.Application.Dtos.ValidatePurchaseOrderRequisitionDateLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.StockAvailabilityValidationResultDto>> ValidateStockAvailabilityLegacyAsync(Vortex.Application.Dtos.ValidateStockAvailabilityLegacyRequest request, CancellationToken ct = default);

    // Sub-lote D-01.91 (abcPreOrdenCompra.aspx)
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.PurchasePreOrderLegacyDto>>> ListPurchasePreOrdersLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PurchasePreOrderLegacyDto>> GetPurchasePreOrderLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PurchasePreOrderOperationResultDto>> SavePurchasePreOrderHeaderLegacyAsync(int companyId, Vortex.Application.Dtos.SavePurchasePreOrderHeaderLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PurchasePreOrderOperationResultDto>> DeletePurchasePreOrderLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PurchasePreOrderOperationResultDto>> SavePurchasePreOrderItemLegacyAsync(int companyId, Vortex.Application.Dtos.SavePurchasePreOrderItemLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PurchasePreOrderOperationResultDto>> CancelPurchasePreOrderItemLegacyAsync(int companyId, int preOrderId, int itemId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PurchasePreOrderOperationResultDto>> ConvertPurchasePreOrderToOrderLegacyAsync(int companyId, int preOrderId, Vortex.Application.Dtos.ConvertPurchasePreOrderToOrderLegacyRequest request, string user, CancellationToken ct = default);

    // Sub-lot D-01.196: L1058 brwReporteComprasMaster.aspx & L1059 brwReporteComprasProveedor.aspx
    Task<Result<Vortex.Application.Dtos.PurchaseMasterReportResultLegacyDto>> QueryPurchaseMasterReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? timeInterval = null, string? groupBy = null, string? supplierFilter = null, string? excludeSupplierFilter = null, string? productFilter = null, string? excludeProductFilter = null, string? requesterFilter = null, string? excludeRequesterFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplierPurchaseReportResultLegacyDto>> QuerySupplierPurchasesReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? supplierId = null, string? supplierName = null, CancellationToken ct = default);

    // Wave 3 (L1168-L1172, L1203, L1204 Requisiciones/Solicitudes a OC)
    Task<Result<Vortex.Application.Dtos.RequisitionsToPoReportWave03Dto>> QueryRequisitionsToPoWave03Async(int companyId, string? source = "REQUISICION", string? search = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GeneratePoFromRequisitionsWave03Response>> GeneratePoFromRequisitionsWave03Async(int companyId, Vortex.Application.Dtos.GeneratePoFromRequisitionsWave03Request request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PartsRequisitionsReportWave03Dto>> QueryPartsRequisitionsWave03Async(int companyId, string? mode = "REFACCIONES", string? search = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DecidePartsRequisitionWave03Response>> DecidePartsRequisitionWave03Async(int companyId, int requisitionId, Vortex.Application.Dtos.DecidePartsRequisitionWave03Request request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AddRequisitionItemsToPoWave03Response>> AddRequisitionItemsToPoWave03Async(int companyId, Vortex.Application.Dtos.AddRequisitionItemsToPoWave03Request request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WarehouseReqToPoHistoryReportWave03Dto>> QueryWarehouseReqToPoHistoryWave03Async(int companyId, string? search = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);

    // Wave 4 (L1239 brwVencimientoCotizacion.aspx)
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.QuoteExpirationRowWave04Dto>>> GetQuoteExpirationBrowserWave04Async(int companyId, string? status = null, DateTime? cutoffDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.QuoteExpirationActionResultWave04Dto>> DecideQuoteExpirationWave04Async(int companyId, Vortex.Application.Dtos.DecideQuoteExpirationWave04Request request, string user = "system", CancellationToken ct = default);
}
