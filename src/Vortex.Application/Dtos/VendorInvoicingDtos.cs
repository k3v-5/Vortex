using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record VendorBillPurchaseItemDto(
    int Id,
    int ItemNumber,
    string ProductServiceSatCode,
    string UnitOfMeasureSatCode,
    string InternalSku,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    decimal Discount,
    decimal IvaRatePercentage,
    decimal IvaAmount,
    decimal Total,
    int? LinkedPurchaseOrderItemId,
    int? LinkedWorkOrderPartId,
    string? Notes
);

public record VendorInvoiceAddendaDto(
    int Id,
    string AddendaFormat,
    string FieldKey,
    string FieldValue,
    string DataType,
    bool IsMandatory,
    DateTime CreatedAtUtc
);

public record VendorCarrierComplementDto(
    int Id,
    string CarrierPermitNumberSct,
    string VehicleTractorPlate,
    string DriverLicenseNumber,
    string DriverFullName,
    string OriginLocationAddress,
    string DestinationLocationAddress,
    decimal TotalDistanceKm,
    decimal TotalWeightTons,
    string SecuritySealNumber,
    bool IsVerifiedByLogistics,
    DateTime? VerifiedAtUtc,
    string? VerifiedByUsername
);

public record VendorInvoiceCancellationLogDto(
    int Id,
    string SatCancellationReasonCode,
    string? ReplacementFiscalUuid,
    DateTime RequestedAtUtc,
    string RequestedByUsername,
    string? CancellationNotes
);

public record VendorTaxInvoiceDto(
    int Id,
    int CompanyId,
    string InternalFolio,
    string Series,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime IssuedAtUtc,
    DateTime? StampedAtUtc,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    string VendorTaxRegime,
    string VendorPostalCode,
    string ReceiverRfc,
    string ReceiverLegalName,
    string CfdiUse,
    decimal SubtotalAmount,
    decimal DiscountAmount,
    decimal IvaAmount,
    decimal IvaWithholdingAmount,
    decimal IsrWithholdingAmount,
    decimal OtherTaxesAmount,
    decimal TotalAmount,
    decimal OutstandingBalance,
    decimal PaidAmount,
    string CurrencyCode,
    decimal ExchangeRate,
    VendorPaymentMethod PaymentMethod,
    string PaymentFormCode,
    VendorExpenseCategory ExpenseCategory,
    VendorInvoiceSatStatus SatStatus,
    DateTime? SatValidationDateUtc,
    string? SatValidationMessage,
    VendorTaxBlacklistStatus Blacklist69BStatus,
    DateTime? BlacklistCheckedAtUtc,
    VendorInvoiceApprovalStatus ApprovalStatus,
    string? ApprovedByUsername,
    DateTime? ApprovedAtUtc,
    string? ApprovalNotes,
    string? DigitalSealSha256,
    int? PurchaseOrderId,
    string? PurchaseOrderFolio,
    int? AccountingJournalEntryId,
    string? AccountingJournalEntryFolio,
    string? XmlStorageUri,
    string? PdfStorageUri,
    string? Notes,
    DateTime CreatedAtUtc,
    List<VendorBillPurchaseItemDto> Items,
    List<VendorInvoiceAddendaDto> Addendas,
    List<VendorCarrierComplementDto> CarrierComplements
);

public record VendorInvoiceSummaryKpiDto(
    int TotalInvoicesCount,
    int PendingValidationCount,
    int PendingApprovalCount,
    int ApprovedCount,
    int PostedToAccountingCount,
    decimal TotalAccountsPayableBalance,
    decimal TotalApprovedToPayAmount,
    decimal TotalWithheldTaxesAmount,
    int InvoicesWith69BAlertCount
);

public record RegisterVendorInvoiceRequest(
    int CompanyId,
    string Series,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime IssuedAtUtc,
    DateTime? StampedAtUtc,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    string VendorTaxRegime,
    string VendorPostalCode,
    string ReceiverRfc,
    string ReceiverLegalName,
    string CfdiUse,
    decimal SubtotalAmount,
    decimal DiscountAmount,
    decimal IvaAmount,
    decimal? IvaWithholdingAmount,
    decimal? IsrWithholdingAmount,
    decimal TotalAmount,
    string CurrencyCode,
    decimal ExchangeRate,
    VendorPaymentMethod PaymentMethod,
    string PaymentFormCode,
    VendorExpenseCategory ExpenseCategory,
    int? PurchaseOrderId,
    string? PurchaseOrderFolio,
    decimal? PurchaseOrderTotalExpected,
    string? XmlStorageUri,
    string? PdfStorageUri,
    string? Notes,
    List<RegisterVendorInvoiceItemRequest>? Items,
    Dictionary<string, string>? AddendaFields
);

public record RegisterVendorInvoiceItemRequest(
    int ItemNumber,
    string ProductServiceSatCode,
    string UnitOfMeasureSatCode,
    string InternalSku,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    decimal Discount,
    decimal IvaRatePercentage,
    decimal IvaAmount,
    decimal Total,
    int? LinkedPurchaseOrderItemId,
    int? LinkedWorkOrderPartId,
    string? Notes
);

public record ValidateVendorInvoiceSatRequest(
    int InvoiceId,
    VendorInvoiceSatStatus SatStatus,
    VendorTaxBlacklistStatus BlacklistStatus,
    string? ValidationMessage
);

public record AuthorizeVendorInvoiceRequest(
    int InvoiceId,
    string AuthorizerUsername,
    string? Notes,
    bool DualApprovalGranted
);

public record BatchPostVendorInvoicesRequest(
    int CompanyId,
    List<int> InvoiceIds,
    string PostedByUsername,
    string AccountingPeriodCode
);

public record BatchPostResultDto(
    int TotalProcessed,
    int TotalSucceeded,
    int TotalFailed,
    List<string> SuccessFolios,
    List<string> ErrorMessages
);

public record AttachVendorCarrierComplementRequest(
    int InvoiceId,
    string CarrierPermitNumberSct,
    string VehicleTractorPlate,
    string DriverLicenseNumber,
    string DriverFullName,
    string OriginLocationAddress,
    string DestinationLocationAddress,
    decimal TotalDistanceKm,
    decimal TotalWeightTons,
    string SecuritySealNumber,
    string VerifiedByUsername
);

public record RecordVendorInvoiceCancellationRequest(
    int InvoiceId,
    string SatCancellationReasonCode,
    string? ReplacementFiscalUuid,
    string RequestedByUsername,
    string CancellationReceiptXmlSnippet,
    string? CancellationNotes
);
