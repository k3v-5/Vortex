using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcRutasClientes.aspx (L461) ───

public sealed record OperatorMatrixOptionLegacyDto(int Id, string Name);

public sealed record BrandCatalogOptionLegacyDto(int Id, string Name);

public sealed record ClientRouteTariffConfigLegacyDto(
    bool UsesOperatorSalaryMatrix,
    IReadOnlyList<OperatorMatrixOptionLegacyDto> OperatorMatrices,
    IReadOnlyList<BrandCatalogOptionLegacyDto> Brands);

public sealed record ClientRouteTariffRateDetailLegacyDto(
    int Id,
    DateTime EffectiveDate,
    string BillingTypePrimary,
    decimal RatePerVehicle,
    decimal RatePerTrip,
    decimal RatePerKm,
    decimal OtherCharge,
    string BillingTypeSecondary,
    decimal RatePerVehicleSec,
    decimal RatePerTripSec,
    decimal RatePerKmSec,
    decimal OtherChargeSec,
    decimal AutoHaulerCapacity,
    decimal FlagfallAmount,
    decimal BranchLineAmount,
    decimal TollTariffAmount);

public sealed record ClientRouteTariffBrandLegacyDto(int Id, int BrandId, string BrandName);

public sealed record ClientRouteTariffConceptLegacyDto(
    int Id,
    string ConceptCode,
    string ConceptName,
    decimal Amount,
    decimal VatAmount,
    decimal RetentionAmount);

public sealed record ClientRouteTariffConceptsSummaryDto(
    decimal TotalImporte,
    decimal TotalIva,
    decimal TotalRetencion,
    decimal NetoTotal,
    IReadOnlyList<ClientRouteTariffConceptLegacyDto> Items);

public sealed record ClientRouteDistributorRateLegacyDto(
    int Id,
    int DistributorId,
    string DistributorName,
    decimal TariffAmount,
    string Currency,
    DateTime EffectiveFrom,
    string Notes);

public sealed record ClientRouteTariffLegacyDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    int ManufacturerId,
    string ManufacturerName,
    int OriginLocalityId,
    int DestinationLocalityId,
    int OriginStateId,
    int DestinationStateId,
    int? AlternateLocalityId,
    string AlternateLocalityName,
    decimal Kilometers,
    string Corridor,
    string Zone,
    string Currency,
    DateTime EffectiveFrom,
    int? OperatorMatrixId,
    string LegacyStatus,
    string Notes,
    IReadOnlyList<ClientRouteTariffRateDetailLegacyDto> Rates,
    IReadOnlyList<ClientRouteTariffBrandLegacyDto> Brands,
    ClientRouteTariffConceptsSummaryDto ConceptsSummary,
    IReadOnlyList<ClientRouteDistributorRateLegacyDto> DistributorRates);

public sealed record SaveClientRouteTariffLegacyRequest(
    int Id,
    int CompanyId,
    int CustomerId,
    string? CustomerName,
    int ManufacturerId,
    string? ManufacturerName,
    int OriginLocalityId,
    int DestinationLocalityId,
    int OriginStateId,
    int DestinationStateId,
    int? AlternateLocalityId,
    string? AlternateLocalityName,
    decimal Kilometers,
    string? Corridor,
    string? Zone,
    string? Currency,
    DateTime EffectiveFrom,
    int? OperatorMatrixId,
    string? Notes,
    string? BillingTypePrimary,
    decimal RatePerVehicle,
    decimal RatePerTrip,
    decimal RatePerKm,
    decimal OtherCharge,
    string? BillingTypeSecondary,
    decimal RatePerVehicleSec,
    decimal RatePerTripSec,
    decimal RatePerKmSec,
    decimal OtherChargeSec,
    decimal AutoHaulerCapacity,
    string? BanderazoRaw,
    decimal BranchLineAmount,
    decimal TollTariffAmount,
    string? User);

public sealed record ClientRouteTariffSaveLegacyResultDto(
    int Id,
    string Message,
    ClientRouteTariffLegacyDto Data);

public sealed record AddClientRouteTariffBrandLegacyRequest(
    int CompanyId,
    int BrandId,
    string? BrandName,
    string? User);

public sealed record SaveClientRouteTariffConceptLegacyRequest(
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    decimal Amount,
    decimal VatAmount,
    decimal RetentionAmount,
    string? User);

public sealed record SaveClientRouteDistributorRateLegacyRequest(
    int CompanyId,
    int DistributorId,
    string? DistributorName,
    decimal TariffAmount,
    string? Currency,
    DateTime EffectiveFrom,
    string? Notes,
    string? User);

// ─── abcSalarioMinimo.aspx (L463) ───

public sealed record MinimumWageScheduleLegacyDto(
    int Id,
    int CompanyId,
    DateTime Fecha,
    decimal Importe,
    string Notes);

public sealed record SaveMinimumWageScheduleLegacyRequest(
    int Id,
    int CompanyId,
    DateTime Fecha,
    decimal Importe,
    string? Notes,
    string? User);

public sealed record MinimumWageSaveLegacyResultDto(
    int Id,
    string Message,
    MinimumWageScheduleLegacyDto Data);
