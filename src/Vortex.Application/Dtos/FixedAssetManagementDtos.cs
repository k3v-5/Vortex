using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record FixedAssetTypeDto(
    int Id,
    int CompanyId,
    string AssetTypeCode,
    string Name,
    string NameEnglish,
    string Status,
    bool ShowOnMap,
    int? MaintenancePayableAccountId,
    decimal AnnualDepreciationPercentage,
    int UsefulLifeMonths
);

public record CreateFixedAssetTypeRequest(
    string AssetTypeCode,
    string Name,
    string? NameEnglish,
    bool ShowOnMap,
    int? MaintenancePayableAccountId,
    decimal AnnualDepreciationPercentage,
    int UsefulLifeMonths
);

public record FixedAssetInvoiceConceptDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    int? DebitAccountId,
    int? CreditAccountId,
    int? AccountingAccountId,
    bool CountsForSales,
    bool IsAutomaticMaintenanceService,
    string Status
);

public record CreateFixedAssetInvoiceConceptRequest(
    string Code,
    string Name,
    int? DebitAccountId,
    int? CreditAccountId,
    int? AccountingAccountId,
    bool CountsForSales,
    bool IsAutomaticMaintenanceService
);

public record FixedAssetDisposalInvoiceDto(
    int Id,
    int CompanyId,
    string InvoiceFolio,
    string Series,
    int? AssetId,
    string AssetIdentifier,
    string AssetDescription,
    int? ConceptId,
    string ConceptName,
    string BuyerRfc,
    string BuyerName,
    string Currency,
    decimal ExchangeRate,
    decimal SalePrice,
    decimal Subtotal,
    decimal TaxRatePercentage,
    decimal TaxAmount,
    decimal RetentionAmount,
    decimal Total,
    decimal OriginalCost,
    decimal AccumulatedDepreciation,
    decimal NetBookValueAtSale,
    decimal AccountingGainLoss,
    string Status,
    string FiscalUuid,
    DateTime? StampedAtUtc,
    int? AccountingPolicyId,
    string Notes,
    string? CancellationReason
);

public record CreateFixedAssetDisposalInvoiceRequest(
    int AssetId,
    int ConceptId,
    string BuyerRfc,
    string BuyerName,
    string BuyerTaxRegime,
    string BuyerPostalCode,
    string Currency,
    decimal ExchangeRate,
    decimal SalePrice,
    decimal TaxRatePercentage,
    string Notes,
    string? ApprovalToken
);

public record StampFixedAssetDisposalInvoiceRequest(
    int InvoiceId
);

public record CancelFixedAssetDisposalInvoiceRequest(
    int InvoiceId,
    string CancellationReason,
    string? ApprovalToken
);

public record FixedAssetAcquisitionInvoiceDto(
    int Id,
    int CompanyId,
    string ProviderInvoiceFolio,
    string ProviderRfc,
    string ProviderName,
    DateTime InvoiceDateUtc,
    decimal TotalAmount,
    string Currency,
    int? AssignedAssetId,
    string AssignedAssetIdentifier,
    int? AssignedOrderId,
    string OrderFolio,
    string Status,
    string Notes
);

public record RegisterFixedAssetAcquisitionInvoiceRequest(
    string ProviderInvoiceFolio,
    string ProviderRfc,
    string ProviderName,
    DateTime InvoiceDateUtc,
    decimal TotalAmount,
    string Currency,
    int? AssignedAssetId,
    int? AssignedOrderId,
    string Notes
);

public record FixedAssetDepreciationLedgerDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalPeriodMonth,
    int AssetId,
    string AssetIdentifier,
    string AssetDescription,
    decimal AcquisitionCostMoi,
    decimal PriorAccumulatedDepreciation,
    decimal MonthlyDepreciationAmount,
    decimal NewAccumulatedDepreciation,
    decimal CurrentBookValue,
    decimal AppliedMonthlyPercentage,
    int AccountingPolicyId,
    string AccountingPolicyFolio,
    string PolicyStatus,
    bool PeriodIsClosed,
    bool CanCancel,
    DateTime GeneratedAtUtc,
    string GeneratedBy,
    DateTime? CanceledAtUtc,
    string? CanceledBy,
    string? CancellationReason
);

public record GenerateMonthlyDepreciationRequest(
    int FiscalYear,
    int FiscalPeriodMonth,
    int? AssetId,
    string? ApprovalToken
);

public record CancelMonthlyDepreciationPolicyRequest(
    int PolicyId,
    string CancellationReason,
    string? ApprovalToken
);

public record MobileAssetTelemetryPositionDto(
    int Id,
    int CompanyId,
    int AssetId,
    string EconomicNumber,
    string Brand,
    string Model,
    int ModelYear,
    string Plates,
    string SerialNumber,
    string AssetType,
    int? ModemId,
    double Latitude,
    double Longitude,
    string LocationDescription,
    double SpeedKmH,
    int SpeedLimitKmH,
    bool IgnitionStatus,
    double FuelLevelPercent,
    double BatteryVoltage,
    bool PanicButtonPressed,
    bool InGeofence,
    string GeofenceName,
    string OperationalStatus,
    DateTime LastPingUtc,
    bool HasActiveTrip,
    int? ActiveTripId,
    string ActiveTripFolio
);

public record UpdateAssetTelemetryRequest(
    int AssetId,
    double Latitude,
    double Longitude,
    string LocationDescription,
    double SpeedKmH,
    bool IgnitionStatus,
    double FuelLevelPercent,
    double BatteryVoltage,
    bool InGeofence,
    string? GeofenceName
);

public record AssetIdleUnitMonitoringDto(
    int Id,
    int CompanyId,
    int UnitOrAssetId,
    string EconomicNumber,
    string UnitStatus,
    int? YardId,
    string YardName,
    double IdleHours,
    string IdleReason,
    string Remarks,
    bool RequiresSupervisorAuthorization,
    bool IsAuthorizedToDispatch,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc
);

public record AuthorizeIdleUnitDispatchDto(
    int RecordId,
    string AuthorizedBy,
    string Remarks
);

public record FixedAssetKpiSummaryDto(
    int TotalAssetsTracked,
    int OperationalAssetsCount,
    int IdleAssetsCount,
    decimal TotalMoiValue,
    decimal TotalAccumulatedDepreciation,
    decimal MonthlyDepreciationExpense,
    int TotalDisposalInvoicesYtd,
    decimal TotalDisposalSalesAmount,
    decimal TotalAccountingGainLoss
);
