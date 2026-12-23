using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Procurement.Dtos;

namespace Vortex.Application.Features.Procurement.Services;

public interface IProcurementPaymentService
{
    Task<ProcurementPaymentKpisDto> GetKpisAsync(int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<PurchaseOrderAuthorizationDto>> GetAuthorizationsAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<PurchaseOrderAuthorizationDto> CreateAuthorizationAsync(CreatePurchaseOrderAuthorizationRequest request, int companyId, CancellationToken ct = default);
    Task<PurchaseOrderAuthorizationDto> DecideAuthorizationAsync(DecidePurchaseOrderAuthorizationRequest request, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<PurchaseOrderLineItemDto>> GetLineItemsAsync(int purchaseOrderId, int companyId, CancellationToken ct = default);
    Task<PurchaseOrderLineItemDto> CreateLineItemAsync(CreatePurchaseOrderLineItemRequest request, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<InvoicePurchaseOrderLinkDto>> GetInvoiceLinksAsync(int companyId, CancellationToken ct = default);
    Task<InvoicePurchaseOrderLinkDto> LinkInvoiceAsync(LinkInvoicePurchaseOrderRequest request, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<InvoicePartRelationshipDto>> GetInvoicePartsAsync(int companyId, int? invoiceId = null, CancellationToken ct = default);
    Task<InvoicePartRelationshipDto> CreateInvoicePartAsync(CreateInvoicePartRelationshipRequest request, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<PaymentSchedulingBatchDto>> GetPaymentBatchesAsync(int companyId, CancellationToken ct = default);
    Task<PaymentSchedulingBatchDto> CreatePaymentBatchAsync(CreatePaymentSchedulingBatchRequest request, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<PaymentSchedulingItemDto>> GetPaymentItemsAsync(int batchId, int companyId, CancellationToken ct = default);
    Task<PaymentSchedulingItemDto> AddPaymentItemAsync(AddPaymentSchedulingItemRequest request, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<MassivePaymentDisbursementDto>> GetDisbursementsAsync(int companyId, CancellationToken ct = default);
    Task<MassivePaymentDisbursementDto> ExecuteDisbursementAsync(ExecuteMassivePaymentDisbursementRequest request, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<WarehousePurchaseRequisitionDto>> GetRequisitionsAsync(int companyId, CancellationToken ct = default);
    Task<WarehousePurchaseRequisitionDto> CreateRequisitionAsync(CreateWarehousePurchaseRequisitionRequest request, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<GoodsReceiptConfirmationDto>> GetReceiptsAsync(int companyId, CancellationToken ct = default);
    Task<GoodsReceiptConfirmationDto> CreateReceiptAsync(CreateGoodsReceiptConfirmationRequest request, int companyId, CancellationToken ct = default);
    Task<GoodsReceiptConfirmationDto> LiberateReceiptAsync(int receiptId, int companyId, string user, CancellationToken ct = default);
}
