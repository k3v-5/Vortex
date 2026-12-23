using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// Sub-lot D-01.170 DTOs & Requests (PARITY_MATRIX L902-L907)
// =================================================================================================

public record PendingDeliverySupportDocMonitorLegacyDto(
    int Id,
    int CompanyId,
    int SupportDocumentId,
    string BaseName,
    string BitacoraFolio,
    string UnitEconomicNumber,
    string OperatorName,
    string DocumentTypeName,
    DateTime DepartureDateUtc,
    bool HasMissingDocuments,
    int PendingDocumentCount,
    bool IsAuthorized,
    string AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string Observations);

public record SavePendingDeliverySupportDocLegacyRequest(
    int CompanyId,
    int SupportDocumentId,
    string BaseName,
    string BitacoraFolio,
    string UnitEconomicNumber,
    string OperatorName,
    string DocumentTypeName,
    DateTime? DepartureDateUtc,
    bool HasMissingDocuments,
    int PendingDocumentCount,
    string Observations,
    string? User);

public record FleetWarrantyClaimMonitorLegacyDto(
    int Id,
    int CompanyId,
    string ClaimFolio,
    string CarrierRigCode,
    string ModelCode,
    string EngineSerial,
    string VehicleVin,
    int ModelYear,
    string OemManufacturer,
    DateTime WarrantyExpirationDateUtc,
    decimal CurrentKm,
    decimal MileageLimitKm,
    decimal ClaimedAmount,
    decimal ApprovedAmount,
    string CreditNoteFolio,
    bool IsWarrantyActive,
    bool IsAlertHighlighted,
    string AlertReason,
    bool IsAuthorized,
    string AuthorizedBy);

public record SaveFleetWarrantyClaimLegacyRequest(
    int CompanyId,
    string ClaimFolio,
    string CarrierRigCode,
    string ModelCode,
    string EngineSerial,
    string VehicleVin,
    int ModelYear,
    string OemManufacturer,
    DateTime WarrantyExpirationDateUtc,
    decimal CurrentKm,
    decimal MileageLimitKm,
    decimal ClaimedAmount,
    decimal ApprovedAmount,
    string CreditNoteFolio,
    bool IsWarrantyActive,
    string? User);

public record PurchaseOrderProductMonitorLegacyDto(
    int Id,
    int CompanyId,
    string PurchaseOrderFolio,
    string ProductCode,
    string ProductName,
    string SupplierName,
    string RequesterName,
    decimal OrderedQuantity,
    decimal ReceivedQuantity,
    decimal PendingQuantity,
    decimal UnitCostAmount,
    decimal TotalCostAmount,
    string OrderItemStatus,
    bool IsAuthorized,
    string AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    int SupplierColorGroup);

public record SavePurchaseOrderMonitorLegacyRequest(
    int CompanyId,
    string PurchaseOrderFolio,
    string ProductCode,
    string ProductName,
    string SupplierName,
    string RequesterName,
    decimal OrderedQuantity,
    decimal ReceivedQuantity,
    decimal UnitCostAmount,
    string OrderItemStatus,
    string? User);

public record YardServiceMonitorLegacyDto(
    int Id,
    int CompanyId,
    string YardName,
    string VehicleVin,
    string UnitEconomicNumber,
    string ServiceCode,
    string ServiceTypeName,
    string OperatorName,
    decimal FrequencyKm,
    decimal CurrentKm,
    decimal Quantity,
    decimal UnitPrice,
    decimal TotalCost,
    string AlertLevel,
    string RowColorHex,
    bool UsesWhiteText,
    DateTime ExecutionDateUtc);

public record SaveYardServiceMonitorLegacyRequest(
    int CompanyId,
    string YardName,
    string VehicleVin,
    string UnitEconomicNumber,
    string ServiceCode,
    string ServiceTypeName,
    string OperatorName,
    decimal FrequencyKm,
    decimal CurrentKm,
    decimal Quantity,
    decimal UnitPrice,
    DateTime? ExecutionDateUtc,
    string? User);

public record VendorInstructionLetterLinkDto(
    string TariffId,
    string OrderId,
    string AssignmentId);

public record VendorInvoicePdfLinkDto(
    string InvoiceNumber,
    string PdfId,
    string PdfFileName,
    bool HasDownloadablePdf);

public record VendorInvoiceStatusMonitorLegacyDto(
    int Id,
    int CompanyId,
    string InternalFolio,
    string InvoiceFolio,
    string FiscalUuid,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    DateTime InvoiceDateUtc,
    string ExpenseCategory,
    decimal TotalAmount,
    decimal OutstandingBalance,
    string ApprovalStatus,
    string NormalizedOrdersCsv,
    IReadOnlyList<VendorInstructionLetterLinkDto> InstructionLetters,
    IReadOnlyList<VendorInvoicePdfLinkDto> InvoicePdfLinks);

public record VendorInvoiceFullAuditMonitorLegacyDto(
    int Id,
    int CompanyId,
    string InternalFolio,
    string InvoiceFolio,
    string FiscalUuid,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    DateTime InvoiceDateUtc,
    string ExpenseCategory,
    decimal TotalAmount,
    decimal OutstandingBalance,
    string ApprovalStatus,
    string SatStatus,
    string Blacklist69BStatus,
    bool IsFullAuditEligible,
    DateTime? PaymentDateUtc,
    string NormalizedOrdersCsv,
    IReadOnlyList<VendorInstructionLetterLinkDto> InstructionLetters,
    IReadOnlyList<VendorInvoicePdfLinkDto> InvoicePdfLinks);

public record VendorInvoiceFullMonitorSummaryLegacyDto(
    DateTime WindowStartUtc,
    DateTime WindowEndUtc,
    int TotalInvoices,
    int DownloadablePdfCount,
    decimal TotalBilledAmount,
    decimal TotalOutstandingAmount,
    IReadOnlyList<VendorInvoiceFullAuditMonitorLegacyDto> Items);

public record SaveVendorInvoiceStatusMonitorLegacyRequest(
    int CompanyId,
    string InternalFolio,
    string InvoiceFolio,
    string FiscalUuid,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    DateTime? InvoiceDateUtc,
    string ExpenseCategory,
    decimal TotalAmount,
    decimal OutstandingBalance,
    string ApprovalStatus,
    string SatStatus,
    string Blacklist69BStatus,
    string RawOrdersCsv,
    string RawCartasMatrix,
    string RawFacturasMatrix,
    bool IsFullAuditEligible,
    DateTime? PaymentDateUtc,
    string? User);
