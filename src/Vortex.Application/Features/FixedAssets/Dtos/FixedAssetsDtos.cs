using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.FixedAssets.Dtos;

public record FixedAssetCategoryDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    decimal AnnualDepreciationRatePercent,
    string AccountingTemplateCode,
    bool IsActive
);

public record CapitalizableAssetDto(
    int Id,
    int CompanyId,
    int CategoryId,
    string CategoryName,
    string AssetCode,
    string EconomicNumber,
    string SerialVinNumber,
    string LicensePlates,
    string Brand,
    string Model,
    int ModelYear,
    string Capacity,
    string Description,
    DateTime AcquisitionDate,
    decimal AcquisitionCost,
    string Currency,
    decimal ExchangeRate,
    decimal SalvageValue,
    string Status,
    string CurrentLocationOrHub,
    bool IsMotorized,
    bool HasTelematicsGps,
    DateTime CreatedAtUtc
);

public record AssetTelemetryPositionDto(
    int Id,
    int CompanyId,
    int AssetId,
    string EconomicNumber,
    decimal Latitude,
    decimal Longitude,
    decimal AltitudeMeters,
    decimal SpeedKmh,
    decimal HeadingDegrees,
    decimal BatteryLevelPercent,
    decimal CumulativeOdometerKm,
    string TelematicsProvider,
    string LastStreetOrHighway,
    string MunicipalityOrZone,
    string StateOrProvince,
    bool PanicButtonPressed,
    bool IgnitionOn,
    DateTime PositionTimestampUtc
);

public record AssetBillingInvoiceDto(
    int Id,
    int CompanyId,
    int? AssetId,
    string AssetEconomicNumber,
    string InvoiceFolio,
    string FiscalUuid,
    int BeneficiaryId,
    string BeneficiaryName,
    string BeneficiaryTaxId,
    DateTime InvoiceDate,
    string Currency,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal TaxesAmount,
    decimal TotalAmount,
    string ConceptDescription,
    bool IsExportUsa,
    string AccountingEntryFolio,
    bool IsCancelled
);

public record AssetDepreciationPeriodDto(
    int Id,
    int CompanyId,
    int AssetId,
    string EconomicNumber,
    int FiscalYear,
    int FiscalMonth,
    decimal OpeningBookValue,
    decimal PeriodDepreciationAmount,
    decimal AccumulatedDepreciationAmount,
    decimal EndingBookValue,
    string JournalEntryFolio,
    bool IsProcessed
);

public record FixedAssetsSummaryDto(
    int TotalAssets,
    int ActiveMotorizedUnits,
    int ActiveTrailers,
    int AssetsInMaintenance,
    int InServiceTelematicsGps,
    decimal TotalCapitalizedValueMxn,
    decimal TotalAccumulatedDepreciationMxn,
    int ActiveInvoicesCount
);

public record CapitalizableAssetDetailDto(
    CapitalizableAssetDto Asset,
    FixedAssetCategoryDto? Category,
    AssetTelemetryPositionDto? LastPosition,
    List<AssetDepreciationPeriodDto> DepreciationPeriods,
    List<AssetBillingInvoiceDto> Invoices
);

public record CreateOrUpdateAssetPayload(
    int CategoryId,
    string AssetCode,
    string EconomicNumber,
    string SerialVinNumber,
    string LicensePlates,
    string Brand,
    string Model,
    int ModelYear,
    string Capacity,
    string Description,
    DateTime AcquisitionDate,
    decimal AcquisitionCost,
    string Currency,
    decimal ExchangeRate,
    decimal SalvageValue,
    int Status,
    string CurrentLocationOrHub,
    bool IsMotorized,
    bool HasTelematicsGps
);

public record CreateAssetCategoryPayload(
    string Code,
    string Name,
    string Description,
    decimal AnnualDepreciationRatePercent,
    string AccountingTemplateCode,
    bool IsActive
);

public record IngestTelemetryPositionPayload(
    int AssetId,
    decimal Latitude,
    decimal Longitude,
    decimal AltitudeMeters,
    decimal SpeedKmh,
    decimal HeadingDegrees,
    decimal BatteryLevelPercent,
    decimal CumulativeOdometerKm,
    string TelematicsProvider,
    string LastStreetOrHighway,
    string MunicipalityOrZone,
    string StateOrProvince,
    bool PanicButtonPressed,
    bool IgnitionOn
);

public record RegisterAssetInvoicePayload(
    int? AssetId,
    string InvoiceFolio,
    string FiscalUuid,
    int BeneficiaryId,
    string BeneficiaryName,
    string BeneficiaryTaxId,
    DateTime InvoiceDate,
    string Currency,
    decimal ExchangeRate,
    decimal SubtotalAmount,
    decimal TaxesAmount,
    decimal TotalAmount,
    string ConceptDescription,
    bool IsExportUsa,
    string AccountingEntryFolio
);

public record CalculateAssetDepreciationPayload(
    int AssetId,
    int FiscalYear,
    int FiscalMonth
);
