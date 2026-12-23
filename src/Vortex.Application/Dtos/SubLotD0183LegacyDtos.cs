using System;

namespace Vortex.Application.Dtos;

// ─── abcNotaCreditoCompletoProveedores.aspx (L382) ───

public sealed record VendorCreditNoteLegacyDto(
    int Id,
    int CompanyId,
    int SupplierId,
    string SupplierName,
    int BusinessUnitId,
    string Folio,
    string InvoiceFolio,
    string? InvoiceUuid,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal IsrRetentionAmount,
    decimal TotalAmount,
    string Status,
    string? Notes = null,
    string? Message = null);

public sealed record SaveVendorCreditNoteLegacyRequest(
    int Id,
    int CompanyId,
    int SupplierId,
    string SupplierName,
    int BusinessUnitId,
    string Folio,
    string InvoiceFolio,
    string? InvoiceUuid,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal IsrRetentionAmount,
    decimal TotalAmount,
    string? Notes = null,
    string User = "");

// ─── AbcOrdenDeCompra.aspx (L385) ───

public sealed record PurchaseOrderRequisitionValidationResultDto(
    bool IsValid,
    int RequisitionId,
    DateTime RequisitionDate,
    DateTime PurchaseOrderDate,
    string? Message = null,
    string? ErrorCode = null);

public sealed record ValidatePurchaseOrderRequisitionDateLegacyRequest(
    int CompanyId,
    int RequisitionId,
    DateTime OrderDate);

public sealed record StockAvailabilityValidationResultDto(
    bool IsAvailable,
    int ArticleId,
    decimal RequestedQuantity,
    decimal AvailableStock,
    string? Message = null);

public sealed record ValidateStockAvailabilityLegacyRequest(
    int CompanyId,
    int ArticleId,
    decimal Quantity,
    int WarehouseId);

// ─── abcNotaCreditoCompleto.aspx (L380) / abcNotaCreditoCompleto_V2.aspx (L381) ───

public sealed record CreditNoteAutomaticConceptLegacyDto(
    int Id,
    int CompanyId,
    string SatProductServiceCode,
    string ConceptCode,
    string ConceptName,
    string SatUnitCode,
    decimal DefaultVatRate);
