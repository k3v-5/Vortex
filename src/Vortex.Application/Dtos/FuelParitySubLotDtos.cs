using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record SaveAutoconsumoLoadRequest(
    int? RefillId,
    int CompanyId,
    int TankId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string? DriverName,
    string? PipaEconomicNumber,
    DateTime? LoadDate,
    decimal LitersCharged,
    string? Remision,
    decimal? LitersBeforeRefill,
    decimal GrossWeightKg,
    decimal TareWeightKg,
    decimal DensityDiesel,
    decimal UnitPriceNet,
    decimal IepsAmount,
    decimal IvaPercentage,
    decimal? TotalAmountOverride,
    decimal? SubtotalOverride,
    int? VendorInvoiceId,
    string? InvoiceFolio,
    string? InvoiceUuid,
    int? PurchaseOrderId,
    int? CreditNoteId,
    string? Remarks,
    string? RegisteredBy
);

public record AutoconsumoLoadResultDto(
    int RefillId,
    string RefillFolio,
    int TankId,
    string TankCode,
    decimal LitersBeforeRefill,
    decimal LitersCharged,
    decimal LitersAfterRefill,
    decimal NetWeightKg,
    decimal Subtotal,
    decimal IepsAmount,
    decimal IvaAmount,
    decimal TotalAmount,
    bool SentToAccountsPayable,
    string Message
);

public record FuelTaxBreakdownInputDto(
    decimal Liters,
    decimal UnitPrice,
    decimal IvaPercentage,
    decimal IepsFactorPerLiter,
    bool SplitIeps,
    bool PricesIncludeTax,
    decimal? NetTotalOverride,
    decimal UreaLiters,
    decimal UreaUnitPrice,
    decimal TankLiters
);

public record FuelTaxBreakdownResultDto(
    decimal BaseIvaAmount,
    decimal SubtotalAmount,
    decimal IepsFactorApplied,
    decimal IepsAmount,
    decimal IvaAmount,
    decimal TotalAmount,
    decimal ResolvedUnitPrice,
    decimal GalDiesel,
    decimal UreaSubtotal,
    decimal UreaIva,
    decimal UreaIeps,
    decimal UreaTotal,
    decimal GalUrea,
    decimal TankDifferenceLiters
);

public record SaveLegacyDieselChargeRequest(
    int? ChargeId,
    int CompanyId,
    int UnitId,
    string UnitCode,
    int DriverId,
    string DriverFullName,
    int? TripId,
    string? TripFolio,
    int? FuelVoucherId,
    string FuelType,
    DateTime DispatchedAtUtc,
    decimal Odometer,
    decimal PreviousOdometer,
    string TicketNumber,
    string? CardNumber,
    int? DieselSupplierId,
    int? DieselWarehouseId,
    int? UreaSupplierId,
    int? UreaWarehouseId,
    int? FuelStationId,
    string? StationName,
    decimal DieselLiters,
    decimal DieselUnitPrice,
    decimal IvaPercentage,
    decimal? IepsFactorOverride,
    bool? SplitIepsOverride,
    bool? PricesIncludeTaxOverride,
    decimal? NetTotalOverride,
    decimal UreaLiters,
    decimal UreaUnitPrice,
    decimal TankLiters,
    bool IsInitialLoad,
    string? Notes,
    string? RecordedBy
);

public record LegacyDieselChargeResultDto(
    int ChargeId,
    string Folio,
    FuelChargeStatus Status,
    FuelTaxBreakdownResultDto FiscalBreakdown,
    string Message
);

public record TripLogGpsFuelSummaryDto(
    bool TelemetryAvailable,
    int UnitId,
    string UnitEconomicNumber,
    DateTime? StartUtc,
    DateTime? EndUtc,
    double? StartOdometerKm,
    double? EndOdometerKm,
    double DistanceKm,
    decimal TotalLitersDispatched
);

public record TripLogDieselChargesReportDto(
    int? TripId,
    string? TripFolio,
    IReadOnlyList<FuelChargeDto> Charges,
    TripLogGpsFuelSummaryDto GpsSummary
);
