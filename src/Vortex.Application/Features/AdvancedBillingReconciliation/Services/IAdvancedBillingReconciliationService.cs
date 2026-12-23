using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AdvancedBillingReconciliation.Services;

public interface IAdvancedBillingReconciliationService
{
    Task<Result<AdvancedBillingKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<AdvancedBillingMasterInvoiceDto>>> GetMasterInvoicesAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? searchTerm = null, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<AdvancedBillingMasterInvoiceDto>> GetMasterInvoiceByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<AdvancedBillingMasterInvoiceDto>> CreateMasterInvoiceAsync(CreateMasterInvoiceCommand command, CancellationToken cancellationToken = default);
    Task<Result<AdvancedBillingMasterInvoiceDto>> StampMasterInvoiceAsync(StampMasterInvoiceCommand command, CancellationToken cancellationToken = default);
    Task<Result<AdvancedBillingMasterInvoiceDto>> CancelMasterInvoiceAsync(CancelMasterInvoiceCommand command, CancellationToken cancellationToken = default);
    Task<Result<AdvancedBillingInvoiceLineItemDto>> CreateInvoiceLineItemAsync(CreateMasterInvoiceLineItemCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<AdvancedBillingInvoiceLineItemDto>>> GetInvoiceLineItemsAsync(int masterInvoiceId, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<XmlIngestionBatchPackageDto>>> GetXmlBatchesAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<XmlIngestionBatchPackageDto>> CreateXmlBatchAsync(CreateXmlIngestionBatchCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<XmlIngestionParsedRecordDto>>> GetXmlParsedRecordsAsync(int batchPackageId, CancellationToken cancellationToken = default);
    Task<Result<XmlIngestionParsedRecordDto>> CreateXmlParsedRecordAsync(CreateXmlParsedRecordCommand command, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<PendingDocumentAuditAlertDto>>> GetPendingDocumentAlertsAsync(int companyId, int pageNumber = 1, int pageSize = 20, bool? onlyUnresolved = true, CancellationToken cancellationToken = default);
    Task<Result<PendingDocumentAuditAlertDto>> CreatePendingDocumentAlertAsync(CreatePendingDocumentAlertCommand command, CancellationToken cancellationToken = default);
    Task<Result<PendingDocumentAuditAlertDto>> ResolvePendingDocumentAlertAsync(ResolvePendingDocumentAlertCommand command, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<PaymentReconciliationApplicationDto>>> GetPaymentReconciliationsAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<PaymentReconciliationApplicationDto>> CreatePaymentReconciliationAsync(CreatePaymentReconciliationCommand command, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<CustomerDebitNoteItemDto>>> GetDebitNotesAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<CustomerDebitNoteItemDto>> CreateDebitNoteAsync(CreateCustomerDebitNoteCommand command, CancellationToken cancellationToken = default);
    Task<Result<CustomerDebitNoteItemDto>> ApproveDebitNoteAsync(ApproveCustomerDebitNoteCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<BillingFrequencyScheduleDto>>> GetBillingFrequencySchedulesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<BillingFrequencyScheduleDto>> CreateBillingFrequencyScheduleAsync(CreateBillingFrequencyCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<PaymentTermsCategoryDto>>> GetPaymentTermsCategoriesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<VendorBillingObservationIncidentDto>>> GetVendorBillingObservationsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<VendorBillingObservationIncidentDto>> CreateVendorBillingObservationAsync(CreateVendorObservationCommand command, CancellationToken cancellationToken = default);
}
