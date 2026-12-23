using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Services;

public interface ICustomerPaymentApplicationService
{

    Task<Result<CustomerPaymentKpisDto>> GetKpisAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CustomerBankDepositDto>>> GetDepositsAsync(int? companyId = null, int? beneficiarioId = null, string? estatus = null, string? search = null, CancellationToken ct = default);
    Task<Result<CustomerBankDepositDto>> GetDepositByIdAsync(int id, CancellationToken ct = default);
    Task<Result<CustomerBankDepositDto>> CreateDepositAsync(RegisterCustomerBankDepositRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<CustomerBankDepositDto>> ReconcileDepositSpeiAsync(ReconcileDepositSpeiRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CustomerPaymentApplicationDto>>> GetApplicationsAsync(int? companyId = null, int? depositoId = null, int? beneficiarioId = null, string? estatus = null, CancellationToken ct = default);
    Task<Result<CustomerPaymentApplicationDto>> GetApplicationByIdAsync(int id, CancellationToken ct = default);
    Task<Result<CustomerPaymentApplicationDto>> CreateApplicationAsync(CreateCustomerPaymentApplicationRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<bool>> CancelApplicationAsync(CancelPaymentApplicationRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<PendingInvoiceForPaymentDto>>> GetPendingInvoicesAsync(int beneficiarioId, int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CfdiPaymentComplementRepDto>>> GetPaymentComplementsAsync(int? companyId = null, string? estatus = null, string? search = null, CancellationToken ct = default);
    Task<Result<CfdiPaymentComplementRepDto>> GetPaymentComplementByIdAsync(int id, CancellationToken ct = default);
    Task<Result<CfdiPaymentComplementRepDto>> GeneratePaymentComplementAsync(GeneratePaymentComplementRepRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<bool>> CancelPaymentComplementAsync(CancelPaymentComplementRepRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<PaymentComplementLegacyResultDto>> SavePaymentComplementLegacyAsync(SavePaymentComplementLegacyRequest request, int companyId, CancellationToken ct = default);
    Task<Result<string>> DeletePaymentComplementLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);
    Task<Result<CustomerBankDepositLegacyResultDto>> SaveCustomerBankDepositLegacyAsync(SaveCustomerBankDepositLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteCustomerBankDepositLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);
    Task<PagedResult<CustomerBankDepositDto>> PickCustomerBankDepositsLegacyAsync(string? filter, int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);

    Task<Result<IReadOnlyList<DepositDocumentAttachmentDto>>> GetDepositDocumentsAsync(int depositoId, int companyId, CancellationToken ct = default);
    Task<Result<DepositDocumentAttachmentDto>> AttachDepositDocumentAsync(AttachDepositAttachmentRequest request, int companyId, string user, CancellationToken ct = default);

    // Sub-lot D-01.192: L1034 brwReporteAplicacionCobranza.aspx & L1035 brwReporteAplicacionPagos.aspx
    Task<Result<CollectionApplicationReportResultLegacyDto>> QueryCollectionApplicationsReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? clientId = null, string? bankName = null, string? invoiceFolio = null, string? paymentFolio = null, string? clientName = null, CancellationToken ct = default);
    Task<Result<PaymentApplicationDetailReportResultLegacyDto>> QueryPaymentApplicationsReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? clientId = null, string? invoiceFolio = null, int? depositId = null, string? bankAccount = null, string? fiscalUuid = null, CancellationToken ct = default);

    // Sub-lot D-01.195: L1054 brwReporteCobranzaCorteMensual.aspx & L1055 brwReporteCobranzaCorteSemanal.aspx
    Task<Result<CollectionMonthlyCutoffReportResultLegacyDto>> QueryCollectionMonthlyCutoffReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? clientId = null, string? clientName = null, string? bankName = null, CancellationToken ct = default);
    Task<Result<CollectionWeeklyCutoffReportResultLegacyDto>> QueryCollectionWeeklyCutoffReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? clientId = null, string? clientName = null, CancellationToken ct = default);

    // Sub-lot D-01.203: L1100 brwReporteFacturasPagadasComplemento.aspx & L1101 brwReporteFacturasPagosCliente.aspx
    Task<Result<PaidInvoicesVsRepReportResultLegacyDto>> QueryPaidInvoicesVsRepReportLegacyAsync(int companyId, int complementStatusFilter = -1, string? customerSearch = null, string? serie = null, string? folio = null, CancellationToken ct = default);
    Task<Result<ClientPaymentsRepReportResultLegacyDto>> QueryClientPaymentsRepReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int statusFilter = 0, int? invoiceId = null, string? invoiceFolio = null, int? depositId = null, string? depositFolio = null, string? customerName = null, CancellationToken ct = default);
    Task<Result<ClientPaymentRepActionResultLegacyDto>> CancelClientPaymentRepLegacyAsync(CancelClientPaymentRepLegacyRequest request, CancellationToken ct = default);

    // Wave 1 (L1127 brwReportePagosCliente.aspx)
    Task<Result<ClientPaymentsStampingReportResultLegacyDto>> QueryClientPaymentsStampingReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? status = null, string? customerName = null, string? reference = null, string? fiscalUuid = null, int? depositId = null, CancellationToken ct = default);
    Task<Result<BatchClientPaymentRepActionResultLegacyDto>> ExecuteBatchClientPaymentRepActionLegacyAsync(BatchClientPaymentRepActionLegacyRequest request, CancellationToken ct = default);
}
