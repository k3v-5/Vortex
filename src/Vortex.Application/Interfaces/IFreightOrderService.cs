using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{

    Task<Result<FreightOrderSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<List<CustomerFreightOrderDto>>> GetOrdersAsync(int companyId, string? filter = null, string? status = null, CancellationToken ct = default);
    Task<Result<CustomerFreightOrderDto>> GetOrderByIdAsync(int id, CancellationToken ct = default);
    Task<Result<List<CustomerFreightOrderDto>>> GetPendingAssignmentOrdersAsync(int companyId, CancellationToken ct = default);
    Task<Result<List<CustomerFreightOrderDto>>> GetPendingDispatchOrdersAsync(int companyId, CancellationToken ct = default);
    Task<Result<List<CustomerFreightOrderDto>>> GetPendingInvoicingOrdersAsync(int companyId, CancellationToken ct = default);

    Task<Result<CustomerFreightOrderDto>> CreateOrderAsync(CreateFreightOrderDto dto, CancellationToken ct = default);
    Task<Result<CustomerFreightOrderDto>> ConfirmOrderAsync(int id, string confirmedByUser, CancellationToken ct = default);
    Task<Result<CustomerFreightOrderDto>> UpdateOrderStatusAsync(UpdateFreightOrderStatusDto dto, CancellationToken ct = default);
    Task<Result<CustomerFreightOrderDto>> AssignToDispatchAsync(AssignFreightOrderToDispatchDto dto, CancellationToken ct = default);
    Task<Result<CustomerFreightOrderDto>> MarkDeliveredAsync(MarkFreightOrderDeliveredDto dto, CancellationToken ct = default);
    Task<Result<CustomerFreightOrderDto>> InvoiceOrderAsync(InvoiceFreightOrderDto dto, CancellationToken ct = default);
    Task<Result<CustomerFreightOrderDto>> CancelOrderAsync(int id, string cancelReason, string cancelledByUser, CancellationToken ct = default);

    Task<Result<List<FreightOrderItemProductDto>>> GetProductsByOrderIdAsync(int freightOrderId, CancellationToken ct = default);
    Task<Result<FreightOrderItemProductDto>> CreateProductAsync(AddFreightOrderProductDto dto, CancellationToken ct = default);
    Task<Result<bool>> DeleteProductAsync(int productId, CancellationToken ct = default);

    Task<Result<List<FreightOrderCommercialChargeDto>>> GetChargesByOrderIdAsync(int freightOrderId, CancellationToken ct = default);
    Task<Result<FreightOrderCommercialChargeDto>> CreateChargeAsync(AddFreightOrderChargeDto dto, CancellationToken ct = default);

    Task<Result<List<FreightOrderAttachmentDto>>> GetAttachmentsByOrderIdAsync(int freightOrderId, CancellationToken ct = default);
    Task<Result<FreightOrderAttachmentDto>> CreateAttachmentAsync(AddFreightOrderAttachmentDto dto, CancellationToken ct = default);

    Task<Result<CustomerFreightOrderDto>> CloneOrderAsync(CloneFreightOrderDto dto, CancellationToken ct = default);
    Task<Result<List<FreightOrderCloningLogDto>>> GetCloningLogsAsync(int companyId, CancellationToken ct = default);

    // Wave 1 (L1114 brwReporteModificarImportePedidos.aspx & L1129 brwReportePedidos.aspx)
    Task<Result<OrderAmountModificationReportResultLegacyDto>> QueryOrderAmountModificationReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? orderId = null, string? customerName = null, string? bookingReference = null, string? containerNumber = null, string? origin = null, string? destination = null, CancellationToken ct = default);
    Task<Result<OrderAmountModificationItemLegacyDto>> ModifyOrderBillingAmountLegacyAsync(ModifyOrderBillingAmountLegacyRequest request, CancellationToken ct = default);
    Task<Result<FreightOrdersOperationalReportResultLegacyDto>> QueryFreightOrdersOperationalReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? orderId = null, string? customerName = null, string? origin = null, string? destination = null, string? status = null, string? unitCode = null, string? trailerCode = null, string? containerNumber = null, string? bookingReference = null, bool? isFullTrip = null, bool? invoicedOnly = null, bool? undispatchedOnly = null, CancellationToken ct = default);
    Task<Result<FreightOrderOperationalReportItemLegacyDto>> SaveOrderDelayObservationLegacyAsync(SaveOrderDelayObservationLegacyRequest request, CancellationToken ct = default);

    // Wave 2 (L1130 brwReportePedidosDesligadosFacturas, L1131 brwReportePedidosDespachadosSinOrdenCompra, L1132 brwReportePedidosSinImportesFacturados)
    Task<Result<UnlinkedInvoiceOrdersReportWave02Dto>> QueryUnlinkedInvoiceOrdersWave02Async(int companyId, int? customerId = null, string? folio = null, string? bitacora = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<LinkOrderToInvoiceWave02Response>> LinkOrderToInvoiceWave02Async(int companyId, LinkOrderToInvoiceWave02Request request, CancellationToken ct = default);
    Task<Result<ReleaseOrderCartaPorteWave02Response>> ReleaseOrderCartaPorteWave02Async(int companyId, ReleaseOrderCartaPorteWave02Request request, CancellationToken ct = default);
    Task<Result<DispatchedOrdersWithoutPoReportWave02Dto>> QueryDispatchedOrdersWithoutPoWave02Async(int companyId, int? customerId = null, string? folio = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<OrdersWithoutInvoicedAmountsReportWave02Dto>> QueryOrdersWithoutInvoicedAmountsWave02Async(int companyId, int? customerId = null, string? folio = null, string? bitacora = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<UpdateOrderInvoicedAmountWave02Response>> UpdateOrderInvoicedAmountWave02Async(int companyId, UpdateOrderInvoicedAmountWave02Request request, CancellationToken ct = default);

    // Wave 3 (L1185 brwSeguimientoDePedidos & L1186 brwSeguimientodeViaje2)
    Task<Result<OrdersTrackingReportWave03Dto>> QueryOrdersTrackingReportWave03Async(int companyId, string? folio = null, string? customerSearch = null, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<TripTrackingV2ReportWave03Dto>> QueryTripTrackingV2ReportWave03Async(int companyId, string? folio = null, string? containerNumber = null, string? status = null, CancellationToken ct = default);
    Task<Result<UpdateTripTrackingLogisticsWave03Response>> UpdateTripTrackingLogisticsWave03Async(int companyId, int orderId, UpdateTripTrackingLogisticsWave03Request request, CancellationToken ct = default);

    // Wave 4 (L1205, L1212, L1221, L1241)
    Task<Result<OrderNewChargeAuthGridResponseDto>> GetOrderNewChargesAuthGridWave04Async(int companyId, int? freightOrderId = null, string? search = null, CancellationToken ct = default);
    Task<Result<OrderNewChargeAuthResultDto>> SubmitOrderNewChargeAuthWave04Async(int companyId, SubmitOrderNewChargeAuthWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<LoadPlanUploadResultWave04Dto>> UploadLoadPlanBatchWave04Async(int companyId, UploadLoadPlanWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<RouteSegmentsBrowserWave04ResponseDto>> GetRouteSegmentsBrowserWave04Async(int companyId, string? search = null, bool? onlyCritical = null, CancellationToken ct = default);
    Task<Result<AssignmentRouteOverviewWave04Dto>> GetAssignmentRouteOverviewWave04Async(int companyId, int bitacoraId, CancellationToken ct = default);
    Task<Result<AssignmentRouteActionResultWave04Dto>> AddAssignmentRouteSegmentWave04Async(int companyId, AddAssignmentRouteSegmentWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<AssignmentRouteActionResultWave04Dto>> DeleteAssignmentRouteSegmentWave04Async(int companyId, int segmentId, string user = "system", CancellationToken ct = default);
    Task<Result<AssignmentRouteActionResultWave04Dto>> DeleteAssignmentRouteTollWave04Async(int companyId, int tollId, string user = "system", CancellationToken ct = default);
    Task<Result<AssignmentRouteActionResultWave04Dto>> UpdateAssignmentOrderTariffWave04Async(int companyId, UpdateAssignmentTariffWave04Request request, string user = "system", CancellationToken ct = default);

    // Wave 7 (L1471, L1494, L1495, L1524)
    Task<Result<IReadOnlyList<OrderAttachmentRowWave07Dto>>> GetOrderAttachmentsWave07Async(int companyId, int freightOrderId, CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> AttachOrDeleteOrderDocumentWave07Async(int companyId, ManageOrderAttachmentWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> LinkOrdersToPreInvoiceOrUsaInvoiceWave07Async(int companyId, LinkOrdersToInvoiceWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> AssignTrailerToFreightOrderWave07Async(int companyId, AssignTrailerToOrderWave07Request request, string user = "system", CancellationToken ct = default);
}
