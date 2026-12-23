using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Common;
using Vortex.Common.Results;

namespace Vortex.Application.Features.BillingAndSat.Services;

public interface IBillingAndSatPaymentService
{
    Task<Result<BillingAndSatKpiDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CreditDebitNoteDto>>> GetCreditDebitNotesAsync(int companyId, string? noteType = null, CancellationToken cancellationToken = default);
    Task<Result<CreditDebitNoteDto>> CreateCreditDebitNoteAsync(int companyId, CreateCreditDebitNoteCommand command, CancellationToken cancellationToken = default);
    Task<Result<CreditDebitNoteDto>> StampCreditDebitNoteAsync(int companyId, int noteId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<BillingConceptItemDto>>> GetBillingConceptsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<BillingConceptItemDto>> CreateBillingConceptAsync(int companyId, CreateBillingConceptItemCommand command, CancellationToken cancellationToken = default);
    Task<Result<FiscalConceptLegacyDto>> GetBillingConceptByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<FiscalConceptLegacyDto>> SaveBillingConceptLegacyAsync(int companyId, SaveFiscalConceptLegacyCommand command, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBillingConceptLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);
    Task<Result<BillingConceptExternalSystemDto>> AddBillingConceptExternalSystemAsync(int companyId, AddBillingConceptExternalSystemCommand command, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBillingConceptExternalSystemAsync(int companyId, int mappingId, string? user, CancellationToken cancellationToken = default);
    Task<Result<BillingConceptAccountLookupDto>> LookupConceptAccountingAccountLegacyAsync(int companyId, string accountQuery, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<BillingConceptCatalogV3Dto>>> GetBillingConceptCatalogV3Async(int companyId, int? id = null, CancellationToken cancellationToken = default);
    Task<Result<BillingConceptCatalogV3Dto>> SaveBillingConceptCatalogV3Async(SaveBillingConceptCatalogV3Request request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SatPaymentMethodTermDto>>> GetPaymentTermsAsync(int companyId, string? termType = null, CancellationToken cancellationToken = default);
    Task<Result<SatPaymentMethodTermDto>> CreatePaymentTermAsync(int companyId, CreateSatPaymentMethodTermCommand command, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ClientBillingSchedulePolicyDto>>> GetClientPoliciesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<ClientBillingSchedulePolicyDto>> CreateClientPolicyAsync(int companyId, CreateClientBillingSchedulePolicyCommand command, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<FiscalCancellationNoticeDto>>> GetCancellationNoticesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<FiscalCancellationNoticeDto>> CreateCancellationNoticeAsync(int companyId, CreateFiscalCancellationNoticeCommand command, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<InvoiceComplementAttachmentRecordDto>>> GetComplementAttachmentsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<InvoiceComplementAttachmentRecordDto>> CreateComplementAttachmentAsync(int companyId, CreateInvoiceComplementAttachmentCommand command, CancellationToken cancellationToken = default);

    // Sub-lote D-01.53 (abcFormaPago.aspx)
    Task<Result<PaymentMethodLegacyDto>> GetPaymentMethodLegacyByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<PaymentMethodLegacyDto>> SavePaymentMethodLegacyAsync(SavePaymentMethodLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePaymentMethodLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);

    // Sub-lote D-01.83 (abcNotaCreditoCompleto.aspx, abcNotaCreditoCompletoProveedores.aspx)
    Task<Result<CreditNoteAutomaticConceptLegacyDto>> GetCreditNoteAutomaticConceptLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<VendorCreditNoteLegacyDto>>> ListVendorCreditNotesLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<VendorCreditNoteLegacyDto>> GetVendorCreditNoteByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<VendorCreditNoteLegacyDto>> SaveVendorCreditNoteLegacyAsync(SaveVendorCreditNoteLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteVendorCreditNoteLegacyAsync(int companyId, int id, string? user, CancellationToken cancellationToken = default);

    // D-01.108: AbcTipoRelacion (e_TipoRelacion_SAT / Billing.SatRelationTypes)
    Task<Result<IReadOnlyList<SatRelationTypeLegacyDto>>> ListSatRelationTypesLegacyAsync(int companyId, string? fClave = null, string? fDescripcion = null, CancellationToken cancellationToken = default);
    Task<Result<SatRelationTypeLegacyDto>> GetSatRelationTypeLegacyByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<SatRelationTypeLegacyDto>> SaveSatRelationTypeLegacyAsync(int companyId, SaveSatRelationTypeLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSatRelationTypeLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
}
