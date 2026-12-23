using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface IExtraordinaryExpenseService
{
    Task<Result<ExtraordinaryExpensesSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);
    Task<Result<List<ExtraordinaryExpenseDto>>> GetExpensesAsync(int companyId, ExtraordinaryExpenseStatus? status = null, int? driverId = null, CancellationToken ct = default);
    Task<Result<ExtraordinaryExpenseDto>> GetExpenseByIdAsync(int id, CancellationToken ct = default);
    Task<Result<ExtraordinaryExpenseDto>> CreateExpenseAsync(CreateExtraordinaryExpenseDto dto, CancellationToken ct = default);
    Task<Result<ExtraordinaryExpenseDto>> AuthorizeExpenseAsync(AuthorizeExtraordinaryExpenseDto dto, CancellationToken ct = default);
    Task<Result<int>> ProcessAuthorizeExpensesAsync(BatchAuthorizeExpensesDto dto, CancellationToken ct = default);
    Task<Result<bool>> DeleteExpenseAsync(int id, string user, CancellationToken ct = default);

    Task<Result<List<ManeuverVoucherDto>>> GetManeuverVouchersAsync(int companyId, ExtraordinaryManeuverVoucherStatus? status = null, int? vendorId = null, CancellationToken ct = default);
    Task<Result<ManeuverVoucherDto>> GetManeuverVoucherByIdAsync(int id, CancellationToken ct = default);
    Task<Result<ManeuverVoucherDto>> CreateManeuverVoucherAsync(CreateManeuverVoucherDto dto, CancellationToken ct = default);
    Task<Result<ManeuverVoucherDto>> AuthorizeManeuverVoucherAsync(AuthorizeExtraordinaryManeuverVoucherDto dto, CancellationToken ct = default);
    Task<Result<bool>> CancelManeuverVoucherAsync(int id, string reason, string user, CancellationToken ct = default);

    Task<Result<ExpenseSettlementReceiptDto>> GenerateExpenseReceiptAsync(GenerateExpenseReceiptDto dto, CancellationToken ct = default);
    Task<Result<List<ExpenseSettlementReceiptDto>>> GetExpenseReceiptsAsync(int companyId, int? driverId = null, CancellationToken ct = default);

    Task<Result<List<ManeuverInvoiceReconciliationDto>>> GetReconciliationsAsync(int companyId, int? invoiceId = null, CancellationToken ct = default);
    Task<Result<ManeuverInvoiceReconciliationDto>> ReconcileManeuverWithInvoiceAsync(CreateManeuverReconciliationDto dto, CancellationToken ct = default);

    Task<Result<List<ExpenseConceptCatalogDto>>> GetExpenseConceptsAsync(int companyId, CancellationToken ct = default);
    Task<Result<ExpenseConceptCatalogDto>> UpdateExpenseConceptAsync(SaveExpenseConceptCatalogDto dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExtraordinaryExpenseMassItemDto>>> GetExtraordinaryExpenseMassBatchLegacyAsync(int companyId, string? batchToken = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UploadExtraordinaryExpensesMassLegacyResultDto>> UploadExtraordinaryExpensesMassLegacyAsync(Vortex.Application.Dtos.UploadExtraordinaryExpensesMassLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteExtraordinaryExpenseMassBatchLegacyAsync(int companyId, string batchToken, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteExtraordinaryExpenseMassItemLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // Sub-lot D-01.203: L1103 brwReporteGastosEsxtraordinariosTimbres.aspx & L1104 brwReporteGastosExtraordinarios.aspx
    Task<Result<ExtraordinaryReceiptsStampingReportResultLegacyDto>> QueryExtraordinaryReceiptsStampingReportLegacyAsync(int companyId, int? receiptId = null, string? employeeName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? folio = null, string? stampingStatus = null, CancellationToken ct = default);
    Task<Result<ExtraordinaryReceiptStampingActionResultLegacyDto>> StampOrCancelExtraordinaryPayrollReceiptLegacyAsync(StampOrCancelExtraordinaryReceiptLegacyRequest request, CancellationToken ct = default);
    Task<Result<ExtraordinaryExpensesReportResultLegacyDto>> QueryExtraordinaryExpensesReportLegacyAsync(int companyId, string? driverName = null, string? createdByUser = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? status = null, int? receiptMasterId = null, string? tripOrUnitFilter = null, CancellationToken ct = default);
    Task<Result<ExtraordinaryExpenseReportItemLegacyDto>> SignExtraordinaryExpenseReceiptLegacyAsync(int companyId, int receiptMasterId, string? performedBy = null, CancellationToken ct = default);
}
