using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.ProfitSharing.Dtos;

namespace Vortex.Application.Features.ProfitSharing.Services;

public interface IProfitSharingService
{
    Task<Result<ProfitSharingDashboardKpisDto>> GetDashboardKpisAsync(int companyId, int fiscalYear, CancellationToken cancellationToken = default);

    Task<Result<CalculatePtuPreviewResult>> CalculatePtuPreviewAsync(CalculatePtuPreviewRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<ProfitSharingReceiptDto>>> GetReceiptsAsync(int companyId, int fiscalYear, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<ProfitSharingReceiptDto>> GetReceiptByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<ProfitSharingReceiptDto>> CreateReceiptAsync(CreateProfitSharingReceiptRequest request, CancellationToken cancellationToken = default);

    Task<Result<ProfitSharingReceiptDto>> AuthorizeReceiptAsync(AuthorizePtuReceiptRequest request, CancellationToken cancellationToken = default);

    Task<Result<ProfitSharingReceiptDto>> EditReceiptConceptAsync(EditPtuConceptRequest request, CancellationToken cancellationToken = default);

    Task<Result<ProfitSharingReceiptDto>> CancelReceiptAsync(int receiptId, string cancelledBy, string cancelReason, CancellationToken cancellationToken = default);

    Task<Result<List<ProfitSharingMarbeteDto>>> GetMarbetesAsync(int companyId, int fiscalYear, CancellationToken cancellationToken = default);

    Task<Result<ProfitSharingMarbeteDto>> CreateMarbeteAsync(RegisterMarbeteCaptureRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<PayrollProvisionDto>>> GetProvisionsCatalogAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<PayrollProvisionDto>> CreateProvisionAsync(CreatePayrollProvisionRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<PayrollProvisionEntryDto>>> GetProvisionEntriesAsync(int companyId, int fiscalYear, int? month = null, CancellationToken cancellationToken = default);

    Task<Result<List<PayrollProvisionEntryDto>>> PostProvisionMonthlyBatchAsync(PostProvisionMonthlyBatchRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<PayrollEmployerLiabilityDto>>> GetEmployerLiabilitiesAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<PayrollEmployerLiabilityDto>> UpdateEmployerLiabilityAsync(UpsertEmployerLiabilityRequest request, CancellationToken cancellationToken = default);

    Task<Result<DispersePtuTreasuryLayoutResult>> DispersePtuTreasuryLayoutAsync(DispersePtuTreasuryLayoutRequest request, CancellationToken cancellationToken = default);

    Task<Result<ProfitSharingReceiptDto>> StampFiscalReceiptAsync(int receiptId, CancellationToken cancellationToken = default);

    // Sub-lot D-01.188: L1010 brwPTUReporteTimbrado.aspx
    Task<Result<Vortex.Application.Dtos.PtuStampedReportResultLegacyDto>> QueryPtuStampedReportLegacyAsync(int companyId, int? receiptId = null, string? employeeSearch = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? folio = null, string? series = null, string? stampType = "TIMBRADA", string? bankReference = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PtuStampedReportItemLegacyDto>> RecordPtuStampErrorLegacyAsync(Vortex.Application.Dtos.RecordPtuStampErrorLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchPtuReceiptActionResultLegacyDto>> ExecutePtuBatchActionLegacyAsync(Vortex.Application.Dtos.BatchPtuReceiptActionLegacyRequest request, CancellationToken ct = default);
}
