using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L740: brwConciliarArrendamientoFactura.aspx
public record LeaseInvoiceReconciliationMarginLegacyDto(
    int VendorInvoiceId,
    string InvoiceFolio,
    decimal InvoiceTotalAmount,
    decimal LinkedLeaseTotal,
    decimal MarginToleranceMxn,
    decimal VarianceAmount,
    bool CanSendToCxP,
    string ValidationMessage,
    int? LinkedCxPId,
    bool CanEdit);

public record LinkLeaseUnitToInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    int UnitId,
    decimal LeaseAmount,
    string? Notes,
    string User);

public record UnlinkLeaseUnitsFromInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> UnitIds,
    string User);

public record SendLeaseInvoiceToCxPLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    string User);

public record LeaseInvoiceUnitLinkLegacyDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    int VendorId,
    string InvoiceFolio,
    string FiscalUuid,
    int UnitId,
    string EconomicNumber,
    string UnitSubtype,
    decimal LeaseAmount,
    decimal InvoiceTotalAmount,
    int? LinkedCxPId,
    string Status);

// L741: brwConciliarCargasBitacoras.aspx
public record LinkFuelLoadToTripBitacorasLegacyRequest(
    int CompanyId,
    int FuelLoadingEventId,
    List<int> TripAssignmentIds,
    bool IsFuelLoadSettled,
    string User);

public record UnlinkFuelLoadTripBitacorasLegacyRequest(
    int CompanyId,
    int FuelLoadingEventId,
    List<int> LinkRecordIds,
    string User);

public record FuelLoadTripBitacoraLinkLegacyDto(
    int Id,
    int CompanyId,
    int FuelLoadingEventId,
    string FuelLoadingFolio,
    int UnitId,
    string EconomicNumber,
    int TripAssignmentId,
    string TripBitacoraFolio,
    string OperatorName,
    DateTime FuelDateUtc,
    decimal LitersLoaded,
    decimal KilometersDelta,
    decimal CalculatedYieldKmL,
    bool IsSettled,
    string Status);

// L742: brwConciliarCargasDieselConCxP.aspx
public record UpdateFuelLoadLitersOrPriceLegacyRequest(
    int CompanyId,
    int FuelLoadingEventId,
    decimal NewLiters,
    decimal? NewUnitPrice,
    string User);

public record LinkFuelLoadsToCxPLegacyRequest(
    int CompanyId,
    int CxPInvoiceId,
    List<int> FuelLoadingEventIds,
    string User);

public record UnlinkFuelLoadsFromCxPLegacyRequest(
    int CompanyId,
    int CxPInvoiceId,
    List<int> FuelLoadingEventIds,
    string User);

public record FuelLoadCxPLinkLegacyDto(
    int Id,
    int CompanyId,
    int CxPInvoiceId,
    string CxPFolio,
    int VendorId,
    string VendorName,
    int FuelLoadingEventId,
    int? VoucherId,
    string EconomicNumber,
    decimal Liters,
    decimal UnitPrice,
    decimal LineAmount,
    string Status);

// L743: brwConciliarCargasDieselFactura.aspx
public record UpdateFuelInvoiceCommissionLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    decimal DiscountAmount,
    decimal CommissionAmount,
    decimal CommissionVatAmount,
    string User);

public record LinkFuelLoadsToVendorInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> FuelLoadingEventIds,
    string User);

public record UnlinkFuelLoadsFromVendorInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> FuelLoadingEventIds,
    string User);

public record SendFuelInvoiceReconciliationToCxPLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    string User);

public record FuelInvoiceMarginEvaluationLegacyDto(
    int VendorInvoiceId,
    string InvoiceFolio,
    decimal InvoiceTotalAmount,
    decimal DiscountAmount,
    decimal CommissionAmount,
    decimal CommissionVatAmount,
    decimal ExpectedInvoiceNet,
    decimal LinkedChargesTotal,
    decimal VarianceAmount,
    bool MarginRuleEnabled,
    bool CanSendToCxP,
    string ValidationMessage,
    int? LinkedCxPId);

public record FuelInvoiceChargeLinkLegacyDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    int VendorId,
    string InvoiceFolio,
    string FiscalUuid,
    int FuelLoadingEventId,
    int? VoucherId,
    string EconomicNumber,
    decimal Liters,
    decimal UnitPrice,
    decimal LineAmount,
    decimal InvoiceDiscount,
    decimal InvoiceCommission,
    decimal InvoiceCommissionVat,
    int? LinkedCxPId,
    string Status);

// L744: brwConciliarCasetasFactura.aspx
public record LinkOrUnlinkTollTicketsInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    string ActionType,
    List<int> IaveTagTransactionIds,
    string User);

public record SendTollInvoiceToCxPLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    string User);

public record TollTicketInvoiceLinkLegacyDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    int VendorId,
    string InvoiceFolio,
    int IaveTagTransactionId,
    string TagNumber,
    string EconomicNumber,
    string TollBoothName,
    DateTime CrossingDateUtc,
    decimal TollAmount,
    int? LinkedCxPId,
    string Status);

// L745: brwConciliarCasetasIAVE.aspx
public record IaveExcelImportRowLegacyDto(
    string TagNumber,
    string VehicleUnitNumber,
    string TollBoothName,
    DateTime CrossingDateTimeUtc,
    decimal CrossingAmount);

public record ReconcileIaveWithInvoiceBatchLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> IaveTagTransactionIds,
    string User);

public record UnlinkIaveFromInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> IaveTagTransactionIds,
    string User);

public record ImportIaveExcelToInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<IaveExcelImportRowLegacyDto> Rows,
    string User);

public record SendIaveInvoiceToCxPLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    string User);

public record IaveInvoiceMarginLegacyDto(
    int VendorInvoiceId,
    string InvoiceFolio,
    decimal InvoiceTotalAmount,
    decimal LinkedCrossingsTotal,
    decimal MarginToleranceMxn,
    decimal VarianceAmount,
    bool CanSendToCxP,
    string ValidationMessage,
    int? LinkedCxPId);

public record IaveInvoiceExcelLinkLegacyDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    string InvoiceFolio,
    int IaveTagTransactionId,
    string TagNumber,
    string VehicleUnitNumber,
    string TollBoothName,
    DateTime CrossingDateTimeUtc,
    decimal CrossingAmount,
    string SourceMode,
    int? LinkedCxPId,
    string Status);
