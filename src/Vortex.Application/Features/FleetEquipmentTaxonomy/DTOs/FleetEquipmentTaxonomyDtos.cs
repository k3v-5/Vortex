namespace Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;

public record FleetEquipmentTaxonomyKpiDto(
    int TotalManufacturers,
    int TotalActiveBrands,
    int TotalVehicleModels,
    int TotalProductFamilies,
    int TotalActiveSeries,
    int TotalTrackedSerialNumbers,
    int TotalCargoTypes,
    int TotalVehicleConfigs
);

public record EquipmentManufacturerDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string CountryOfOrigin,
    string Category,
    string TaxId,
    string? ContactEmail,
    string? SupportPhone,
    string? WebsiteUrl,
    bool IsActive,
    bool RequiresCertifiedTechnicians,
    bool HasDirectWarrantyChannel,
    string? Notes
);

public record CreateManufacturerRequest(
    int CompanyId,
    string Code,
    string Name,
    string CountryOfOrigin,
    string Category,
    string TaxId,
    string? ContactEmail,
    string? SupportPhone,
    string? WebsiteUrl,
    bool RequiresCertifiedTechnicians,
    bool HasDirectWarrantyChannel,
    string? Notes
);

public record EquipmentBrandDto(
    int Id,
    int CompanyId,
    int ManufacturerId,
    string ManufacturerName,
    string Code,
    string Name,
    string Segment,
    string? Description,
    bool IsOemApproved,
    bool IsActive
);

public record CreateBrandRequest(
    int CompanyId,
    int ManufacturerId,
    string Code,
    string Name,
    string Segment,
    string? Description,
    bool IsOemApproved
);

public record VehicleModelDto(
    int Id,
    int CompanyId,
    int BrandId,
    string BrandName,
    string ModelCode,
    string CommercialName,
    string VehicleCategory,
    string DefaultEngine,
    string AxleConfiguration,
    decimal GrossVehicleWeightRatingKg,
    string FuelType,
    int ExpectedLifespanKm,
    int DefaultPreventiveMaintenanceKm,
    bool IsActive
);

public record CreateVehicleModelRequest(
    int CompanyId,
    int BrandId,
    string ModelCode,
    string CommercialName,
    string VehicleCategory,
    string DefaultEngine,
    string AxleConfiguration,
    decimal GrossVehicleWeightRatingKg,
    string FuelType,
    int ExpectedLifespanKm,
    int DefaultPreventiveMaintenanceKm
);

public record ProductFamilyDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string ClassificationGroup,
    string SatExpenseClassification,
    string AccountingAccountCode,
    string DefaultCostCenter,
    bool RequiresBatchOrSerialNumber,
    bool IsActive
);

public record CreateProductFamilyRequest(
    int CompanyId,
    string Code,
    string Name,
    string ClassificationGroup,
    string SatExpenseClassification,
    string AccountingAccountCode,
    string DefaultCostCenter,
    bool RequiresBatchOrSerialNumber
);

public record EquipmentSeriesDto(
    int Id,
    int CompanyId,
    int VehicleModelId,
    string ModelCommercialName,
    string SeriesCode,
    int ProductionYear,
    string ChassisPrefix,
    string PowertrainConfiguration,
    decimal ListPriceMxn,
    int BaseWarrantyMonths,
    int BaseWarrantyKm,
    string EmissionStandard,
    string Status,
    bool IsActive
);

public record CreateEquipmentSeriesRequest(
    int CompanyId,
    int VehicleModelId,
    string SeriesCode,
    int ProductionYear,
    string ChassisPrefix,
    string PowertrainConfiguration,
    decimal ListPriceMxn,
    int BaseWarrantyMonths,
    int BaseWarrantyKm,
    string EmissionStandard,
    string Status
);

public record EquipmentSerialNumberDto(
    int Id,
    int CompanyId,
    int SeriesId,
    string SeriesCode,
    int? ProductFamilyId,
    string? ProductFamilyName,
    string SerialNumber,
    string ComponentType,
    string Status,
    string? CurrentVehicleUnitNumber,
    string? CurrentVehicleVin,
    DateTime ManufactureDateUtc,
    DateTime? InstallationDateUtc,
    bool IsActive
);

public record RegisterSerialNumberRequest(
    int CompanyId,
    int SeriesId,
    int? ProductFamilyId,
    string SerialNumber,
    string ComponentType,
    string Status,
    string? CurrentVehicleUnitNumber,
    string? CurrentVehicleVin,
    DateTime ManufactureDateUtc
);

public record CargoTypeCategoryDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string SatClaveProdServDefault,
    bool RequiresHazmatEndorsement,
    bool RequiresTemperatureControl,
    decimal? TargetTemperatureMinCelsius,
    decimal? TargetTemperatureMaxCelsius,
    bool RequiresSanitaryWashingCertificate,
    decimal InsuranceRiskFactor,
    bool IsActive
);

public record CreateCargoTypeRequest(
    int CompanyId,
    string Code,
    string Name,
    string SatClaveProdServDefault,
    bool RequiresHazmatEndorsement,
    bool RequiresTemperatureControl,
    decimal? TargetTemperatureMinCelsius,
    decimal? TargetTemperatureMaxCelsius,
    bool RequiresSanitaryWashingCertificate,
    decimal InsuranceRiskFactor
);

public record VehicleConfigurationTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    string SctNom012Classification,
    decimal MaxGrossWeightTon,
    int TotalAxles,
    int TotalTires,
    bool AllowsDoubleArticulatedFull,
    bool RequiresSctSpecialPermit,
    bool IsActive
);

public record CreateVehicleConfigRequest(
    int CompanyId,
    string Code,
    string Description,
    string SctNom012Classification,
    decimal MaxGrossWeightTon,
    int TotalAxles,
    int TotalTires,
    bool AllowsDoubleArticulatedFull,
    bool RequiresSctSpecialPermit
);

public record ModelYearFuelTargetDto(
    int Id,
    int CompanyId,
    int VehicleModelId,
    string ModelCommercialName,
    int ModelYear,
    string EngineFamily,
    decimal LoadedKmLiterTarget,
    decimal EmptyKmLiterTarget,
    decimal CombinedBaselineKmLiter,
    decimal FuelBonusThresholdKmLiter,
    decimal TariffPerKmChargeMxn,
    decimal MaxToleratedDeviationPercent,
    bool IsActive
);

public record CreateModelYearFuelTargetRequest(
    int CompanyId,
    int VehicleModelId,
    int ModelYear,
    string EngineFamily,
    decimal LoadedKmLiterTarget,
    decimal EmptyKmLiterTarget,
    decimal CombinedBaselineKmLiter,
    decimal FuelBonusThresholdKmLiter,
    decimal TariffPerKmChargeMxn,
    decimal MaxToleratedDeviationPercent
);


public record FuelPerformanceCategoryDto(
    int Id,
    int CompanyId,
    string Name,
    string Description,
    bool IsActive,
    string Message = ""
);

public record SaveFuelPerformanceCategoryRequest(
    int Id,
    int CompanyId,
    string Name,
    string? Description,
    string? User
);
