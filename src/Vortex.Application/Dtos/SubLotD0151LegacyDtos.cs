using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =========================================================================
// 1. abcFacturaActivoUSA.aspx — Factura Activo USA (Sin timbre PAC / PDF)
// =========================================================================
public sealed record SaveUsaFreightInvoiceLegacyRequest(
    int Id,
    int CompanyId,
    int BusinessUnitId,
    string? Serie,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string? CustomerAddress,
    string? PlaceOfIssue,
    string? PaymentConditions,
    string PaymentMethod,
    string PaymentForm,
    string CfdiUse,
    string Currency,
    decimal ExchangeRate,
    string? RelationTypeCode,
    string? PurchaseOrderFolio,
    string? Observations,
    bool SinTimbreFiscal,
    bool UpdateObservationsOnly,
    string? User);

public sealed record AddUsaFreightInvoiceItemLegacyRequest(
    int CompanyId,
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatRate,
    decimal RetentionVatRate,
    string? User);

public sealed record IssueUsaFreightInvoiceLegacyRequest(
    int CompanyId,
    string? User);

public sealed record CancelUsaFreightInvoiceLegacyRequest(
    int CompanyId,
    string? User);

public sealed record UsaFreightInvoiceLegacyDto(
    int InvoiceId,
    int CompanyId,
    int BusinessUnitId,
    string Serie,
    string Folio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    string Status,
    bool SinTimbreFiscal,
    string? InternalControlUuid,
    string? PdfDocumentTokenSha256,
    int ItemsCount,
    string? Observations,
    string Message);

// =========================================================================
// 2. abcFacturaClienteProveedorNeteo.aspx — Neteo Cliente / Proveedor CXP
// =========================================================================
public sealed record SaveCustomerVendorNeteoLegacyRequest(
    int Id,
    int CompanyId,
    int CustomerFreightInvoiceId,
    int VendorInvoiceId,
    decimal AmountToNeteo,
    DateTime ApplicationDateUtc,
    string CustomerInvoiceSourceTable,
    string? AgreementReference,
    string? User);

public sealed record CustomerVendorNeteoLegacyResultDto(
    int NeteoId,
    int CompanyId,
    string Folio,
    int CustomerFreightInvoiceId,
    string CustomerInvoiceFolio,
    decimal CustomerRemainingBalance,
    int VendorInvoiceId,
    string VendorInvoiceFolio,
    decimal VendorRemainingBalance,
    decimal AmountNeteado,
    DateTime ApplicationDateUtc,
    string Status,
    string Message);

// =========================================================================
// 3. abcFacturaCompra2.aspx — Factura de Compra / CXP Multi-Contable
// =========================================================================
public sealed record SaveVendorPurchaseInvoiceLegacyRequest(
    int Id,
    int CompanyId,
    string Series,
    string Folio,
    int BeneficiaryId,
    string VendorRfc,
    string VendorName,
    DateTime? DocumentDateUtc,
    DateTime PolicyDateUtc,
    DateTime? TentativePaymentDateUtc,
    int? PurchaseOrderId,
    int? MaintenanceWorkOrderId,
    int? ExpenseConceptId,
    string? ConceptNotes,
    string? VendorAccountType,
    int? BeneficiaryBankAccountId,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxRetIva,
    decimal TaxRetIsr,
    decimal TotalAmount,
    decimal SubtotalModified,
    decimal CfdiAdjustmentAmount,
    string Currency,
    decimal ExchangeRate,
    string PaymentMethodSat,
    string PaymentFormSat,
    string? UuidFiscal,
    bool HasXml,
    bool IsWithoutXml,
    bool IsVendorExemptFromXml,
    bool IsPaidWithPettyCash,
    string XmlReadMode,
    decimal? XmlSubtotal,
    decimal? XmlTotal,
    decimal? FuelSupplementSubtotal,
    decimal? FuelSupplementTotal,
    string? User);

public sealed record SaveVendorPayableCostCenterRequest(
    int Id,
    int CompanyId,
    int VendorPayableInvoiceId,
    string CostCenterCode,
    string CostCenterName,
    decimal Percentage,
    decimal Amount,
    string? Notes,
    string? User);

public sealed record ToggleVendorPayableFlagRequest(
    int CompanyId,
    bool Value,
    string? User);

public sealed record PostVendorPayablePolicyRequest(
    int CompanyId,
    bool ApplyAccounting,
    string? User);

public sealed record VendorPayableCostCenterDto(
    int Id,
    int VendorPayableInvoiceId,
    string CostCenterCode,
    string CostCenterName,
    decimal Percentage,
    decimal Amount,
    string? Notes);

public sealed record VendorPurchaseInvoiceLegacyDto(
    int InvoiceId,
    int CompanyId,
    string Series,
    string Folio,
    int BeneficiaryId,
    string VendorRfc,
    string VendorName,
    DateTime DocumentDateUtc,
    DateTime PolicyDateUtc,
    DateTime? TentativePaymentDateUtc,
    int? MaintenanceWorkOrderId,
    string? VendorAccountType,
    decimal Subtotal,
    decimal SubtotalModified,
    decimal CfdiAdjustmentAmount,
    decimal TotalAmount,
    bool IsDeferred,
    bool IsNonCreditable,
    string Status,
    string AccountingStatus,
    string VendorPortalValidationStatus,
    string? PolicyFolio,
    string? XmlMismatchWarning,
    IReadOnlyList<VendorPayableCostCenterDto> CostCenters,
    string Message);
