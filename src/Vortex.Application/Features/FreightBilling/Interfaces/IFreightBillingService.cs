using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.FreightBilling.Interfaces;

public interface IFreightBillingService
{
    Task<PagedResult<FreightInvoiceSummaryDto>> GetInvoicesPagedAsync(
        int companyId,
        int page,
        int pageSize,
        string? search,
        FreightInvoiceStatus? status,
        CancellationToken ct = default);

    Task<Result<FreightInvoiceDetailDto>> GetInvoiceByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<PendingTripToBillDto>> GetPendingTripsToBillAsync(int companyId, CancellationToken ct = default);

    Task<Result<FreightInvoiceSummaryDto>> CreateInvoiceFromTripsAsync(CreateFreightInvoiceCommand cmd, CancellationToken ct = default);

    Task<Result<StampFreightInvoiceResultDto>> StampInvoiceAsync(StampFreightInvoiceCommand cmd, CancellationToken ct = default);

    Task<Result<CancelFreightInvoiceResultDto>> CancelInvoiceAsync(CancelFreightInvoiceCommand cmd, CancellationToken ct = default);

    Task<Result<InjectAddendaResultDto>> InjectAddendaAsync(InjectAddendaCommand cmd, CancellationToken ct = default);

    Task<IReadOnlyList<CustomerAddendaDefinitionDto>> GetAddendaDefinitionsAsync(int companyId, CancellationToken ct = default);

    Task<FreightBillingConfigDto> GetBillingConfigAsync(int companyId, CancellationToken ct = default);

    Task<Result<FreightBillingConfigDto>> UpdateBillingConfigAsync(UpdateFreightBillingConfigCommand cmd, CancellationToken ct = default);

    Task<FreightBillingStatsDto> GetStatsAsync(int companyId, CancellationToken ct = default);

    Task<Result<CustomerInvoiceConfigLegacyDto>> GetCustomerInvoiceConfigLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<CustomerInvoiceConfigLegacyDto>> SaveCustomerInvoiceConfigLegacyAsync(SaveCustomerInvoiceConfigLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCustomerInvoiceConfigLegacyAsync(int companyId, int id, string? user, CancellationToken ct = default);
    Task<Result<InvoiceDynamicConceptLegacyDto>> SaveDynamicConceptLegacyAsync(SaveInvoiceDynamicConceptLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteDynamicConceptLegacyAsync(int companyId, int invoiceConfigId, int conceptId, string? user, CancellationToken ct = default);
    Task<Result<CustomerInvoiceConfigLegacyDto>> UpdateFiscalIncomeConceptOnlyAsync(int companyId, int id, int conceptId, string? user, CancellationToken ct = default);

    Task<Result<CustomerContraReceiptLegacyDto>> GetCustomerContraReceiptLegacyAsync(int companyId, int id, int? customerId, CancellationToken ct = default);
    Task<Result<CustomerContraReceiptOperationResultDto>> SaveCustomerContraReceiptLegacyAsync(SaveCustomerContraReceiptLegacyRequest request, CancellationToken ct = default);
    Task<Result<CustomerContraReceiptOperationResultDto>> UnlinkCustomerContraReceiptInvoiceLegacyAsync(int companyId, int linkId, string? user, CancellationToken ct = default);
    Task<Result<string>> DeleteCustomerContraReceiptLegacyAsync(int companyId, int id, string? user, CancellationToken ct = default);

    Task<Result<ActiveFreightInvoiceLegacyResultDto>> GetActiveFreightInvoiceLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<ActiveFreightInvoiceLegacyResultDto>> SaveActiveFreightInvoiceLegacyAsync(SaveActiveFreightInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<ActiveFreightInvoiceLegacyResultDto>> AddFreightInvoiceLocalTaxLegacyAsync(int invoiceId, AddFreightInvoiceLocalTaxRequest request, CancellationToken ct = default);
    Task<Result<ActiveFreightInvoiceLegacyResultDto>> AddFreightInvoiceCceMerchandiseLegacyAsync(int invoiceId, AddFreightInvoiceCceMerchandiseRequest request, CancellationToken ct = default);
    Task<Result<ActiveFreightInvoiceLegacyResultDto>> SaveFreightInvoiceAnnexLegacyAsync(int invoiceId, SaveFreightInvoiceAnnexRequest request, CancellationToken ct = default);
    Task<Result<string>> ValidateFreightInvoiceDownloadEvidencesLegacyAsync(int companyId, int invoiceId, CancellationToken ct = default);
    Task<Result<ActiveFreightInvoiceLegacyResultDto>> StampActiveFreightInvoiceLegacyAsync(int invoiceId, StampActiveFreightInvoiceLegacyRequest request, CancellationToken ct = default);

    Task<Result<UsaFreightInvoiceLegacyDto>> GetUsaFreightInvoiceLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<UsaFreightInvoiceLegacyDto>> SaveUsaFreightInvoiceLegacyAsync(SaveUsaFreightInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<UsaFreightInvoiceLegacyDto>> AddUsaFreightInvoiceItemLegacyAsync(int invoiceId, AddUsaFreightInvoiceItemLegacyRequest request, CancellationToken ct = default);
    Task<Result<UsaFreightInvoiceLegacyDto>> IssueUsaFreightInvoiceLegacyAsync(int invoiceId, IssueUsaFreightInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<UsaFreightInvoiceLegacyDto>> CancelUsaFreightInvoiceLegacyAsync(int invoiceId, CancelUsaFreightInvoiceLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.197: L1069 brwReporteContraReciboCliente.aspx
    Task<Result<IReadOnlyList<CustomerContraReceiptOptionLegacyDto>>> GetCustomerContraReceiptCustomerOptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<CustomerContraReceiptReportResultLegacyDto>> QueryCustomerContraReceiptsReportLegacyAsync(int companyId, int? contraReceiptId = null, int? customerId = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, decimal? totalContraReceipt = null, CancellationToken ct = default);
    Task<Result<DeleteCustomerContraReceiptResultLegacyDto>> DeleteCustomerContraReceiptReportLegacyAsync(int companyId, int contraReceiptId, string? performedBy = null, CancellationToken ct = default);

    // Sub-lot D-01.198: L1070 brwReporteContraReciboFactura.aspx
    Task<Result<ContraReceiptInvoiceReportResultLegacyDto>> QueryContraReceiptInvoicesReportLegacyAsync(int companyId, string? beneficiaryName = null, string? contraReceiptFolio = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);

    // Sub-lot D-01.200: L1085 brwReporteEstadosCuentaClientes.aspx
    Task<Result<CustomerStatementReportResultLegacyDto>> QueryCustomerAccountStatementReportLegacyAsync(int companyId, int? customerId = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? alias = null, bool includeInTransit = false, CancellationToken ct = default);
    Task<Result<CreateContraReceiptFromStatementResultLegacyDto>> CreateContraReceiptFromStatementLegacyAsync(CreateContraReceiptFromStatementLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.201: L1088 brwReporteFacturaCanceladas.aspx & L1089 brwReporteFacturacion.aspx
    Task<Result<CanceledInvoicesReportResultLegacyDto>> QueryCanceledInvoicesReportLegacyAsync(int companyId, int? invoiceId = null, string? customerName = null, string? folio = null, string? serie = null, string? modifiedByUser = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? cancellationMessage = null, CancellationToken ct = default);
    Task<Result<InvoiceCancellationActionResultLegacyDto>> RefreshCanceledInvoiceSatStatusLegacyAsync(RefreshCanceledInvoiceSatStatusLegacyRequest request, CancellationToken ct = default);
    Task<Result<InvoiceCancellationActionResultLegacyDto>> SendInvoiceCancellationWithPaymentGuardLegacyAsync(SendInvoiceCancellationLegacyRequest request, CancellationToken ct = default);
    Task<Result<BillingOperationsReportResultLegacyDto>> QueryBillingOperationsReportLegacyAsync(int companyId, int? invoiceId = null, int? customerId = null, string? serie = null, string? folio = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? createdByUser = null, bool? hasRevisionDate = null, CancellationToken ct = default);
    Task<Result<BillingControlActionResultLegacyDto>> UpdateBillingInvoiceControlMetadataLegacyAsync(UpdateBillingInvoiceControlMetadataLegacyRequest request, CancellationToken ct = default);
    Task<Result<BillingControlActionResultLegacyDto>> GenerateBatchContraReceiptFromBillingReportLegacyAsync(GenerateBatchContraReceiptFromBillingLegacyRequest request, CancellationToken ct = default);
}
