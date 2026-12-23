using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1082: brwReporteDevolucionesPrestamos.aspx
// ============================================================================

public record LoanReturnHeaderLegacyDto(
    int AssignmentId,
    int TypeId,
    int SubTypeId,
    string LoanTypeName,
    string SubTypeName,
    string DestinationText,
    string Observations,
    string Status,
    int TotalDetails,
    decimal TotalAssignedQty,
    decimal TotalReturnedQty,
    decimal TotalPendingQty);

public record LoanReturnDetailLegacyDto(
    int DetailId,
    int HeaderId,
    int WorkerId,
    string WorkerName,
    int UnitId,
    string UnitEconomicNumber,
    decimal AssignedQty,
    decimal ConfirmedQty,
    decimal ReturnedQty,
    decimal PendingQty,
    string Status);

public record LoanReturnProductItemLegacyDto(
    int ProductItemId,
    int DetailId,
    int ProductId,
    int WarehouseId,
    decimal RequestedQty,
    decimal AssignedQty,
    decimal ConfirmedQty,
    decimal ReturnedQty,
    decimal PendingQty,
    bool ChargeOperator,
    string Status);

public record LoanReturnLineQuantityRequest(
    int ProductItemId,
    decimal QuantityToReturn,
    int ChargeOperatorQty);

public record SubmitLoanProductReturnQuantitiesLegacyRequest(
    int CompanyId,
    int DetailId,
    IReadOnlyList<LoanReturnLineQuantityRequest> Items,
    string? PerformedBy = null);

public record BulkReturnAllLoanProductsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> DetailIds,
    string? PerformedBy = null);

public record LoanReturnOperationResultLegacyDto(
    int AffectedCount,
    decimal TotalReturnedQty,
    string Message);

// ============================================================================
// L1083: brwreportediotsat.aspx
// ============================================================================

public record DiotSatReportItemLegacyDto(
    int Id,
    int FiscalYear,
    int FiscalMonth,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string ThirdPartyType,
    string OperationType,
    decimal BasePaidAt16Vat,
    decimal BasePaidAt8VatBorder,
    decimal BasePaidAt0Vat,
    decimal ExemptAmount,
    decimal RetainedVatAmount,
    decimal TotalPaidAmount,
    string FiscalUuid,
    string BatchLayoutLine);

public record DiotSatReportResultLegacyDto(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    int VendorCount,
    decimal TotalBase16,
    decimal TotalBase8,
    decimal TotalBase0,
    decimal TotalExempt,
    decimal TotalRetainedVat,
    decimal TotalPaidAmount,
    IReadOnlyList<DiotSatReportItemLegacyDto> Items);

// ============================================================================
// L1084: brwReporteEntradaAlmacen.aspx
// ============================================================================

public record WarehouseInboundReportItemLegacyDto(
    long ReceiptId,
    string ReceiptFolio,
    long? PurchaseOrderId,
    string PurchaseOrderFolio,
    string SupplierName,
    string SupplierRfc,
    string SupplierInvoiceOrRemision,
    DateTime ReceiptDateUtc,
    string ReceivedByEmployeeName,
    string Currency,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal VatAmount,
    decimal TotalAmount,
    string Status,
    IReadOnlyList<string> MatchedProductCodes,
    decimal MatchedLinesTotalCost);

public record WarehouseInboundReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal GrandTotalAmount,
    IReadOnlyList<WarehouseInboundReportItemLegacyDto> Items);

// ============================================================================
// L1085: brwReporteEstadosCuentaClientes.aspx
// ============================================================================

public record CustomerStatementInvoiceItemLegacyDto(
    int InvoiceId,
    string Serie,
    string Folio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    DateTime CreatedAtUtc,
    DateTime? TimbradoAtUtc,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalMxn,
    decimal TotalUsd,
    string Currency,
    string Status,
    string FiscalUuid,
    bool HasDocumentsReady);

public record CustomerStatementReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalMxn,
    decimal TotalUsd,
    IReadOnlyList<CustomerStatementInvoiceItemLegacyDto> Items);

public record CreateContraReceiptFromStatementLegacyRequest(
    int CompanyId,
    int CustomerId,
    string CustomerName,
    IReadOnlyList<int> InvoiceIds,
    string? ReceivedBy = null,
    string? Comments = null,
    string? PerformedBy = null);

public record CreateContraReceiptFromStatementResultLegacyDto(
    int ContraReceiptId,
    string ContraReceiptFolio,
    int LinkedInvoicesCount,
    decimal TotalLinkedAmount,
    string Message);

// ============================================================================
// L1086: brwReporteEvidenciasCliente.aspx
// ============================================================================

public record CustomerEvidenceReportItemLegacyDto(
    int Id,
    string DossierFolio,
    string TripFolio,
    string ClientName,
    string DriverName,
    string TractorNumber,
    string AttachmentTypeCode,
    string AttachmentTypeName,
    int UploadedDocumentsCount,
    int ValidatedDocumentsCount,
    bool IsReleasedForBilling,
    string Status,
    DateTime CreatedAtUtc,
    string DocumentNotes);

public record CustomerEvidenceReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    int ReleasedCount,
    int TotalUploadedDocs,
    IReadOnlyList<CustomerEvidenceReportItemLegacyDto> Items);

// ============================================================================
// L1087: brwReporteExistenciaPorAlmacen.aspx
// ============================================================================

public record WarehouseStockReportItemLegacyDto(
    long StockItemId,
    long WarehouseStoreId,
    string WarehouseCode,
    long ProductId,
    string ProductCode,
    string Description,
    string FamilyCategory,
    string BinLocation,
    string Aisle,
    string Rack,
    string Shelf,
    string UnitOfMeasure,
    decimal CurrentPhysicalStock,
    decimal MinimumStock,
    decimal MaximumStock,
    decimal ReorderPoint,
    decimal AverageUnitCost,
    decimal TotalInventoryValue);

public record WarehouseStockByWarehouseReportResultLegacyDto(
    int CompanyId,
    IReadOnlyList<string> AvailableWarehouses,
    int RowCount,
    decimal TotalPhysicalUnits,
    decimal TotalInventoryValuationMxn,
    IReadOnlyList<WarehouseStockReportItemLegacyDto> Items);
