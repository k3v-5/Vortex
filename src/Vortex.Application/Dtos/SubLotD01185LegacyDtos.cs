using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L993: brwPricingQuote.aspx (PricingParametrosSistemaValores)
public record PricingSystemParameterValueLegacyDto(
    int Id,
    int CompanyId,
    int PricingSystemParameterId,
    string ParameterCode,
    string ParameterName,
    DateTime StartEffectiveDateUtc,
    decimal Value,
    string Reference,
    int StatusReg);

public record SavePricingSystemParameterValueLegacyRequest(
    int Id,
    int CompanyId,
    int PricingSystemParameterId,
    DateTime? StartEffectiveDateUtc,
    decimal Value,
    string? Reference,
    string? User = null);

// L995: brwPricingTarifaXKM.aspx
public record PricingTariffPerKmCatalogsLegacyDto(
    IReadOnlyList<PricingLookupOptionLegacyDto> TripTypes,
    IReadOnlyList<PricingLookupOptionLegacyDto> CargoTypes,
    IReadOnlyList<PricingLookupOptionLegacyDto> TripModalities);

public record PricingTariffPerKmLegacyDto(
    int Id,
    int CompanyId,
    int TripTypeId,
    string TripTypeName,
    int CargoTypeId,
    string CargoTypeName,
    int TripModalityId,
    string TripModalityName,
    decimal PricePerKm,
    decimal DriverPayPerKm,
    decimal FixedPay,
    decimal PercentagePay,
    int StatusReg);

public record SavePricingTariffPerKmLegacyRequest(
    int Id,
    int CompanyId,
    int TripTypeId,
    string? TripTypeName,
    int CargoTypeId,
    string? CargoTypeName,
    int TripModalityId,
    string? TripModalityName,
    decimal PricePerKm,
    decimal DriverPayPerKm,
    decimal FixedPay,
    decimal PercentagePay,
    string? User = null);

// L997: brwProcesarFacturasProveedor.aspx
public record PendingVendorInvoiceProcessItemLegacyDto(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    string Series,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime IssuedAtUtc,
    decimal SubtotalAmount,
    decimal IvaAmount,
    decimal TotalAmount,
    string ApprovalStatus,
    bool AlreadyProcessedToCxp);

public record ProcessVendorInvoicesBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> VendorTaxInvoiceIds,
    bool AccountingEnabled = true,
    string? User = null);

public record ProcessVendorInvoiceRowResultLegacyDto(
    int VendorTaxInvoiceId,
    string FiscalUuid,
    int? CxpId,
    int? JournalVoucherId,
    string? JournalVoucherFolio,
    string Status,
    int? ErrorCode,
    string Message);

public record ProcessVendorInvoicesBatchResultLegacyDto(
    int TotalRequested,
    int SucceededCount,
    int FailedCount,
    string SummaryMessage,
    IReadOnlyList<ProcessVendorInvoiceRowResultLegacyDto> Results);
