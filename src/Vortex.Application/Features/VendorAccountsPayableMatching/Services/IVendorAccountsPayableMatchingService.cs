using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Common;
using Vortex.Common.Results;

namespace Vortex.Application.Features.VendorAccountsPayableMatching.Services
{
    public partial interface IVendorAccountsPayableMatchingService
    {
        Task<Result<PagedResult<VendorPayableInvoiceDto>>> GetInvoicesAsync(
            int companyId,
            int page,
            int pageSize,
            string? status,
            string? vendorSearch,
            DateTime? fromDate,
            DateTime? toDate,
            CancellationToken ct = default);

        Task<Result<VendorPayableInvoiceDto>> GetInvoiceByIdAsync(int id, int companyId, CancellationToken ct = default);

        Task<Result<VendorPayableInvoiceDto>> CreateInvoiceAsync(int companyId, CreateVendorPayableInvoiceRequest request, string username, CancellationToken ct = default);

        Task<Result<VendorPayableInvoiceDto>> ValidateInvoiceAsync(int companyId, ValidateVendorInvoiceRequest request, string username, CancellationToken ct = default);

        Task<Result<VendorPayableTripAssociationDto>> LinkTripAsync(int companyId, LinkTripToInvoiceRequest request, string username, CancellationToken ct = default);

        Task<Result<VendorPayablePurchaseOrderMatchDto>> MatchPurchaseOrderAsync(int companyId, MatchPurchaseOrderRequest request, string username, CancellationToken ct = default);

        Task<Result<VendorPayablePaymentApplicationDto>> ApplyPaymentAsync(int companyId, ApplyPaymentToInvoiceRequest request, string username, CancellationToken ct = default);

        Task<Result<VendorPayableCustomerNettingDto>> CreateCustomerNettingAsync(int companyId, CreateCustomerNettingRequest request, string username, CancellationToken ct = default);

        Task<Result<List<VendorPayableSplitRecordDto>>> SplitInvoiceAsync(int companyId, SplitInvoiceRequest request, string username, CancellationToken ct = default);

        Task<Result<AccountsPayableAgingSummaryDto>> GetAgingSummaryAsync(int companyId, CancellationToken ct = default);

        Task<Result<List<VendorPayableExpenseConceptDto>>> GetExpenseConceptsAsync(int companyId, CancellationToken ct = default);
        Task<Result<VendorPayableExpenseConceptLegacyDto>> GetExpenseConceptByIdLegacyAsync(int id, int companyId, CancellationToken ct = default);
        Task<Result<VendorPayableExpenseConceptLegacyDto>> SaveExpenseConceptLegacyAsync(int companyId, SaveVendorPayableExpenseConceptLegacyRequest request, CancellationToken ct = default);
        Task<Result<string>> DeleteExpenseConceptLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);

        Task<Result<bool>> SeedInitialDataAsync(int companyId, CancellationToken ct = default);

        Task<Result<VendorPurchaseInvoiceLegacyDto>> GetPurchaseInvoiceLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceLegacyDto>> SavePurchaseInvoiceLegacyAsync(SaveVendorPurchaseInvoiceLegacyRequest request, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceLegacyDto>> SavePurchaseInvoiceCostCenterLegacyAsync(SaveVendorPayableCostCenterRequest request, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceLegacyDto>> TogglePurchaseInvoiceDeferredLegacyAsync(int invoiceId, ToggleVendorPayableFlagRequest request, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceLegacyDto>> TogglePurchaseInvoiceNonCreditableLegacyAsync(int invoiceId, ToggleVendorPayableFlagRequest request, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceLegacyDto>> PostOrAuthorizePurchaseInvoiceLegacyAsync(int invoiceId, PostVendorPayablePolicyRequest request, CancellationToken ct = default);
        Task<Result<string>> DeletePurchaseInvoiceLegacyAsync(int companyId, int invoiceId, string? user, CancellationToken ct = default);

        Task<Result<VendorPurchaseInvoiceV2LegacyDto>> GetPurchaseInvoiceV2LegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceV2LegacyDto>> SavePurchaseInvoiceV2LegacyAsync(SavePurchaseInvoiceV2LegacyRequest request, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceV2LegacyDto>> RemovePurchaseInvoiceTaxLegacyAsync(int invoiceId, RemovePurchaseInvoiceTaxLegacyRequest request, CancellationToken ct = default);
        Task<Result<string>> DeletePurchaseInvoiceV2LegacyAsync(int companyId, int invoiceId, string? user, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceV2LegacyDto>> RegeneratePurchaseInvoicePolicyDetailV2Async(int invoiceId, RegeneratePayablePolicyLegacyRequest request, CancellationToken ct = default);
        Task<Result<VendorPurchaseInvoiceV2LegacyDto>> PostPurchaseInvoiceV2PolicyAsync(int invoiceId, PostVendorPayablePolicyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.190: L1023 brwRelacionarFacturaOC.aspx & L1025 brwRelacionFacturasViajesProveedoresE.aspx
        Task<Result<IReadOnlyList<InboundReceiptPoMatchCandidateLegacyDto>>> QueryPendingInboundReceiptsForPoMatchLegacyAsync(int companyId, long? supplierId = null, string? poFolio = null, CancellationToken ct = default);
        Task<Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>> ListInvoiceMatchedReceiptsLegacyAsync(int companyId, int invoiceId, CancellationToken ct = default);
        Task<Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>> BatchMatchInboundReceiptsToInvoiceLegacyAsync(int companyId, BatchMatchInboundReceiptsLegacyRequest request, string username, CancellationToken ct = default);
        Task<Result<string>> UnlinkInboundReceiptMatchLegacyAsync(int companyId, int matchId, string username, CancellationToken ct = default);

        Task<Result<CarrierInvoiceTripAssociationReportLegacyDto>> QueryCarrierTripsForVendorInvoiceLegacyAsync(int companyId, int carrierId, int? invoiceId = null, CancellationToken ct = default);
        Task<Result<CarrierInvoiceTripAssociationReportLegacyDto>> BatchLinkTripsToVendorInvoiceLegacyAsync(int companyId, BatchLinkCarrierTripsInvoiceLegacyRequest request, string username, CancellationToken ct = default);
        Task<Result<CarrierInvoiceTripAssociationReportLegacyDto>> BatchUnlinkTripsFromVendorInvoiceLegacyAsync(int companyId, BatchLinkCarrierTripsInvoiceLegacyRequest request, string username, CancellationToken ct = default);
        Task<Result<string>> SubmitExternalVendorInvoiceForCxpOrAuthLegacyAsync(int companyId, SubmitExternalVendorInvoiceLegacyRequest request, string username, CancellationToken ct = default);
        Task<Result<string>> CancelCarrierTripOrderLegacyAsync(int companyId, int assignmentId, string username, CancellationToken ct = default);

        // Sub-lot D-01.191: L1028 brwRelacionViajeFacturasProveedoresE.aspx
        Task<Result<IReadOnlyList<CarrierTripAuthorizationCandidateLegacyDto>>> QueryTripsForInvoiceAuthorizationLegacyAsync(int companyId, int carrierId, int filterMode = 0, CancellationToken ct = default);
        Task<Result<int>> SendTripsForEvidenceValidationLegacyAsync(int companyId, BatchTripIdsLegacyRequest request, string username, CancellationToken ct = default);
        Task<Result<BatchTripAuthorizationResultLegacyDto>> BatchAuthorizeCarrierTripInvoicesLegacyAsync(int companyId, BatchTripIdsLegacyRequest request, string username, CancellationToken ct = default);

        // Sub-lot D-01.194: L1047 brwReporteCancelaCXP.aspx
        Task<Result<PayableInvoiceCancellationReportResultLegacyDto>> QueryPayableInvoicesForCancellationReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? supplierSearch = null, int? payableInvoiceId = null, string? invoiceFolio = null, string? status = null, CancellationToken ct = default);
        Task<Result<CancelPayableInvoiceResultLegacyDto>> CancelPayableInvoiceWithDateLegacyAsync(CancelPayableInvoiceLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.198: L1074 brwReporteCXPAplicacion.aspx
        Task<Result<CxpPaymentApplicationReportResultLegacyDto>> QueryCxpPaymentApplicationsReportLegacyAsync(int companyId, int? bankLayoutOrVoucherId = null, int? beneficiaryId = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);

        // Sub-lot D-01.202: L1098–L1099 brwReporteFacturasCXP[_2].aspx
        Task<Result<CxpInvoicesReportResultLegacyDto>> QueryCxpInvoicesReportLegacyAsync(int companyId, string? status = null, int? invoiceId = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? serie = null, string? folio = null, string? fiscalUuid = null, int? beneficiaryId = null, string? vendorName = null, string? conceptName = null, string? referenceNote = null, System.DateTime? dueStartDateUtc = null, System.DateTime? dueEndDateUtc = null, CancellationToken ct = default);
        Task<Result<CxpInvoiceReportItemLegacyDto>> DecideVendorSubmittedCxpInvoiceLegacyAsync(DecideVendorSubmittedCxpInvoiceLegacyRequest request, CancellationToken ct = default);
        Task<Result<CxpInvoiceReportItemLegacyDto>> ScheduleCxpInvoicePaymentLegacyAsync(ScheduleCxpPaymentWithAdvanceLegacyRequest request, CancellationToken ct = default);
        Task<Result<GenerateCxpContraReceiptResultLegacyDto>> GenerateCxpBatchContraReceiptLegacyAsync(GenerateCxpContraReceiptLegacyRequest request, CancellationToken ct = default);
        Task<Result<CxpInvoiceCommentsResultLegacyDto>> AddCxpInvoiceCommentLegacyAsync(AddCxpInvoiceCommentLegacyRequest request, CancellationToken ct = default);
        Task<Result<CxpInvoiceCommentsResultLegacyDto>> ListCxpInvoiceCommentsLegacyAsync(int companyId, int invoiceId, CancellationToken ct = default);

        // Sub-lot D-01.203: L1102 brwReporteFacturasProveedor.aspx
        Task<Result<VendorInvoicesComplianceReportResultLegacyDto>> QueryVendorInvoicesComplianceReportLegacyAsync(int companyId, string? fiscalUuid = null, string? folio = null, string? serie = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? vendorRfc = null, string? vendorName = null, string? status = null, bool? hasPdf = null, CancellationToken ct = default);
        Task<Result<VendorInvoiceComplianceActionResultLegacyDto>> ToggleVendorInvoiceApplicableStatusLegacyAsync(ToggleVendorInvoiceApplicableLegacyRequest request, CancellationToken ct = default);

        // Wave 1 (L1128 brwReportePagosComprasConfirmacion.aspx)
        Task<Result<ApPaymentConfirmationsReportResultLegacyDto>> QueryApPaymentConfirmationsReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? confirmationId = null, string? vendorName = null, string? paymentReference = null, CancellationToken ct = default);

        // Wave 4 (L1237 brwValidacionFacturaProveedor.aspx)
        Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.VendorInvoiceValidationRowWave04Dto>>> GetVendorInvoiceValidationGridWave04Async(int companyId, string? status = null, string? search = null, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.VendorInvoiceValidationResultWave04Dto>> DecideVendorInvoiceValidationWave04Async(int companyId, Vortex.Application.Dtos.DecideVendorInvoiceValidationWave04Request request, string user = "system", CancellationToken ct = default);

        // Wave 7 (L1446, L1476, L1506, L1509)
        Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.MaintenanceSupplierRowWave07Dto>>> GetMaintenanceSuppliersBrowserWave07Async(int companyId, string? search = null, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.LegacyPickActionResultWave07Dto>> SaveOrDeleteVendorExternalInvoiceWave07Async(int companyId, Vortex.Application.Dtos.UpsertVendorExternalInvoiceWave07Request request, string user = "system", CancellationToken ct = default);
        Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.VendorCxpApplicationRowWave07Dto>>> GetVendorAdvancesAndCxpApplicationsWave07Async(int companyId, string? status = null, string? search = null, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.LegacyPickActionResultWave07Dto>> ReleaseCxpCreditNoteApplicationWave07Async(int companyId, int invoiceId, string user = "system", CancellationToken ct = default);
    }
}
