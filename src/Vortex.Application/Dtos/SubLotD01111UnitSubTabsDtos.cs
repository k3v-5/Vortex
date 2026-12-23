using System;

namespace Vortex.Application.Dtos;

public record UnitLegacyExtendedProfileDto(
    int Id,
    int CompanyId,
    int UnitId,
    string EconomicNumber,
    string Vin,
    string Plate,
    string UnitType,
    string UnitStatus,
    bool IsInWorkshop,
    string PreviousOperationalStatus,
    string UnitSubType,
    string UnitCategory,
    int? OwnerId,
    string OwnerName,
    string FuelType,
    int? LineOfBusinessId,
    int? CostCenterId,
    int? BusinessSubLineId,
    string MeasurementDevice,
    string ValeCategory,
    string FuelYieldCategory,
    string InsuranceInciso,
    bool IsLeased,
    int? LessorId,
    int LeaseMonthsTotal,
    int LeaseCurrentInstallment,
    decimal LeaseAmount,
    string LeaseCurrency,
    decimal MonthlyDepreciationPct,
    decimal RemainingDepreciableAmount,
    int? DebitAccountId,
    int? CreditAccountId,
    string OxxoGasCode,
    string MontoroCode,
    string ExternalCopilotGpsId,
    string Status);

public record SaveUnitLegacyExtendedProfileRequest(
    int CompanyId,
    int UnitId,
    string UnitSubType,
    string UnitCategory,
    int? OwnerId,
    string? OwnerName,
    string? FuelType,
    int? LineOfBusinessId,
    int? CostCenterId,
    int? BusinessSubLineId,
    string? MeasurementDevice,
    string? ValeCategory,
    string? FuelYieldCategory,
    string? InsuranceInciso,
    bool IsLeased = false,
    int? LessorId = null,
    int LeaseMonthsTotal = 0,
    int LeaseCurrentInstallment = 0,
    decimal LeaseAmount = 0m,
    string? LeaseCurrency = "MXN",
    decimal MonthlyDepreciationPct = 0m,
    decimal RemainingDepreciableAmount = 0m,
    int? DebitAccountId = null,
    int? CreditAccountId = null,
    string? OxxoGasCode = null,
    string? MontoroCode = null,
    bool EnforceOwnerOnTrailer = false,
    bool EnforceSctConfig = false,
    bool EnforceUnitCategory = false,
    bool EnforceInsuranceInciso = false,
    string? User = null);

public record ToggleUnitWorkshopStatusRequest(
    int CompanyId,
    int UnitId,
    bool EnterWorkshop,
    string? User = null);

public record UnitTollCardDto(
    int Id,
    int CompanyId,
    int UnitId,
    int SupplierId,
    string SupplierName,
    string CardNumber,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveUnitTollCardRequest(
    int Id,
    int CompanyId,
    int UnitId,
    int SupplierId,
    string? SupplierName,
    string CardNumber,
    string? User = null);

public record UnitAdditionalInsuranceDto(
    int Id,
    int CompanyId,
    int UnitId,
    int InsuranceCompanyId,
    string InsuranceCompanyName,
    string PolicyNumber,
    string CoverageType,
    decimal PolicyValueAmount,
    string PolicyValueLabel,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveUnitAdditionalInsuranceRequest(
    int Id,
    int CompanyId,
    int UnitId,
    int InsuranceCompanyId,
    string? InsuranceCompanyName,
    string PolicyNumber,
    string CoverageType,
    decimal PolicyValueAmount,
    string? PolicyValueLabel = null,
    string? User = null);

public record UnitGpsDeviceDetailDto(
    int Id,
    int CompanyId,
    int UnitId,
    string GpsType,
    DateTime? InstallationDateUtc,
    string ProviderCompany,
    string EquipmentType,
    string Network,
    string DeviceId,
    string SimNumber,
    decimal Price,
    string InvoiceNumber,
    string Observations,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveUnitGpsDeviceDetailRequest(
    int Id,
    int CompanyId,
    int UnitId,
    string GpsType,
    DateTime? InstallationDateUtc,
    string ProviderCompany,
    string EquipmentType,
    string Network,
    string DeviceId,
    string SimNumber,
    decimal Price,
    string? InvoiceNumber = null,
    string? Observations = null,
    string? User = null);

public record UnitSatCargoProductDto(
    int Id,
    int CompanyId,
    int UnitId,
    int SatProductId,
    string ClaveSat,
    string ProductDescription,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveUnitSatCargoProductRequest(
    int Id,
    int CompanyId,
    int UnitId,
    int SatProductId,
    string ClaveSat,
    string? ProductDescription = null,
    string? User = null);

public record UnitPerformanceCategoryRateDto(
    int Id,
    int CompanyId,
    int UnitId,
    int FuelPerformanceCategoryId,
    string CategoryName,
    decimal ExpectedYieldKmPerLiter,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveUnitPerformanceCategoryRateRequest(
    int Id,
    int CompanyId,
    int UnitId,
    int FuelPerformanceCategoryId,
    string? CategoryName,
    decimal ExpectedYieldKmPerLiter,
    string? User = null);

public record UnitTravelExpensePolicyDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    int? OwnerId,
    string OwnerName,
    string FuelCardNumber,
    string ElectronicTagNumber,
    decimal DailyAllowanceCapMxn,
    decimal TollCapMxn,
    decimal FuelCapMxn,
    decimal OtherExpenseCapMxn,
    string PolicySummary,
    bool IsPolicyActive,
    DateTime? EffectiveFromUtc,
    DateTime? EffectiveToUtc,
    string AuthorizedBy,
    string Status);

public record UnitTravelExpensePolicyHistoryDto(
    int Id,
    int CompanyId,
    int PolicyId,
    int UnitId,
    int VersionNumber,
    string ChangeReason,
    string PreviousPolicySummary,
    string NewPolicySummary,
    decimal PreviousDailyCapMxn,
    decimal NewDailyCapMxn,
    DateTime RecordedAtUtc,
    string RecordedBy);

public record SaveUnitTravelExpensePolicyRequest(
    int CompanyId,
    int UnitId,
    int? OwnerId,
    string? OwnerName,
    string? FuelCardNumber,
    string? ElectronicTagNumber,
    decimal DailyAllowanceCapMxn,
    decimal TollCapMxn,
    decimal FuelCapMxn,
    decimal OtherExpenseCapMxn,
    string PolicySummary,
    bool IsPolicyActive = true,
    DateTime? EffectiveFromUtc = null,
    DateTime? EffectiveToUtc = null,
    string? ChangeReason = null,
    string? User = null);
