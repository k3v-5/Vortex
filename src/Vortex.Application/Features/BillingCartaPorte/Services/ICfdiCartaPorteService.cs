using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.BillingCartaPorte.Dtos;

namespace Vortex.Application.Features.BillingCartaPorte.Services;

public partial interface ICfdiCartaPorteService
{
    Task<Result<PagedResult<CfdiCartaPorteDocumentDto>>> GetCartaPorteDocumentsAsync(
        int companyId,
        string? searchTerm,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<Result<CfdiCartaPorteDocumentDto>> GetCartaPorteDocumentByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<CfdiCartaPorteDocumentDto>> CreateCartaPorteDocumentAsync(
        CreateCfdiCartaPorteRequest request,
        CancellationToken ct = default);

    Task<Result<CfdiCartaPorteDocumentDto>> StampCartaPorteFiscalAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<CfdiCartaPorteCancellationLogDto>> CancelCartaPorteFiscalAsync(
        CancelCartaPorteFiscalRequest request,
        CancellationToken ct = default);

    Task<Result<CartaPortePrintPayload>> GetPrintableRepresentationAsync(
        int companyId,
        int id,
        CancellationToken ct = default);

    Task<Result<PagedResult<CartaPorteInstructionLetterDto>>> GetInstructionLettersAsync(
        int companyId,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<Result<CartaPorteInstructionLetterDto>> CreateInstructionLetterAsync(
        CreateInstructionLetterRequest request,
        CancellationToken ct = default);

    Task<Result<PagedResult<TransitDamageRecordDto>>> GetTransitDamageRecordsAsync(
        int companyId,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<Result<TransitDamageRecordDto>> CreateTransitDamageRecordAsync(
        CreateTransitDamageRecordRequest request,
        CancellationToken ct = default);

    Task<Result<List<TransitDamageCatalogCodeDto>>> GetDamageCatalogCodesAsync(
        CancellationToken ct = default);

    // Sub-lot D-01.194: L1049, L1050 & L1051 CartaPorte Reports
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CartaPortePendingOrCancelledReportItemLegacyDto>>> QueryCancelledPendingCartaPorteLegacyAsync(int companyId, string? clientName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? sortMode = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReleaseCartaPorteFromInvoiceResultLegacyDto>> ReleaseCartaPorteFromInvoiceLegacyAsync(int companyId, int cartaPorteId, string? user = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.OrderWithoutCartaPorteItemLegacyDto>>> QueryOrdersWithoutCartaPorteLegacyAsync(int companyId, bool rebillingMode = false, int? orderId = null, string? assignmentFolio = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateCartaPorteForOrderResultLegacyDto>> GenerateCartaPorteForOrderLegacyAsync(Vortex.Application.Dtos.GenerateCartaPorteForOrderLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ConsolidatedCartaPorteReportResultLegacyDto>> QueryConsolidatedCartaPorteReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? cartaPorteFolio = null, string? clientName = null, string? economicNumber = null, string? operatorName = null, string? status = null, CancellationToken ct = default);
}
