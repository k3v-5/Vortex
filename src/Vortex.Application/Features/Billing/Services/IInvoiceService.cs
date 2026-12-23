using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Billing.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Billing.Services;

public partial interface IInvoiceService
{
    Task<Result<PagedResult<InvoiceSummaryDto>>> GetInvoicesAsync(InvoiceFilterDto filter, CancellationToken ct = default);
    Task<Result<InvoiceDetailsDto>> GetInvoiceByIdAsync(int id, CancellationToken ct = default);
    Task<Result<InvoiceDetailsDto>> CreateInvoiceAsync(CreateInvoiceDto dto, CancellationToken ct = default);
    Task<Result<InvoiceDetailsDto>> CreateItemAsync(int invoiceId, AddInvoiceItemDto dto, CancellationToken ct = default);
    Task<Result<InvoiceDetailsDto>> StampAsync(int invoiceId, CancellationToken ct = default);
    Task<Result<InvoiceDetailsDto>> CancelAsync(int invoiceId, CancelInvoiceRequestDto dto, CancellationToken ct = default);
    Task<Result<string>> GetXmlAsync(int invoiceId, CancellationToken ct = default);
    Task<Result<string>> GetCancellationAcuseAsync(int invoiceId, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.LegacyPaymentTypeDto>>> ListPaymentTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyPaymentTypeDto>> GetPaymentTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyPaymentTypeDto>> SavePaymentTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveLegacyPaymentTypeRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeletePaymentTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.MassiveSalaryUploadTokenDto>>> ListMassiveSalaryUploadTokensLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.StageMassiveWorkerSalariesResponse>> StageMassiveWorkerSalariesLegacyAsync(int companyId, Vortex.Application.Dtos.StageMassiveWorkerSalariesRequest request, string user, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.MassiveWorkerSalaryStagedItemDto>>> ListStagedWorkerSalariesByTokenLegacyAsync(int companyId, string token, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ApplyMassiveWorkerSalariesResponse>> ApplyMassiveWorkerSalariesLegacyAsync(int companyId, Vortex.Application.Dtos.ApplyMassiveWorkerSalariesRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> GetInvoiceClientForOrderAttachLegacyAsync(int companyId, int invoiceId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.InvoiceAvailableOrderRowDto>>> ListAvailableOrdersForInvoiceLegacyAsync(Vortex.Application.Dtos.AvailableOrderForInvoiceFilterRequest filter, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.AttachedInvoiceOrderRowDto>>> ListAttachedOrdersForInvoiceLegacyAsync(int companyId, int invoiceId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AttachedInvoiceOrderRowDto>> AttachOrderToInvoiceLegacyAsync(int companyId, Vortex.Application.Dtos.AttachOrderToInvoiceRequest request, string actor, CancellationToken ct = default);
    Task<Result<string>> DetachOrderFromInvoiceLegacyAsync(int companyId, Vortex.Application.Dtos.DetachOrderFromInvoiceRequest request, string actor, CancellationToken ct = default);

    // Sub-lot D-01.140 Parity (L726: brwcomplementospago.aspx)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PaymentComplementMonitorItemLegacyDto>>> MonitorPaymentComplementsAsync(Vortex.Application.Dtos.PaymentComplementMonitorFilterLegacyRequest filter, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PendingSatCheckComplementItemLegacyDto>>> GetPendingSatStatusCheckComplementsAsync(int companyId, string? fiscalUuid = null, CancellationToken ct = default);

    // Sub-lot D-01.141 Parity (L733: brwconciliacioncasetafactura.aspx)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.MonthlyTollPayableReconciliationItemLegacyDto>>> BrowseMonthlyTollPayableReconciliationsAsync(Vortex.Application.Dtos.MonthlyTollPayableReconciliationFilterLegacyRequest filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MonthlyTollPayableReconciliationItemLegacyDto>> CreateOrRecalculateMonthlyTollPayableReconciliationAsync(Vortex.Application.Dtos.CreateOrRecalculateMonthlyTollPayableReconciliationRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MonthlyTollPayableReconciliationItemLegacyDto>> AuthorizeMonthlyTollPayableDiscrepancyAsync(Vortex.Application.Dtos.AuthorizeMonthlyTollPayableDiscrepancyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.143 Parity (L744: brwConciliarCasetasFactura.aspx)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TollTicketInvoiceLinkLegacyDto>>> ListPendingTollTicketsForInvoiceLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TollTicketInvoiceLinkLegacyDto>>> ListLinkedTollTicketsForInvoiceLegacyAsync(int companyId, int vendorInvoiceId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.TollTicketInvoiceLinkLegacyDto>>> LinkOrUnlinkTollTicketsInvoiceLegacyAsync(Vortex.Application.Dtos.LinkOrUnlinkTollTicketsInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> SendTollInvoiceToCxPLegacyAsync(Vortex.Application.Dtos.SendTollInvoiceToCxPLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.152 Parity (L795: BrwDanos.aspx)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.VehicleTransitDamageLegacyDto>>> BrowseVehicleTransitDamagesLegacyAsync(int companyId, string? clientName = null, string? corridorName = null, string? vinCode = null, int? orderNumber = null, string? bitacoraNumber = null, string? damageOrigin = null, string? status = null, bool groupByVin = false, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VehicleTransitDamageLegacyDto>> RegisterVehicleTransitDamageLegacyAsync(Vortex.Application.Dtos.RegisterVehicleTransitDamageLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VehicleTransitDamageLegacyDto>> UpdateVehicleDamageCommentLegacyAsync(Vortex.Application.Dtos.UpdateVehicleDamageCommentLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.159 Parity (L837 brwFacturacionPendientes_R2, L838 brwfacturasPorTimbrar, L839 brwfacturasPorTimbrarNissan)
    Task<Result<Vortex.Application.Dtos.PendingVinBillingQueryResultLegacyDto>> QueryPendingVinBillingQueueLegacyAsync(int companyId, int? clienteId = null, string? corridorType = null, string? distributorName = null, string? folioBitacora = null, int? idOrdenOperativa = null, string? vin = null, string? originCity = null, string? destinationCity = null, bool includePreInvoiced = false, int maxRows = 1000, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingVinBillingItemLegacyDto>> UpsertPendingVinBillingItemLegacyAsync(Vortex.Application.Dtos.UpsertPendingVinBillingItemLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GeneratePreInvoiceFromPendingVinsLegacyResultDto>> GeneratePreInvoiceFromPendingVinsLegacyAsync(Vortex.Application.Dtos.GeneratePreInvoiceFromPendingVinsLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> RecalculatePendingVinTariffsLegacyAsync(Vortex.Application.Dtos.RecalculatePendingVinTariffsLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MatchUploadedVinsLegacyResultDto>> MatchUploadedVinsLegacyAsync(Vortex.Application.Dtos.MatchUploadedVinsLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PendingStampPreInvoiceLegacyDto>>> ListPendingStampPreInvoicesLegacyAsync(int companyId, int? customerId = null, string? clientChannel = null, string? originCity = null, string? destinationCity = null, string? serie = null, string? folio = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingStampPreInvoiceLegacyDto>> UpsertPendingStampPreInvoiceLegacyAsync(Vortex.Application.Dtos.UpsertPendingStampPreInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingStampPreInvoiceLegacyDto>> AttachSupportToPendingStampPreInvoiceLegacyAsync(Vortex.Application.Dtos.AttachSupportToPendingStampPreInvoiceLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.165 Parity (L872: brwLiberarFacturaConFechaInicio.aspx)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.InvoiceStartDateReleaseLegacyDto>>> QueryInvoiceStartDateReleasesLegacyAsync(int companyId, int? invoiceId = null, int? folio = null, string? customerName = null, string? currency = null, string? releaseStatus = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.InvoiceStartDateReleaseLegacyDto>> UpsertInvoiceStartDateReleaseLegacyAsync(Vortex.Application.Dtos.UpsertInvoiceStartDateReleaseLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.InvoiceStartDateReleaseLegacyDto>> ToggleInvoiceStartDateReleaseLegacyAsync(Vortex.Application.Dtos.ToggleInvoiceReleaseStatusLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.169 Parity (L901: brwmonitoreocfditimbrado.aspx)
    Task<Result<Vortex.Application.Dtos.CfdiPacStampingMonitorSummaryLegacyDto>> QueryCfdiStampingMonitorLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? sealingStatus = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CfdiPacStampingMonitorLegacyDto>> RecordCfdiStampingAttemptLegacyAsync(Vortex.Application.Dtos.RecordCfdiStampingAttemptLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.170 Parity (L902: brwMonitoreoDoctosPendientes.aspx)
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PendingDeliverySupportDocMonitorLegacyDto>>> QueryPendingDeliverySupportDocsLegacyAsync(int companyId, string? baseName = null, string? bitacoraFolio = null, string? unitCode = null, string? operatorName = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, bool? onlyMissing = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingDeliverySupportDocMonitorLegacyDto>> SavePendingDeliverySupportDocLegacyAsync(Vortex.Application.Dtos.SavePendingDeliverySupportDocLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PendingDeliverySupportDocMonitorLegacyDto>> AuthorizePendingDeliverySupportDocLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);
    Task<Result<bool>> DeletePendingDeliverySupportDocLegacyAsync(int companyId, int recordId, string? user = null, CancellationToken ct = default);

    // Sub-lot D-01.183: L985 brwPrefacturasPendientesListado.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.PendingPreInvoiceListItemLegacyDto>>> QueryPendingPreInvoicesListLegacyAsync(int companyId, int? preInvoiceId = null, string? customerName = null, string? originCity = null, string? destinationCity = null, string? serie = null, string? folio = null, string? dateFilter = null, decimal? totalAmount = null, string? modifiedBy = null, string? status = null, CancellationToken ct = default);
    Task<Result<bool>> CancelPendingPreInvoiceLegacyAsync(int companyId, int preInvoiceId, string? user = null, CancellationToken ct = default);
}
