using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FleetMaster.Dtos;

public record UnitsMasterRowWave04Dto(
    int UnitId,
    string EconomicNumber,
    string Vin,
    string Plate,
    string Brand,
    int ModelYear,
    string UnitType,
    string Status,
    string? CivilInsuranceCompany,
    string? CivilPolicyNumber);

public record UnreleasedUnitHoldRowWave04Dto(
    int HoldId,
    int UnitId,
    string UnitEconomicNumber,
    int CustomerId,
    string CustomerName,
    string DestinationFacility,
    DateTime ArrivalAtFacilityUtc,
    decimal HoursOnSite,
    decimal MaxAllowedFreeHours,
    bool HasDemurrageCharge,
    decimal DemurrageAmountEstimated,
    string ReleaseStatus);

public record UnitByBaseRowWave04Dto(
    int UnitId,
    string EconomicNumber,
    string UnitType,
    string Status,
    int CurrentBaseId,
    string CurrentBaseName);

public record OperatingBaseSummaryWave04Dto(
    int BaseId,
    string Code,
    string Name,
    int UnitsCount);

public record UnitsByBaseResponseWave04Dto(
    IReadOnlyList<OperatingBaseSummaryWave04Dto> Bases,
    IReadOnlyList<UnitByBaseRowWave04Dto> Units);

public record ReassignUnitBaseWave04Request(
    int UnitId,
    int? TargetBaseId,
    string? Reason = null);

public record ReassignUnitBaseResultWave04Dto(
    int ReallocationId,
    int UnitId,
    int TargetBaseId,
    string TargetBaseName,
    string Message);

public record UnitAdditionalInsuranceRowWave04Dto(
    int Id,
    int UnitId,
    string InsuranceCompanyName,
    string PolicyNumber,
    string CoverageType,
    decimal PolicyValueAmount,
    string Status);

public record UnitTollTagRowWave04Dto(
    int Id,
    int UnitId,
    string EconomicNumber,
    string TagProvider,
    string TagCardNumber,
    string TagModality,
    decimal CurrentBalanceAmount,
    string Status);

public record IntermodalManeuverVoucherRowWave04Dto(
    int Id,
    string Folio,
    string VendorName,
    string? TripFolio,
    string? TractorUnitCode,
    string DriverFullName,
    DateTime VoucherDateUtc,
    decimal Amount,
    string Status);

public record VinBitacoraLinkRowWave04Dto(
    int LinkId,
    string CustomerName,
    string VinCode,
    string ReferenceCode,
    int? BitacoraId,
    bool IsLinked,
    string Status,
    string? CanceledBy);

public record ToggleVinBitacoraLinkWave04Request(
    int LinkRecordId,
    bool Relink,
    int? TargetBitacoraId,
    string? Reason = null);

public record PreBitacoraVinRowWave04Dto(
    int VinMasterId,
    string Vin,
    string OemManufacturer,
    string VehicleModel,
    int ModelYear,
    decimal WeightKg,
    string CurrentStatus,
    bool IsBilled,
    int? CurrentPreManifestId);

public record UpdatePreBitacoraVinWave04Request(
    int VinMasterId,
    decimal? WeightKg,
    int? TargetPreManifestId,
    bool MarkDeleted = false);

public record VinDistributorAddressRowWave04Dto(
    int VinMasterId,
    string Vin,
    string? DestinationDealershipCode,
    string DestinationDealershipName,
    string DestinationAddress,
    string DestinationCity,
    string DestinationState);

public record PendingVinBillingCounterRowWave04Dto(
    int QueueRecordId,
    string ClienteFactura,
    string FolioBitacora,
    string Vin,
    string LocalidadOrigen,
    string LocalidadDestino,
    decimal Importe,
    string Moneda);

public record PendingVinBillingSummaryWave04Dto(
    int PendingBillingCount,
    int PendingTariffCount,
    decimal TotalPendingAmount,
    IReadOnlyList<PendingVinBillingCounterRowWave04Dto> Items);
