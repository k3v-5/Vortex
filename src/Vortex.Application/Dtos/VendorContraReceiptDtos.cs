using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record VendorContraReceiptInvoiceItemDto(
    int Id,
    int VendorContraReceiptId,
    int? PurchaseOrderId,
    string? PurchaseOrderFolio,
    string InvoiceSeries,
    string InvoiceFolio,
    string SatUuid,
    DateTime InvoiceDateUtc,
    DateTime DueDateUtc,
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetainedAmount,
    decimal IsrRetainedAmount,
    decimal TotalAmount,
    decimal AmountPaid,
    decimal PendingBalance,
    string AccountingExpenseAccountCode,
    string ExpenseConceptDescription,
    bool IsXmlValidatedAgainstSat,
    VendorTaxStatus TaxStatus
);

public record VendorContraReceiptDto(
    int Id,
    int CompanyId,
    string ContraReceiptFolio,
    int VendorId,
    string VendorRfc,
    string VendorBusinessName,
    DateTime ReceptionDateUtc,
    DateTime ScheduledPaymentDateUtc,
    ContraReceiptStatus Status,
    string Currency,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal VatTransferred16Amount,
    decimal VatTransferred8BorderAmount,
    decimal VatRetainedAmount,
    decimal IsrRetainedAmount,
    decimal TotalAmount,
    decimal TotalPaidAmount,
    decimal BalanceRemainingAmount,
    string PaymentMethodPreferred,
    string PaymentTermsNotes,
    string ReceptionNotes,
    string ReceivedByEmployeeName,
    string? ApprovedBySupervisorName,
    DateTime? ApprovedAtUtc,
    List<VendorContraReceiptInvoiceItemDto> Invoices
);

public record AddInvoiceItemToContraReceiptDto(
    int? PurchaseOrderId,
    string? PurchaseOrderFolio,
    string InvoiceSeries,
    string InvoiceFolio,
    string SatUuid,
    DateTime InvoiceDateUtc,
    DateTime DueDateUtc,
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetainedAmount,
    decimal IsrRetainedAmount,
    string AccountingExpenseAccountCode,
    string ExpenseConceptDescription
);

public record CreateVendorContraReceiptDto(
    int CompanyId,
    string ContraReceiptFolio,
    int VendorId,
    string VendorRfc,
    string VendorBusinessName,
    DateTime ScheduledPaymentDateUtc,
    string Currency,
    decimal ExchangeRate,
    string PaymentMethodPreferred,
    string PaymentTermsNotes,
    string ReceptionNotes,
    string ReceivedByEmployeeName,
    List<AddInvoiceItemToContraReceiptDto> Invoices
);

public record VendorTaxInvoiceValidationDto(
    int Id,
    int CompanyId,
    string SatUuid,
    string Series,
    string Folio,
    DateTime StampedDateUtc,
    string IssuerRfc,
    string IssuerBusinessName,
    string ReceiverRfc,
    string CfdiType,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal VatTransferred16,
    decimal VatTransferred8,
    decimal VatRetained,
    decimal IsrRetained,
    decimal Total,
    string PaymentMethod,
    string PaymentForm,
    string SatStatus,
    bool IsEfosBlacklisted,
    string EfosStatusDescription,
    bool IsAssignedToContraReceipt,
    int? AssignedContraReceiptId
);

public record RegisterVendorTaxInvoiceDto(
    int CompanyId,
    string SatUuid,
    string Series,
    string Folio,
    DateTime StampedDateUtc,
    string IssuerRfc,
    string IssuerBusinessName,
    string ReceiverRfc,
    string CfdiType,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal VatTransferred16,
    decimal VatTransferred8,
    decimal VatRetained,
    decimal IsrRetained,
    decimal Total,
    string PaymentMethod,
    string PaymentForm,
    string? RawXmlContent
);

public record DiotTaxTransactionRecordDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string BatchFolio,
    DiotVendorOperationType OperationType,
    string VendorType,
    string VendorRfc,
    string VendorBusinessName,
    string? ForeignTaxIdNumber,
    string CountryCode,
    string InvoiceSeriesAndFolio,
    string SatUuid,
    DateTime PaymentDisbursedDateUtc,
    string ElectronicPaymentFolioOrSpei,
    decimal BaseAmount16Vat,
    decimal PaidVat16Amount,
    decimal BaseAmount8VatBorder,
    decimal PaidVat8BorderAmount,
    decimal BaseAmount0Vat,
    decimal ExemptAmount,
    decimal RetainedVatAmount,
    decimal RetainedIsrAmount,
    decimal TotalDisbursedPaymentAmount,
    string ExpenseAccountCode,
    string ConceptNotes,
    bool IsIncludedInOfficialDeclarationFile
);

public record GenerateDiotBatchFileDto(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string GeneratedByUser
);

public record DiotBatchPackageDto(
    string BatchFolio,
    int FiscalYear,
    int FiscalMonth,
    int TotalRecordsCount,
    decimal TotalDisbursedAmount,
    decimal TotalVatPaid16,
    decimal TotalVatRetained,
    string OfficialTxtContent,
    DateTime GeneratedAtUtc,
    string DownloadFileName
);

public record DisbursementPaymentBeneficiaryDto(
    int Id,
    int CompanyId,
    string BeneficiaryCode,
    string Rfc,
    string BusinessName,
    string ContactName,
    string Email,
    string Telephone,
    string BankName,
    string BankClabe,
    string BankAccountNumber,
    string Currency,
    int CreditDaysDefault,
    decimal CreditLimitAmount,
    bool IsActive,
    string DefaultAccountingAccountCode,
    string Notes
);

public record CreateDisbursementPaymentBeneficiaryDto(
    int CompanyId,
    string BeneficiaryCode,
    string Rfc,
    string BusinessName,
    string ContactName,
    string Email,
    string Telephone,
    string BankName,
    string BankClabe,
    string BankAccountNumber,
    string Currency,
    int CreditDaysDefault,
    decimal CreditLimitAmount,
    string DefaultAccountingAccountCode,
    string? Notes
);

public record VendorContraReceiptDashboardSummaryDto(
    int TotalActiveContraReceipts,
    decimal TotalPayableBalanceAmount,
    int TotalPendingReviewInvoices,
    int TotalValidatedCfdisThisMonth,
    decimal TotalDisbursedThisMonth,
    int TotalEfosAlertsDetected,
    int TotalDiotRecordsCurrentPeriod,
    decimal TotalDiotVatCreditableAmount
);
