using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Procurement;

public interface IProcurementService
{
    Task<Result<PurchaseRequisitionDto>> CreateRequisitionAsync(CreatePurchaseRequisitionRequest request, CancellationToken ct = default);
    Task<Result<PurchaseRequisitionDto>> GetRequisitionByIdAsync(int id, CancellationToken ct = default);
    Task<Result<List<PurchaseRequisitionDto>>> GetRequisitionsAsync(int companyId, int? status = null, CancellationToken ct = default);

    Task<Result<VendorQuotationDto>> CreateQuotationAsync(CreateVendorQuotationRequest request, CancellationToken ct = default);
    Task<Result<List<VendorQuotationDto>>> GetQuotationsByRequisitionAsync(int requisitionId, CancellationToken ct = default);
    Task<Result<VendorQuotationDto>> SelectQuotationAsync(SelectVendorQuotationRequest request, CancellationToken ct = default);

    Task<Result<ProcurementOrderDto>> CreatePurchaseOrderAsync(CreateProcurementOrderRequest request, CancellationToken ct = default);
    Task<Result<ProcurementOrderDto>> ConvertRequisitionToOrderAsync(ConvertRequisitionToOrderRequest request, CancellationToken ct = default);
    Task<Result<ProcurementOrderDto>> GetPurchaseOrderByIdAsync(int id, CancellationToken ct = default);
    Task<Result<List<ProcurementOrderDto>>> GetPurchaseOrdersAsync(int companyId, int? status = null, CancellationToken ct = default);
    Task<Result<ProcurementOrderDto>> ApprovePurchaseOrderAsync(ApproveProcurementOrderRequest request, CancellationToken ct = default);

    Task<Result<PurchaseRequisitionDto>> FulfillRequisitionItemsAsync(FulfillRequisitionItemsRequest request, CancellationToken ct = default);
    Task<Result<ProcurementDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<List<VendorQuotationLegacyDto>>> ListVendorQuotationsLegacyAsync(int companyId, int? requisitionId = null, CancellationToken ct = default);
    Task<Result<VendorQuotationLegacyDto>> GetVendorQuotationByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<VendorQuotationLegacyDto>> SaveVendorQuotationLegacyAsync(int companyId, SaveVendorQuotationLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<VendorQuotationLegacyDto>> AuthorizeVendorQuotationLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteVendorQuotationLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
