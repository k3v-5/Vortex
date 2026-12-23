using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.CreditNotesAndRep.Interfaces;

public partial interface ICreditNoteAndRepService
{
    Task<Result<PagedResult<CreditNoteSummaryDto>>> GetCreditNotesAsync(
        int companyId,
        int page,
        int pageSize,
        string? search,
        CreditNoteStatus? status,
        CancellationToken ct = default);

    Task<Result<CreditNoteDetailDto>> GetCreditNoteByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<Result<CreditNoteSummaryDto>> CreateCreditNoteAsync(
        CreateCreditNoteCommand command,
        CancellationToken ct = default);

    Task<Result<CreditNoteSummaryDto>> AuthorizeCreditNoteAsync(
        AuthorizeCreditNoteCommand command,
        CancellationToken ct = default);

    Task<Result<StampCreditNoteResultDto>> StampCreditNoteAsync(
        StampCreditNoteCommand command,
        CancellationToken ct = default);

    Task<Result<CreditNoteApplicationResultDto>> ApplyCreditNoteToInvoiceAsync(
        ApplyCreditNoteToInvoiceCommand command,
        CancellationToken ct = default);

    Task<Result<bool>> CancelCreditNoteApplicationAsync(
        int applicationId,
        string? user,
        CancellationToken ct = default);

    Task<Result<PagedResult<PaymentReceiptSummaryDto>>> GetPaymentReceiptsAsync(
        int companyId,
        int page,
        int pageSize,
        string? search,
        PaymentReceiptStatus? status,
        CancellationToken ct = default);

    Task<Result<PaymentReceiptDetailDto>> GetPaymentReceiptByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<Result<PaymentReceiptSummaryDto>> CreatePaymentReceiptAsync(
        CreatePaymentReceiptCommand command,
        CancellationToken ct = default);

    Task<Result<StampPaymentReceiptResultDto>> StampPaymentReceiptAsync(
        StampPaymentReceiptCommand command,
        CancellationToken ct = default);

    Task<Result<bool>> CancelPaymentReceiptApplicationAsync(
        int receiptDocRelatedId,
        string? user,
        CancellationToken ct = default);

    Task<Result<bool>> CancelPaymentReceiptAsync(
        int paymentReceiptId,
        string? user,
        CancellationToken ct = default);

    Task<Result<PagedResult<CollectionForecastItemDto>>> GetCollectionForecastAsync(
        int companyId,
        int page,
        int pageSize,
        string? search,
        CollectionForecastRiskLevel? riskLevel,
        CancellationToken ct = default);

    Task<Result<CreditNotesAndRepStatsDto>> GetStatsAsync(
        int companyId,
        CancellationToken ct = default);

    // Wave 1 (L1124 brwReporteNotasDeCredito.aspx)
    Task<Result<Vortex.Application.Dtos.CreditNotesReportResultLegacyDto>> QueryCreditNotesReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? customerName = null,
        string? serie = null,
        string? folio = null,
        string? status = null,
        CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.RebuildCreditNotePdfManifestResultLegacyDto>> RebuildCreditNotePdfManifestLegacyAsync(
        int companyId,
        int creditNoteId,
        string? performedBy = null,
        CancellationToken ct = default);
}
