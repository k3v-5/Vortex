using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L788: brwconvenioventa.aspx
public record CommercialSalesAgreementBrowseLegacyDto(
    int Id,
    int CompanyId,
    string AgreementCode,
    string AgreementName,
    string BusinessUnitName,
    string ClientName,
    string OriginName,
    string? PositioningName,
    string DestinationName,
    string TripType,
    string CargoType,
    string? DriverPayType,
    decimal FreightCost,
    int BillingKilometers,
    int OperationalKilometers,
    decimal BilledPercentage,
    bool HasCcpIngress,
    bool HasCcpTransfer,
    bool DoNotStampEmptyDispatch,
    string Status);

public record SaveCommercialSalesAgreementBrowseLegacyRequest(
    int CompanyId,
    int? AgreementId,
    string AgreementCode,
    string AgreementName,
    string BusinessUnitName,
    string ClientName,
    string OriginName,
    string? PositioningName,
    string DestinationName,
    string TripType,
    string CargoType,
    string? DriverPayType,
    decimal FreightCost,
    int BillingKilometers,
    int OperationalKilometers,
    decimal BilledPercentage,
    bool HasCcpIngress,
    bool HasCcpTransfer,
    bool DoNotStampEmptyDispatch,
    string Status,
    bool CanEditInactiveAgreement,
    bool HasUnstampedOrders,
    string User);

public record DeleteCommercialSalesAgreementBrowseLegacyRequest(
    int CompanyId,
    int AgreementId,
    string DeletionReason,
    bool HasUnstampedOrders,
    string User);

// L789: brwconvenioventavehiculos.aspx
public record VehicleRouteTariffConfigLegacyDto(
    int Id,
    int CompanyId,
    string VehicleCategory,
    string TripType,
    string CargoType,
    string Modality,
    string ClientName,
    string? CorridorName,
    string? ZoneName,
    decimal PricePerKm,
    decimal TripRate,
    decimal VehicleUnitRate,
    decimal DriverPayPerKm,
    decimal DriverFixedPay,
    decimal DriverPercentagePay,
    decimal OtherCharge,
    bool IsReturnLeg,
    DateTime EffectiveFromUtc,
    bool IsActive,
    string? Notes);

public record UpsertVehicleRouteTariffConfigLegacyRequest(
    int CompanyId,
    int? TariffId,
    string VehicleCategory,
    string TripType,
    string CargoType,
    string Modality,
    string ClientName,
    string? CorridorName,
    string? ZoneName,
    decimal PricePerKm,
    decimal TripRate,
    decimal VehicleUnitRate,
    decimal DriverPayPerKm,
    decimal DriverFixedPay,
    decimal DriverPercentagePay,
    decimal OtherCharge,
    bool IsReturnLeg,
    DateTime EffectiveFromUtc,
    bool IsActive,
    string? Notes,
    string User);

public record BulkUpdateVehicleRouteTariffLegacyRequest(
    int CompanyId,
    string ClientName,
    string? CorridorName,
    string? ZoneName,
    bool IsReturnLeg,
    decimal PricePerKm,
    decimal TripRate,
    decimal VehicleUnitRate,
    decimal OtherCharge,
    DateTime EffectiveFromUtc,
    string? Notes,
    string User);

// L790: brwCotizador.aspx
public record FreightCostQuotationSegmentLegacyDto(
    int Id,
    int QuotationId,
    int OriginLocationId,
    string OriginName,
    int DestinationLocationId,
    string DestinationName);

public record FreightCostQuotationMetricsLegacyDto(
    decimal LitrosDieselTracto,
    decimal TotalDieselCost,
    decimal TotalDieselThermosCost,
    decimal SueldoOperador,
    decimal TotalGastos,
    decimal Utilidad,
    decimal IngresoPorKm,
    decimal CostoPorKm,
    decimal PctDieselTracto,
    decimal PctDieselThermo,
    decimal PctSueldo,
    decimal PctAutopistas,
    decimal PctGastosOperador,
    decimal PctGastos,
    decimal PctUtilidad);

public record FreightCostQuotationLegacyDto(
    int Id,
    int CompanyId,
    int ClientId,
    string ClientName,
    string? UnitNumber,
    string? Trailer1Number,
    string? Trailer2Number,
    string RouteSummary,
    decimal FreightAmount,
    decimal SettlementFreightAmount,
    decimal OperatorPayPercent,
    decimal Kilometers,
    decimal TractorYieldKmPerLiter,
    decimal DieselPricePerLiter,
    decimal Thermo1Liters,
    decimal Thermo2Liters,
    decimal SegmentTollsAmount,
    decimal CashTollsAmount,
    decimal OperatorExpensesAmount,
    decimal UreaAmount,
    FreightCostQuotationMetricsLegacyDto Metrics,
    IReadOnlyList<FreightCostQuotationSegmentLegacyDto> Segments);

public record SaveFreightCostQuotationLegacyRequest(
    int CompanyId,
    int? QuotationId,
    int ClientId,
    string ClientName,
    string? UnitNumber,
    string? Trailer1Number,
    string? Trailer2Number,
    string RouteSummary,
    decimal FreightAmount,
    decimal SettlementFreightAmount,
    decimal OperatorPayPercent,
    decimal Kilometers,
    decimal TractorYieldKmPerLiter,
    decimal DieselPricePerLiter,
    decimal Thermo1Liters,
    decimal Thermo2Liters,
    decimal SegmentTollsAmount,
    decimal CashTollsAmount,
    decimal OperatorExpensesAmount,
    decimal UreaAmount,
    string User);

public record AddFreightCostQuotationSegmentLegacyRequest(
    int CompanyId,
    int QuotationId,
    int OriginLocationId,
    string OriginName,
    int DestinationLocationId,
    string DestinationName,
    string User);

// L791: brwcotizadorcrm.aspx
public record CrmSalesQuotationLineLegacyDto(
    int Id,
    int QuotationId,
    int ConceptId,
    string ConceptName,
    decimal UnitPrice,
    decimal IvaRatePercent,
    decimal IvaAmount,
    decimal RetentionRatePercent,
    decimal RetentionAmount,
    decimal TotalAmount);

public record CrmSalesQuotationLegacyDto(
    int Id,
    int CompanyId,
    int CrmClientId,
    string ClientName,
    string ClientRfc,
    DateTime QuoteDateUtc,
    string CurrencyCode,
    decimal ExchangeRate,
    string Description,
    decimal Subtotal,
    decimal IvaAmount,
    decimal RetentionAmount,
    decimal TotalAmount,
    string Status,
    IReadOnlyList<CrmSalesQuotationLineLegacyDto> Lines);

public record SaveCrmSalesQuotationLegacyRequest(
    int CompanyId,
    int? QuotationId,
    int CrmClientId,
    string ClientName,
    string ClientRfc,
    DateTime QuoteDateUtc,
    string CurrencyCode,
    decimal ExchangeRate,
    string Description,
    string User);

public record AddCrmSalesQuotationLineLegacyRequest(
    int CompanyId,
    int QuotationId,
    int ConceptId,
    string ConceptName,
    decimal UnitPrice,
    decimal IvaRatePercent,
    decimal RetentionRatePercent,
    string User);

// L792: brwCriticosdeAlmacen.aspx
public record WarehouseCriticalStockItemLegacyDto(
    int Id,
    int CompanyId,
    string WarehouseCode,
    string WarehouseName,
    string ManagerName,
    string BaseName,
    string ProductFamily,
    string ProductCode,
    string ProductName,
    decimal CurrentStock,
    decimal MinStock,
    decimal MaxStock,
    string StockStatus,
    string ColorHex,
    string? LocationCode,
    string? ShelfCode,
    string? BinCode);

public record UpsertWarehouseCriticalStockItemLegacyRequest(
    int CompanyId,
    string WarehouseCode,
    string WarehouseName,
    string ManagerName,
    string BaseName,
    string ProductFamily,
    string ProductCode,
    string ProductName,
    decimal CurrentStock,
    decimal MinStock,
    decimal MaxStock,
    string? LocationCode,
    string? ShelfCode,
    string? BinCode,
    string User);

// L793: brwcuentasportalproveedores.aspx
public record VendorPortalAccountLegacyDto(
    int Id,
    int CompanyId,
    int SupplierId,
    string SupplierName,
    string PortalUsername,
    bool HasPasswordConfigured,
    bool IsActive);

public record UpsertVendorPortalAccountLegacyRequest(
    int CompanyId,
    int? AccountId,
    int SupplierId,
    string SupplierName,
    string PortalUsername,
    string Password,
    bool IsActive,
    string User);
