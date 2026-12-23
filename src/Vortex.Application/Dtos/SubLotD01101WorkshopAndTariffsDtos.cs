using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record WorkshopBaseOptionDto(int Id, string Code, string Name);

public sealed record WorkshopFacilityLegacyDto(
    int Id,
    int CompanyId,
    int OperatingBaseId,
    string OperatingBaseName,
    string Name,
    string? Description,
    string Status);

public sealed record SaveWorkshopFacilityLegacyRequest(
    int? Id,
    int CompanyId,
    int OperatingBaseId,
    string Name,
    string? Description,
    string? User);

public sealed record WorkshopTaskClassificationOptionDto(int Id, string Code, string Name);

public sealed record WorkshopSimpleTaskLegacyDto(
    int Id,
    int CompanyId,
    int ClassificationId,
    string ClassificationName,
    string Name,
    string Description,
    string Status);

public sealed record SaveWorkshopSimpleTaskLegacyRequest(
    int? Id,
    int CompanyId,
    int ClassificationId,
    string Name,
    string Description,
    string? User);

public sealed record MachineryTaskCatalogDto(
    int Id,
    int CompanyId,
    string Name,
    string Description,
    string Status);

public sealed record SaveMachineryTaskLegacyRequest(
    int? Id,
    int CompanyId,
    string Name,
    string Description,
    string? User);

public sealed record ModelYearFuelYieldTariffDto(
    int Id,
    int CompanyId,
    int ModelYear,
    decimal InitialYieldKmPerLiter,
    decimal? FinalYieldKmPerLiter,
    decimal TariffAmount,
    string Status);

public sealed record SaveModelYearFuelYieldTariffLegacyRequest(
    int? Id,
    int CompanyId,
    int ModelYear,
    decimal InitialYieldKmPerLiter,
    decimal? FinalYieldKmPerLiter,
    decimal TariffAmount,
    string? User);

public sealed record HondaFuelTariffCostingDto(
    int Id,
    int CompanyId,
    DateTime AuthorizedDateUtc,
    decimal NationalAverageDiesel,
    decimal YieldKmPerLiter,
    decimal DieselFactor,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public sealed record SaveHondaFuelTariffCostingLegacyRequest(
    int? Id,
    int CompanyId,
    DateTime AuthorizedDateUtc,
    decimal NationalAverageDiesel,
    decimal YieldKmPerLiter,
    decimal DieselFactor,
    string? User);

public sealed record ManeuverTariffServiceOptionDto(int Id, string ConceptCode, string ConceptName);

public sealed record ManeuverTariffProviderOptionDto(int Id, string Code, string LegalName, string TaxId);

public sealed record ManeuverTariffTaxOptionDto(int Id, string TaxKey, string LongName, decimal Percentage);

public sealed record ManeuverTariffCatalogsDto(
    IReadOnlyList<ManeuverTariffServiceOptionDto> ServiceTypes,
    IReadOnlyList<ManeuverTariffProviderOptionDto> Providers,
    IReadOnlyList<ManeuverTariffTaxOptionDto> VatRates,
    IReadOnlyList<ManeuverTariffTaxOptionDto> VatRetentionRates,
    IReadOnlyList<string> Currencies);

public sealed record ManeuverTariffLegacyDto(
    int Id,
    int CompanyId,
    int ProviderId,
    string ProviderName,
    int ServiceTypeId,
    string ServiceTypeName,
    decimal Amount,
    int VatPercentage,
    decimal VatAmount,
    int VatRetentionPercentage,
    decimal VatRetentionAmount,
    string Currency,
    decimal TotalAmount,
    bool ChargeToCustomer,
    bool PrintVoucher,
    bool OnCredit,
    string Status);

public sealed record SaveManeuverTariffLegacyRequest(
    int? Id,
    int CompanyId,
    int ProviderId,
    int ServiceTypeId,
    decimal Amount,
    int VatPercentage,
    int VatRetentionPercentage,
    string Currency,
    bool ChargeToCustomer,
    bool PrintVoucher,
    bool OnCredit,
    string? User);
