using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;

namespace Vortex.Application.Features.ProcurementWorkflow;

public interface IProcurementWorkflowService
{

    Task<List<ProcurementPurchaseOrderDto>> GetPurchaseOrdersAsync(string? status = null, int? vendorId = null, int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementPurchaseOrderDto?> GetPurchaseOrderByIdAsync(int id, int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementPurchaseOrderDto> CreatePurchaseOrderAsync(CreateProcurementWorkflowOrderRequest request, int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementPurchaseOrderDto> AuthorizePurchaseOrderAsync(int id, AuthorizePurchaseOrderRequest request, int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementPurchaseOrderDto> RejectPurchaseOrderAsync(int id, AuthorizePurchaseOrderRequest request, int companyId = 1, CancellationToken cancellationToken = default);

    Task<List<ProcurementPurchaseOrderItemDto>> GetPurchaseOrderItemsAsync(int purchaseOrderId, CancellationToken cancellationToken = default);

    Task<List<ProcurementVendorInvoiceDto>> GetVendorInvoicesAsync(int? purchaseOrderId = null, int? vendorId = null, int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementVendorInvoiceDto> CreateVendorInvoiceAsync(RegisterProcurementInvoiceRequest request, int companyId = 1, CancellationToken cancellationToken = default);

    Task<List<ProcurementPurchasePaymentDto>> GetPurchasePaymentsAsync(int? invoiceId = null, int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementPurchasePaymentDto> RegisterPurchasePaymentAsync(RegisterPurchasePaymentRequest request, int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementPurchasePaymentDto> ConfirmPurchasePaymentAsync(int paymentId, string confirmedBy, int companyId = 1, CancellationToken cancellationToken = default);

    Task<List<ProcurementVendorPriceListDto>> GetVendorPriceListsAsync(int? vendorId = null, int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementVendorPriceListDto> CreateVendorPriceListAsync(CreateVendorPriceListRequest request, int companyId = 1, CancellationToken cancellationToken = default);

    Task<List<ProcurementWarrantyProviderDto>> GetWarrantyProvidersAsync(int companyId = 1, CancellationToken cancellationToken = default);
    Task<ProcurementWarrantyProviderDto> RegisterWarrantyProviderAsync(RegisterWarrantyProviderRequest request, int companyId = 1, CancellationToken cancellationToken = default);

    Task<ProcurementKpiSummaryDto> GetProcurementKpiSummaryAsync(int companyId = 1, CancellationToken cancellationToken = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.WarrantyProviderLegacyDto>>> ListWarrantyProvidersLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WarrantyProviderLegacyDto>> GetWarrantyProviderLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WarrantyProviderLegacyDto>> SaveWarrantyProviderLegacyAsync(Vortex.Application.Dtos.SaveWarrantyProviderLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteWarrantyProviderLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
