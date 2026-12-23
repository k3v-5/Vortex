using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IVendorContraReceiptService
{
    Task<Result<VendorContraReceiptDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<PagedResult<VendorContraReceiptDto>> GetContraReceiptsAsync(
        int companyId,
        string? status = null,
        string? search = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<VendorContraReceiptDto>> GetContraReceiptByIdAsync(int id, int companyId, CancellationToken ct = default);

    Task<Result<VendorContraReceiptDto>> CreateContraReceiptAsync(CreateVendorContraReceiptDto dto, CancellationToken ct = default);

    Task<Result<VendorContraReceiptDto>> ApproveContraReceiptAsync(int id, int companyId, string approvedBy, CancellationToken ct = default);

    Task<Result<VendorContraReceiptDto>> CancelContraReceiptAsync(int id, int companyId, string cancelledBy, string cancellationReason, CancellationToken ct = default);

    Task<PagedResult<VendorTaxInvoiceValidationDto>> GetTaxInvoicesAsync(
        int companyId,
        string? search = null,
        bool? onlyUnassigned = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<VendorTaxInvoiceValidationDto>> CreateTaxInvoiceAsync(RegisterVendorTaxInvoiceDto dto, CancellationToken ct = default);

    Task<Result<VendorTaxInvoiceValidationDto>> ValidateInvoiceAgainstSatAndEfosAsync(int invoiceValidationId, int companyId, CancellationToken ct = default);

    Task<PagedResult<DisbursementPaymentBeneficiaryDto>> GetBeneficiariesAsync(
        int companyId,
        string? search = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<DisbursementPaymentBeneficiaryDto>> CreateBeneficiaryAsync(CreateDisbursementPaymentBeneficiaryDto dto, CancellationToken ct = default);

    Task<PagedResult<DiotTaxTransactionRecordDto>> GetDiotRecordsAsync(
        int companyId,
        int? year = null,
        int? month = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<DiotBatchPackageDto>> GenerateDiotBatchFileAsync(GenerateDiotBatchFileDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<PendingPayableInvoiceLegacyDto>>> SearchPendingInvoicesForVendorLegacyAsync(int companyId, int vendorId, CancellationToken ct = default);
    Task<Result<VendorContraReceiptLegacyOperationDto>> SaveVendorContraReceiptHeaderLegacyAsync(SaveVendorContraReceiptHeaderLegacyRequest request, CancellationToken ct = default);
    Task<Result<VendorContraReceiptLegacyOperationDto>> LinkInvoicesToContraReceiptLegacyAsync(BatchInvoicesToContraReceiptLegacyRequest request, CancellationToken ct = default);
    Task<Result<VendorContraReceiptLegacyOperationDto>> UnlinkInvoicesFromContraReceiptLegacyAsync(BatchInvoicesToContraReceiptLegacyRequest request, CancellationToken ct = default);
    Task<Result<VendorContraReceiptDualCurrencyTotalsLegacyDto>> GetDualCurrencyTotalsLegacyAsync(int companyId, int contraReceiptId, CancellationToken ct = default);
    Task<Result<VendorContraReceiptLegacyOperationDto>> UpdateContraReceiptDateIfEnabledLegacyAsync(UpdateContraReceiptDateLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> CancelContraReceiptLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
