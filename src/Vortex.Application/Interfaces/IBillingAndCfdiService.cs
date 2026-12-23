using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces
{
    public interface IBillingAndCfdiService
    {
        Task<Result<BillingKpisSummaryDto>> GetBillingKpisAsync(long companyId);

        Task<Result<PagedResult<CfdiBillingDocumentSummaryDto>>> GetCfdiDocumentsAsync(
            long companyId, string? tipoComprobante, string? estadoTimbrado, string? searchTerm, int page, int pageSize);
        Task<Result<CfdiBillingDocumentDetailDto>> GetCfdiDocumentByIdAsync(long id);
        Task<Result<CfdiBillingDocumentDetailDto>> CreateCfdiDocumentAsync(CreateCfdiDocumentRequest request);
        Task<Result<CfdiBillingDocumentDetailDto>> StampCfdiDocumentAsync(long id, string performedBy);

        Task<Result<PagedResult<CfdiCartaPorteSupplementDto>>> GetCartaPorteSupplementsAsync(
            long companyId, string? searchTerm, int page, int pageSize);
        Task<Result<CfdiCartaPorteSupplementDto>> GetCartaPorteByIdAsync(long id);
        Task<Result<CfdiCartaPorteSupplementDto>> CreateCartaPorteAsync(CreateCartaPorteRequest request);
        Task<Result<CfdiCartaPorteSupplementDto>> StampCartaPorteAsync(long cartaPorteId, string performedBy);

        Task<Result<PagedResult<CfdiRetentionPaymentSummaryDto>>> GetRetentionPaymentsAsync(
            long companyId, int? ejercicio, string? cveRetenc, int page, int pageSize);
        Task<Result<CfdiRetentionPaymentSummaryDto>> GetRetentionPaymentByIdAsync(long id);
        Task<Result<CfdiRetentionPaymentSummaryDto>> CreateRetentionPaymentAsync(CreateRetentionPaymentRequest request);
        Task<Result<CfdiRetentionPaymentSummaryDto>> StampRetentionPaymentAsync(long id, string performedBy);

        Task<Result<PagedResult<CfdiCancellationRequestDto>>> GetCancellationRequestsAsync(
            long companyId, string? estatus, int page, int pageSize);
        Task<Result<CfdiCancellationRequestDto>> CreateCancellationRequestAsync(CreateCancellationRequest request);
        Task<Result<CfdiCancellationRequestDto>> ProcessSatCancellationResponseAsync(
            long requestId, string estatusSat, string? acuseXml, string? rejectReason);

        Task<Result<List<CfdiCatalogUsoDto>>> GetUsoCfdiCatalogAsync();
        Task<Result<CfdiCatalogUsoDto>> GetUsoCfdiByIdAsync(long id);

        Task<Result<RetentionPaymentLegacyCatalogsDto>> GetRetentionLegacyCatalogsAsync(int companyId, CancellationToken ct = default);
        Task<Result<RetentionPaymentLegacyDetailDto>> GetRetentionLegacyByIdAsync(int companyId, long id, CancellationToken ct = default);
        Task<Result<RetentionPaymentLegacyDetailDto>> SaveRetentionHeaderLegacyAsync(int companyId, SaveRetentionHeaderLegacyRequest request, string user, CancellationToken ct = default);
        Task<Result<RetentionPaymentDetailLineDto>> SaveRetentionDetailLineLegacyAsync(int companyId, AddRetentionDetailLineRequest request, string user, CancellationToken ct = default);
        Task<Result<string>> DeleteRetentionDetailLineLegacyAsync(int companyId, int detailId, string user, CancellationToken ct = default);
        Task<Result<RetentionDividendComplementDto>> SaveRetentionDividendComplementLegacyAsync(int companyId, SaveRetentionDividendComplementRequest request, string user, CancellationToken ct = default);
        Task<Result<RetentionPaymentLegacyDetailDto>> StampOrRebuildRetentionPdfLegacyAsync(int companyId, long retentionId, bool rebuildPdfOnly, string user, CancellationToken ct = default);
        Task<Result<string>> DeleteRetentionLegacyAsync(int companyId, long retentionId, bool cancelDividendOnly, string user, CancellationToken ct = default);

        Task<Result<IReadOnlyList<DocumentFolioSeriesTypeTemplateDto>>> GetDocumentSeriesTemplatesLegacyAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<DocumentFolioSeriesLegacyDto>>> ListDocumentSeriesLegacyAsync(int companyId, string? seriesType = null, CancellationToken ct = default);
        Task<Result<DocumentFolioSeriesLegacyDto>> GetDocumentSeriesLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
        Task<Result<SaveDocumentFolioSeriesLegacyResultDto>> SaveDocumentSeriesLegacyAsync(SaveDocumentFolioSeriesLegacyRequest request, CancellationToken ct = default);
        Task<Result<string>> DeleteDocumentSeriesLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
        Task<Result<DocumentFolioSeriesLogoLegacyDto>> GetDocumentSeriesLogoLegacyAsync(int companyId, int seriesId, CancellationToken ct = default);
        Task<Result<DocumentFolioSeriesLogoLegacyDto>> SaveDocumentSeriesLogoLegacyAsync(int seriesId, SaveDocumentFolioSeriesLogoLegacyRequest request, CancellationToken ct = default);
        Task<Result<string>> DeleteDocumentSeriesLogoLegacyAsync(int companyId, int seriesId, string user, CancellationToken ct = default);

        // Sub-lot D-01.130 Parity (L664: brwAutorizarFacturasProveedor.aspx)
        Task<Result<List<VendorInvoiceApprovalItemDto>>> SearchVendorInvoicesForAuthorizationAsync(VendorInvoiceSearchFilterDto filter, CancellationToken ct = default);
        Task<Result<AuthorizeVendorInvoiceBatchResponse>> AuthorizeVendorInvoiceBatchAsync(AuthorizeVendorInvoiceBatchRequest request, CancellationToken ct = default);

        // Sub-lot D-01.131 Parity (L673: brwAñadirQuitarPedidoToFactura.aspx)
        Task<Result<Vortex.Application.Dtos.InvoiceCustomerNameDto>> GetInvoiceCustomerNameAsync(int invoiceId, CancellationToken ct = default);
        Task<Result<List<Vortex.Application.Dtos.FreightOrderInvoiceCandidateItemDto>>> GetFreightOrderCandidatesAsync(Vortex.Application.Dtos.FreightOrderInvoiceCandidateFilterRequestDto request, CancellationToken ct = default);
        Task<Result<string>> AttachOrderToInvoiceAsync(Vortex.Application.Dtos.AttachOrderToInvoiceRequestDto request, CancellationToken ct = default);
        Task<Result<string>> DetachOrderFromInvoiceAsync(Vortex.Application.Dtos.DetachOrderFromInvoiceRequestDto request, CancellationToken ct = default);

        // Sub-lot D-01.133 Parity (L680: brwBandejaCorreoDetalle.aspx)
        Task<Result<List<Vortex.Application.Dtos.EmailOutboxItemDto>>> GetEmailOutboxDetailsAsync(Vortex.Application.Dtos.EmailOutboxFilterRequest request, CancellationToken ct = default);
        Task<Result<bool>> AttachFileToEmailAsync(Vortex.Application.Dtos.AttachFileToEmailRequest request, CancellationToken ct = default);
        Task<Result<bool>> MarkEmailAsReadAsync(Vortex.Application.Dtos.MarkEmailAsReadRequest request, CancellationToken ct = default);

        // Sub-lot D-01.135 Parity (L694: brwCancelaCFDIEstatusSAT.aspx & L697: brwCancelacionCFDI.aspx)
        Task<Result<List<Vortex.Application.Dtos.SatCfdiCancellationSyncDto>>> GetSatCfdiCancellationSyncListAsync(Vortex.Application.Dtos.SatCfdiCancellationFilterRequest request, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.SatCfdiCancellationSyncDto>> SyncSatCfdiStatusAsync(Vortex.Application.Dtos.SyncSatCfdiStatusRequest request, CancellationToken ct = default);
        Task<Result<bool>> ReactivateSatCfdiInvoiceAsync(Vortex.Application.Dtos.ReactivateSatCfdiInvoiceRequest request, CancellationToken ct = default);
        Task<Result<List<Vortex.Application.Dtos.InvoiceCancellationWorkflowDto>>> GetInvoiceCancellationWorkflowsAsync(Vortex.Application.Dtos.InvoiceCancellationWorkflowFilterRequest request, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.InvoiceCancellationWorkflowDto>> ProcessInvoiceCancellationWorkflowAsync(Vortex.Application.Dtos.ProcessInvoiceCancellationWorkflowRequest request, CancellationToken ct = default);
        Task<Result<bool>> RelinkOrderToReplacementInvoiceAsync(Vortex.Application.Dtos.RelinkOrderToReplacementInvoiceRequest request, CancellationToken ct = default);

        // Sub-lot D-01.136 Parity (L698: brwCancelacionCFDI_v2.aspx & L703: brwCartaPorteCancela.aspx)
        Task<Result<List<Vortex.Application.Dtos.InvoiceCancellationV2ItemLegacyDto>>> GetInvoiceCancellationV2ListAsync(int companyId, string? folio = null, string? series = null, string? status = null, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.InvoiceCancellationV2ItemLegacyDto>> RequestInvoiceCancellationV2Async(Vortex.Application.Dtos.RequestInvoiceCancellationV2LegacyRequest request, CancellationToken ct = default);
        Task<Result<bool>> LinkOrdersToSubstituteInvoiceAsync(Vortex.Application.Dtos.LinkOrdersToSubstituteInvoiceLegacyRequest request, CancellationToken ct = default);
        Task<Result<bool>> RecalculateCancellationTripAmountsAsync(Vortex.Application.Dtos.RecalculateCancellationTripAmountsRequest request, CancellationToken ct = default);
        Task<Result<List<Vortex.Application.Dtos.CartaPorteCancellationItemLegacyDto>>> GetCartaPorteCancellationsAsync(int companyId, int? cartaPorteId = null, string? unitCode = null, string? status = null, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.CartaPorteCancellationItemLegacyDto>> RequestCartaPorteCancellationAsync(Vortex.Application.Dtos.RequestCartaPorteCancellationLegacyRequest request, CancellationToken ct = default);
        Task<Result<int>> RegenerateCartaPorteBatchAsync(Vortex.Application.Dtos.RegenerateCartaPorteBatchLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.137 Parity (L706: brwCasetasCFDI.aspx, L707: brwCasetasCFDIAutorizar.aspx, L708: brwCasetasCFDIComp.aspx)
        Task<Result<List<Vortex.Application.Dtos.TollConcessionCfdiReconciliationItemLegacyDto>>> GetTollConcessionCfdiReconciliationsAsync(int companyId, int? tripLogId = null, string? fiscalUuid = null, string? status = null, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.TollConcessionCfdiReconciliationItemLegacyDto>> LinkTollCfdiExpenseAsync(Vortex.Application.Dtos.LinkTollCfdiExpenseLegacyRequest request, CancellationToken ct = default);
        Task<Result<bool>> DeleteTollCfdiRelationAsync(Vortex.Application.Dtos.DeleteTollCfdiRelationLegacyRequest request, CancellationToken ct = default);
        Task<Result<List<Vortex.Application.Dtos.TollCfdiAuthorizationItemLegacyDto>>> GetTollCfdiAuthorizationsAsync(int companyId, string? tripLogFolio = null, string? authorizationStatus = null, CancellationToken ct = default);
        Task<Result<int>> AuthorizeTollCfdiReconciliationBatchAsync(Vortex.Application.Dtos.AuthorizeTollCfdiReconciliationBatchLegacyRequest request, CancellationToken ct = default);
        Task<Result<List<Vortex.Application.Dtos.TollConcessionCfdiComplementItemLegacyDto>>> GetTollConcessionCfdiComplementsAsync(int companyId, int? reconciliationId = null, string? validationStatus = null, CancellationToken ct = default);
        Task<Result<Vortex.Application.Dtos.TollConcessionCfdiComplementItemLegacyDto>> UploadTollCfdiEvidenceAsync(Vortex.Application.Dtos.UploadTollCfdiEvidenceLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.139 Parity (L718: brwCFDIEmitidos.aspx)
        Task<Result<Vortex.Application.Dtos.IssuedCfdiCounterReportResultLegacyDto>> GetIssuedCfdiCounterReportAsync(Vortex.Application.Dtos.IssuedCfdiCounterReportFilterLegacyRequest filter, CancellationToken ct = default);

        // Sub-lot D-01.179: L957, L958, L959 BrwPedidoPendientesAsignar[_v2] & BrwPedidosImportesPendientesFacturar
        Task<Result<List<PendingBillingOrderLegacyDto>>> QueryPendingBillingOrdersLegacyAsync(int companyId, int? clientId, System.DateTime? startDateUtc, System.DateTime? endDateUtc, string? cartaPorteFolio = null, string? containerRef = null, string? billingStatusMode = "PENDIENTES", bool onlyBillable = true, CancellationToken ct = default);
        Task<Result<List<PendingBillingOrderLegacyDto>>> ExportPendingBillingOrdersLegacyAsync(int companyId, int? clientId, System.DateTime? startDateUtc, System.DateTime? endDateUtc, string? cartaPorteFolio = null, string? containerRef = null, string? billingStatusMode = "PENDIENTES", bool onlyBillable = true, CancellationToken ct = default);
        Task<Result<List<PendingBillingOrderOtherChargeLegacyDto>>> QueryPendingBillingOrderOtherChargesLegacyAsync(int companyId, int orderRecordId, bool pendingOnly = true, CancellationToken ct = default);
        Task<Result<PendingBillingOrderLegacyDto>> SavePendingBillingOrderLegacyAsync(SavePendingBillingOrderLegacyRequest request, CancellationToken ct = default);
        Task<Result<PendingBillingOrderOtherChargeLegacyDto>> SavePendingBillingOrderOtherChargeLegacyAsync(SavePendingBillingOrderOtherChargeLegacyRequest request, CancellationToken ct = default);
        Task<Result<BillPendingShippingOrdersResultLegacyDto>> BillPendingShippingOrdersLegacyAsync(BillPendingShippingOrdersLegacyRequest request, CancellationToken ct = default);
        Task<Result<BillPendingShippingOrdersResultLegacyDto>> BillPendingShippingOtherChargesLegacyAsync(BillPendingShippingOtherChargesLegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.181: L968 brwPedidosPendientesFacturar.aspx & L969 brwPedidosPendientesFacturarB1.aspx
        Task<Result<List<ConsolidatedOrderInvoiceDraftLegacyDto>>> QueryConsolidatedOrderInvoiceDraftsLegacyAsync(int companyId, int? clientId = null, string? status = null, CancellationToken ct = default);
        Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> SaveConsolidatedOrderInvoiceDraftLegacyAsync(SaveConsolidatedOrderInvoiceDraftLegacyRequest request, CancellationToken ct = default);
        Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> AddConsolidatedInvoiceConceptLegacyAsync(AddConsolidatedInvoiceConceptLegacyRequest request, CancellationToken ct = default);
        Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> DeleteConsolidatedInvoiceLineLegacyAsync(int companyId, int draftId, int lineId, string? performedBy = null, CancellationToken ct = default);
        Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> AddConsolidatedInvoiceLocalTaxLegacyAsync(AddConsolidatedInvoiceLocalTaxLegacyRequest request, CancellationToken ct = default);
        Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> RemoveOrderFromConsolidatedDraftLegacyAsync(int companyId, int draftId, int shippingOrderId, string? performedBy = null, CancellationToken ct = default);
        Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> UpdateConsolidatedOrdersBookingRefLegacyAsync(UpdateConsolidatedOrdersBookingRefLegacyRequest request, CancellationToken ct = default);
        Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> GenerateConsolidatedOrderInvoiceLegacyAsync(GenerateConsolidatedOrderInvoiceLegacyRequest request, CancellationToken ct = default);

        Task<Result<PendingBillingB1QueryResultLegacyDto>> QueryPendingBillingB1OrdersLegacyAsync(int companyId, int? clientId = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? status = "PENDIENTES", string? clientType = "TODOS", string? orderKind = "TODOS", CancellationToken ct = default);
        Task<Result<PendingBillingB1OrderLegacyDto>> SavePendingBillingB1OrderLegacyAsync(SavePendingBillingB1OrderLegacyRequest request, CancellationToken ct = default);
        Task<Result<GenerateUsaInvoicesB1ResultLegacyDto>> GenerateUsaInvoicesB1LegacyAsync(GenerateUsaInvoicesB1LegacyRequest request, CancellationToken ct = default);

        // Sub-lot D-01.193: L1040 brwReporteBandejaCorreo.aspx
        Task<Result<MailInboxReportResultLegacyDto>> QueryMailInboxReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? senderEmail = null, string? recipientEmail = null, string? subject = null, string? body = null, string? statusCode = null, CancellationToken ct = default);
        Task<Result<bool>> MarkMailInboxReportReadLegacyAsync(int companyId, int emailId, string? performedBy = null, CancellationToken ct = default);
        Task<Result<MailInboxAttachmentDispatchResultLegacyDto>> SendMailInboxAttachmentsLegacyAsync(int companyId, int emailId, string? performedBy = null, CancellationToken ct = default);

        // Sub-lot D-01.194: L1046 brwReporteCancelacionCFDIReiniciarValores.aspx
        Task<Result<System.Collections.Generic.IReadOnlyList<CfdiPendingCancellationResetItemLegacyDto>>> QueryCfdisInCancellationProcessLegacyAsync(int companyId, CancellationToken ct = default);
        Task<Result<ResetCfdiCancellationResultLegacyDto>> ResetCfdiCancellationProcessLegacyAsync(int companyId, long billingDocumentId, string? performedBy = null, CancellationToken ct = default);

        // Sub-lot D-01.195: L1053 brwReporteCFDISTimbrado.aspx
        Task<Result<StampedCfdisReportResultLegacyDto>> QueryStampedCfdisReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? folio = null, string? serie = null, string? tipoComprobante = null, string? uuid = null, string? rfcReceptor = null, string? nombreReceptor = null, string? estatus = null, CancellationToken ct = default);

        // Sub-lot D-01.201: L1090 brwReporteFacturacionActivos.aspx
        Task<Result<AssetsBillingReportResultLegacyDto>> QueryAssetsBillingReportLegacyAsync(int companyId, long? documentId = null, string? customerNameOrRfc = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? folio = null, string? serie = null, string? createdByUser = null, bool includeMxn = true, bool includeUsd = true, CancellationToken ct = default);
        Task<Result<ReactivateCanceledAssetCfdiResultLegacyDto>> RecoverCanceledAssetCfdiPolicyLegacyAsync(int companyId, long documentId, string? performedBy = null, CancellationToken ct = default);

        // Sub-lot D-01.202: L1095–L1097 brwReportefacturaMaster[_v2 / Completo].aspx
        Task<Result<MasterInvoicesReportResultLegacyDto>> QueryMasterInvoicesReportLegacyAsync(int companyId, long? documentId = null, string? customerNameOrRfc = null, string? folio = null, string? serie = null, string? fiscalUuid = null, string? tipoComprobante = null, string? createdByUser = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? dateFilterType = "EMISION", int statusMode = 2, bool onlyPendingSatCancel = false, string? additionalRefFilter = null, CancellationToken ct = default);
        Task<Result<MasterInvoiceActionResultLegacyDto>> UpdateMasterInvoiceAdditionalDataLegacyAsync(UpdateMasterInvoiceAdditionalDataLegacyRequest request, CancellationToken ct = default);
        Task<Result<MasterInvoiceActionResultLegacyDto>> CancelMasterInvoicePolicyLegacyAsync(int companyId, long documentId, string? performedBy = null, CancellationToken ct = default);

        // Wave 1 (L1123 brwReporteNotasCargo.aspx)
        Task<Result<DebitNotesReportResultLegacyDto>> QueryDebitNotesReportLegacyAsync(int companyId, long? documentId = null, string? customerNameOrRfc = null, string? serie = null, string? folio = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, bool includeMxn = true, bool includeUsd = true, string? statusFilter = null, CancellationToken ct = default);
        Task<Result<DebitNotePolicyRecoveryResultLegacyDto>> RecoverCancelledDebitNotePolicyLegacyAsync(RecoverCancelledDebitNotePolicyLegacyRequest request, CancellationToken ct = default);

        // Wave 2 (L1155, L1156, L1158 Stamped Invoices & Receipts Reports)
        Task<Result<StampedBillingDocumentsReportWave02Dto>> QueryStampedBillingDocumentsWave02Async(long companyId, string? documentKind = "FACTURA", string? serie = null, string? folio = null, string? customerSearch = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, bool? onlyActive = null, CancellationToken ct = default);
        Task<Result<CancelStampedInvoiceWave02Response>> CancelStampedInvoiceWave02Async(long companyId, CancelStampedInvoiceWave02Request request, CancellationToken ct = default);
        Task<Result<ExportStampedDocumentsPackageWave02Response>> ExportStampedDocumentsPackageWave02Async(long companyId, ExportStampedDocumentsPackageWave02Request request, CancellationToken ct = default);

        // Wave 3 (L1196 brwseguimientotimbrado)
        Task<Result<PacStampingFollowupReportWave03Dto>> QueryPacStampingFollowupWave03Async(long companyId, string? status = null, string? pacProvider = null, string? folio = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);

        // Wave 4 (L1209-L1211 brwSubirFacturasEgreso / Ingreso / Ingreso_v2)
        Task<Result<UploadedCfdiBrowserWave04ResponseDto>> GetUploadedExternalCfdisWave04Async(int companyId, string? tipoComprobante = null, string? search = null, System.DateTime? fromUtc = null, System.DateTime? toUtc = null, CancellationToken ct = default);
        Task<Result<ExternalCfdiUploadResultWave04Dto>> UploadExternalCfdiWave04Async(int companyId, UploadExternalCfdiWave04Request request, string user = "system", CancellationToken ct = default);
    }
}
