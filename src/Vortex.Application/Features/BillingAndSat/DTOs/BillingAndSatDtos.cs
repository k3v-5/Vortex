using System;

namespace Vortex.Application.Features.BillingAndSat.DTOs;

public record CreditDebitNoteDto(
    int Id,
    int CompanyId,
    string Folio,
    string NoteType,
    int CustomerId,
    string CustomerRfc,
    string CustomerBusinessName,
    string RelatedInvoiceUuid,
    string RelatedInvoiceFolio,
    string CfdiRelationType,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal TaxVatAmount,
    decimal TaxRetentionAmount,
    decimal TotalAmount,
    string ConceptReason,
    string Status,
    string? PacUuid,
    DateTime? PacStampDateUtc,
    string DigitalSealSha256,
    DateTime CreatedAtUtc
);

public record CreateCreditDebitNoteCommand(
    string NoteType,
    int CustomerId,
    string CustomerRfc,
    string CustomerBusinessName,
    string RelatedInvoiceUuid,
    string RelatedInvoiceFolio,
    string CfdiRelationType,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal TaxVatAmount,
    decimal TaxRetentionAmount,
    decimal TotalAmount,
    string ConceptReason
);

public record BillingConceptItemDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    string ConceptGroupName,
    string SatProductServiceCode,
    string SatUnitCode,
    decimal DefaultUnitPrice,
    decimal VatRate,
    decimal VatRetentionRate,
    bool IsCashBillable,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateBillingConceptItemCommand(
    string ConceptCode,
    string ConceptName,
    string ConceptGroupName,
    string SatProductServiceCode,
    string SatUnitCode,
    decimal DefaultUnitPrice,
    decimal VatRate,
    decimal VatRetentionRate,
    bool IsCashBillable
);

public record SatPaymentMethodTermDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    string TermType,
    bool IsElectronic,
    bool RequiresVoucher,
    int DefaultDays,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateSatPaymentMethodTermCommand(
    string Code,
    string Description,
    string TermType,
    bool IsElectronic,
    bool RequiresVoucher,
    int DefaultDays
);

public record ClientBillingSchedulePolicyDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerRfc,
    string CustomerName,
    string BillingFrequency,
    bool EnforceStampBeforeDispatch,
    bool EnforceCartaPorteXml,
    int PaymentTermsDays,
    string? InvoiceCustomNotes,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateClientBillingSchedulePolicyCommand(
    int CustomerId,
    string CustomerRfc,
    string CustomerName,
    string BillingFrequency,
    bool EnforceStampBeforeDispatch,
    bool EnforceCartaPorteXml,
    int PaymentTermsDays,
    string? InvoiceCustomNotes
);

public record FiscalCancellationNoticeDto(
    int Id,
    int CompanyId,
    string DocumentUuid,
    string DocumentFolio,
    string DocumentType,
    string CancellationReasonSatCode,
    string? ReplacementUuid,
    string CancellationStatus,
    string RequestedBy,
    DateTime RequestedAtUtc,
    DateTime? ResponseReceivedAtUtc,
    string DigitalSignatureHash
);

public record CreateFiscalCancellationNoticeCommand(
    string DocumentUuid,
    string DocumentFolio,
    string DocumentType,
    string CancellationReasonSatCode,
    string? ReplacementUuid,
    string RequestedBy
);

public record InvoiceComplementAttachmentRecordDto(
    int Id,
    int CompanyId,
    string InvoiceUuid,
    string InvoiceFolio,
    string? RelatedContraReceiptFolio,
    string ComplementType,
    string? ComplementUuid,
    decimal AmountApplied,
    string Currency,
    DateTime AttachmentDateUtc,
    string AttachedBy,
    bool IsActive
);

public record CreateInvoiceComplementAttachmentCommand(
    string InvoiceUuid,
    string InvoiceFolio,
    string? RelatedContraReceiptFolio,
    string ComplementType,
    string? ComplementUuid,
    decimal AmountApplied,
    string Currency,
    string AttachedBy
);

public record BillingAndSatKpiDto(
    int ActiveCreditNotesCount,
    decimal TotalCreditNotesAmount,
    int ActiveDebitNotesCount,
    decimal TotalDebitNotesAmount,
    int PendingCancellationRequestsCount,
    int ActiveBillingConceptsCount,
    int ClientsWithMandatoryStampCount,
    decimal TotalComplementsAmount
);

public record FiscalConceptLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Descripcion,
    int? IdCuenta,
    string? Cuenta,
    int? IdCuentaContableProvision,
    string? ClaveUnidad,
    decimal IvaRate,
    decimal RetencionRate,
    bool AplicaCcp,
    string? ObjetoImp,
    string? CodigoSap,
    bool Ingreso,
    bool Egreso,
    int? IdAgrupacionConcepto,
    string Message
);

public record SaveFiscalConceptLegacyCommand(
    int Id,
    string? Codigo,
    string Descripcion,
    int? IdCuenta,
    string? Cuenta,
    int? IdCuentaContableProvision,
    string? ClaveUnidad,
    decimal IvaRate,
    decimal RetencionRate,
    bool AplicaCcp,
    string? ObjetoImp,
    string? CodigoSap,
    bool Ingreso,
    bool Egreso,
    int? IdAgrupacionConcepto,
    bool RequiresAccountingAccount,
    string? User
);

public record BillingConceptExternalSystemDto(
    int Id,
    int BillingConceptCatalogItemId,
    int ExternalSystemId,
    string ExternalCode,
    string Message
);

public record AddBillingConceptExternalSystemCommand(
    int ConceptId,
    int ExternalSystemId,
    string ExternalCode,
    string? User
);
