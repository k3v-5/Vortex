using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;

public record AdvancedBillingKpisDto(
    int TotalMasterInvoicesCount,
    decimal TotalMasterBillingAmount,
    int TotalXmlBatchesProcessed,
    int PendingDocumentsAlertCount,
    decimal ReconciledPaymentsAmount,
    decimal PendingDebitNotesAmount
);

public record AdvancedBillingMasterInvoiceDto(
    int Id,
    int CompanyId,
    string Folio,
    string Series,
    string SatUuid,
    string IssuerRfc,
    string ReceiverRfc,
    string ReceiverBusinessName,
    DateTime InvoiceDateUtc,
    DateTime? StampedAtUtc,
    string CfdiType,
    string PaymentMethod,
    string PaymentForm,
    string Currency,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal TransferredIvaAmount,
    decimal RetainedIvaAmount,
    decimal RetainedIsrAmount,
    decimal TotalAmount,
    decimal OutstandingBalanceAmount,
    string InvoiceStatus,
    string? CancellationReason,
    string? RelatedUuid,
    string? RelationType,
    string? BillingFrequency,
    string? InternalNotes,
    List<AdvancedBillingInvoiceLineItemDto>? LineItems = null
);

public record CreateMasterInvoiceCommand(
    int CompanyId,
    string Folio,
    string Series,
    string SatUuid,
    string IssuerRfc,
    string ReceiverRfc,
    string ReceiverBusinessName,
    DateTime InvoiceDateUtc,
    string CfdiType,
    string PaymentMethod,
    string PaymentForm,
    string Currency,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal TransferredIvaAmount,
    decimal RetainedIvaAmount,
    decimal RetainedIsrAmount,
    decimal TotalAmount,
    string? RelatedUuid,
    string? RelationType,
    string? BillingFrequency,
    string? InternalNotes
);

public record StampMasterInvoiceCommand(
    int Id,
    string SatUuid
);

public record CancelMasterInvoiceCommand(
    int Id,
    string CancellationReason
);

public record AdvancedBillingInvoiceLineItemDto(
    int Id,
    int MasterInvoiceId,
    string SatProductServiceCode,
    string SatUnitCode,
    string ItemDescription,
    decimal Quantity,
    decimal UnitPrice,
    decimal DiscountAmount,
    decimal SubtotalAmount,
    decimal TransferredIvaRate,
    decimal TransferredIvaAmount,
    decimal RetainedIvaRate,
    decimal RetainedIvaAmount,
    decimal TotalAmount,
    string TaxObjectCode
);

public record CreateMasterInvoiceLineItemCommand(
    int CompanyId,
    int MasterInvoiceId,
    string SatProductServiceCode,
    string SatUnitCode,
    string ItemDescription,
    decimal Quantity,
    decimal UnitPrice,
    decimal DiscountAmount,
    decimal TransferredIvaRate,
    decimal RetainedIvaRate,
    string TaxObjectCode
);

public record XmlIngestionBatchPackageDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    string BatchType,
    string PackageFileName,
    int TotalFilesCount,
    int ValidFilesCount,
    int RejectedFilesCount,
    decimal TotalBatchAmount,
    string ProcessingStatus,
    string? ProcessingNotes,
    DateTime CreatedAtUtc
);

public record CreateXmlIngestionBatchCommand(
    int CompanyId,
    string BatchFolio,
    string BatchType,
    string PackageFileName,
    int TotalFilesCount,
    decimal TotalBatchAmount,
    string? ProcessingNotes
);

public record XmlIngestionParsedRecordDto(
    int Id,
    int BatchPackageId,
    string SatUuid,
    string Series,
    string Folio,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    string ReceiverName,
    DateTime InvoiceDateUtc,
    string CfdiType,
    string CfdiVersion,
    decimal SubtotalAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    string SatValidationStatus,
    string? ValidationErrorMessage,
    bool IsReconciled
);

public record CreateXmlParsedRecordCommand(
    int CompanyId,
    int BatchPackageId,
    string SatUuid,
    string Series,
    string Folio,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    string ReceiverName,
    DateTime InvoiceDateUtc,
    string CfdiType,
    string CfdiVersion,
    decimal SubtotalAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    string SatValidationStatus,
    string? ValidationErrorMessage
);

public record PendingDocumentAuditAlertDto(
    int Id,
    int CompanyId,
    string DocumentType,
    string SourceFolio,
    int CustomerId,
    string CustomerName,
    DateTime DocumentDateUtc,
    int ElapsedDays,
    decimal PendingAmount,
    string AlertSeverity,
    bool IsResolved,
    string? ResolutionActionNotes
);

public record CreatePendingDocumentAlertCommand(
    int CompanyId,
    string DocumentType,
    string SourceFolio,
    int CustomerId,
    string CustomerName,
    DateTime DocumentDateUtc,
    decimal PendingAmount,
    string AlertSeverity
);

public record ResolvePendingDocumentAlertCommand(
    int Id,
    string ResolutionActionNotes
);

public record PaymentReconciliationApplicationDto(
    int Id,
    int CompanyId,
    int MasterInvoiceId,
    string PaymentComplementFolio,
    string PaymentUuid,
    int InstallmentNumber,
    decimal PreviousBalanceAmount,
    decimal PaidAmount,
    decimal RemainingBalanceAmount,
    DateTime PaymentDateUtc,
    string PaymentForm,
    string ReconciliationStatus
);

public record CreatePaymentReconciliationCommand(
    int CompanyId,
    int MasterInvoiceId,
    string PaymentComplementFolio,
    string PaymentUuid,
    int InstallmentNumber,
    decimal PreviousBalanceAmount,
    decimal PaidAmount,
    DateTime PaymentDateUtc,
    string PaymentForm
);

public record CustomerDebitNoteItemDto(
    int Id,
    int CompanyId,
    string DebitNoteFolio,
    int CustomerId,
    string CustomerName,
    int? RelatedInvoiceId,
    string RelatedInvoiceFolio,
    string DebitReasonCategory,
    decimal DebitAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    string Status,
    string? JustificationText,
    bool RequiresManagerApproval,
    bool IsApproved,
    string? ApprovedBy
);

public record CreateCustomerDebitNoteCommand(
    int CompanyId,
    string DebitNoteFolio,
    int CustomerId,
    string CustomerName,
    int? RelatedInvoiceId,
    string RelatedInvoiceFolio,
    string DebitReasonCategory,
    decimal DebitAmount,
    decimal TaxAmount,
    string? JustificationText
);

public record ApproveCustomerDebitNoteCommand(
    int Id,
    string ApprovedBy
);

public record BillingFrequencyScheduleDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string FrequencyCode,
    string FrequencyDescription,
    int CutoffDay,
    int PaymentTermsDays,
    string PreferredPaymentMethod,
    string PreferredPaymentForm,
    string BillingContactEmail,
    bool IsActive
);

public record CreateBillingFrequencyCommand(
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string FrequencyCode,
    string FrequencyDescription,
    int CutoffDay,
    int PaymentTermsDays,
    string PreferredPaymentMethod,
    string PreferredPaymentForm,
    string BillingContactEmail
);

public record PaymentTermsCategoryDto(
    int Id,
    int CompanyId,
    string TermsCode,
    string TermsName,
    int CreditDays,
    string DefaultPaymentMethod,
    bool RequiresCreditApproval,
    decimal MaxCreditLimit,
    bool IsActive
);

public record VendorBillingObservationIncidentDto(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorRfc,
    string VendorName,
    string InvoiceFolio,
    string SatUuid,
    string ObservationCategory,
    string ObservationDetails,
    decimal DiscrepancyAmount,
    string ResolutionStatus,
    string? ResolutionNotes
);

public record CreateVendorObservationCommand(
    int CompanyId,
    int VendorId,
    string VendorRfc,
    string VendorName,
    string InvoiceFolio,
    string SatUuid,
    string ObservationCategory,
    string ObservationDetails,
    decimal DiscrepancyAmount
);
