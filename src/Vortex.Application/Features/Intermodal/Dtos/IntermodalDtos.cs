using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Intermodal.Dtos;

public record IntermodalContainerDto(
    int Id,
    int CompanyId,
    string ContainerNumber,
    string SizeType,
    string ShippingLine,
    string OwnerOrLessor,
    decimal TareWeightKg,
    decimal MaxPayloadKg,
    string? SealNumber,
    string? CustomsDeclarationNumber,
    string CurrentLocationOrHub,
    string Status,
    bool IsDamaged,
    string? DamageNotes,
    DateTime CreatedAtUtc
);

public record ForeignUnitInterchangeDto(
    int Id,
    int CompanyId,
    string UnitEconomicNumber,
    string ForeignCarrierLine,
    string ForeignPlateNumber,
    string PlateState,
    string UnitType,
    string VinNumber,
    string InterchangeStatus,
    DateTime? DotInspectionDateUtc,
    DateTime? SctAuthorizationDateUtc,
    bool HasGpsTracking,
    string? Notes,
    DateTime CreatedAtUtc
);

public record ForeignBoxMovementDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    int ForeignUnitId,
    string BoxEconomicNumber,
    string ForeignCarrierLine,
    string MovementType,
    DateTime MovementDateUtc,
    int? TripAssignmentId,
    string? TripFolio,
    int? CustomerId,
    string CustomerName,
    string SubCustomer,
    string DestinationWarehouse,
    string? TransferCarrierName,
    DateTime? BorderCrossingDateUtc,
    bool PendingCustomsClearance,
    bool PendingDataSubmission,
    decimal MovementCostMxn,
    decimal MovementCostUsd,
    string Status,
    string? Comments,
    DateTime CreatedAtUtc
);

public record TeamDriverCrewDto(
    int Id,
    int CompanyId,
    string TeamCode,
    string TeamName,
    int PrimaryDriverEmployeeId,
    string PrimaryDriverName,
    int SecondaryDriverEmployeeId,
    string SecondaryDriverName,
    string AssignedTractorEconomicNumber,
    string SplitType,
    decimal PrimaryDriverSplitPercentage,
    decimal SecondaryDriverSplitPercentage,
    decimal BonusPerMileRate,
    bool IsCertifiedHazmat,
    bool IsCertifiedFastC_TPAT,
    bool IsActive,
    DateTime? EffectiveStartDateUtc,
    DateTime? EffectiveEndDateUtc,
    string? Remarks,
    DateTime CreatedAtUtc
);

public record DollyTrailerLinkDto(
    int Id,
    int CompanyId,
    string ConfigurationCode,
    string DollyEconomicNumber,
    string LeadTrailerEconomicNumber,
    string RearTrailerEconomicNumber,
    string SctFullPermitFolio,
    DateTime SctPermitValidityDateUtc,
    decimal TotalCombinationWeightTons,
    decimal TotalCombinationLengthMeters,
    bool HasAutomaticBrakingAbs,
    bool HasElectronicStabilityControl,
    bool IsActive,
    string? Notes,
    DateTime CreatedAtUtc
);

public record IntermodalDashboardSummaryDto(
    int TotalContainersInYard,
    int TotalForeignUnitsAuthorized,
    int ActiveForeignBoxMovements,
    int ActiveTeamDriverCrews,
    int ActiveFullDollyCombinations,
    int PendingCustomsCrossingsCount,
    decimal TotalMovementCostMxn,
    decimal TotalMovementCostUsd
);

public record CreateOrUpdateContainerPayload(
    string ContainerNumber,
    string SizeType,
    string ShippingLine,
    string OwnerOrLessor,
    decimal TareWeightKg,
    decimal MaxPayloadKg,
    string? SealNumber,
    string? CustomsDeclarationNumber,
    string CurrentLocationOrHub,
    string Status,
    bool IsDamaged,
    string? DamageNotes
);

public record CreateOrUpdateForeignUnitPayload(
    string UnitEconomicNumber,
    string ForeignCarrierLine,
    string ForeignPlateNumber,
    string PlateState,
    string UnitType,
    string VinNumber,
    string InterchangeStatus,
    DateTime? DotInspectionDateUtc,
    DateTime? SctAuthorizationDateUtc,
    bool HasGpsTracking,
    string? Notes
);

public record RegisterForeignBoxMovementPayload(
    int ForeignUnitId,
    string BoxEconomicNumber,
    string ForeignCarrierLine,
    string MovementType,
    DateTime MovementDateUtc,
    int? TripAssignmentId,
    string? TripFolio,
    int? CustomerId,
    string CustomerName,
    string SubCustomer,
    string DestinationWarehouse,
    string? TransferCarrierName,
    DateTime? BorderCrossingDateUtc,
    bool PendingCustomsClearance,
    bool PendingDataSubmission,
    decimal MovementCostMxn,
    decimal MovementCostUsd,
    string? Comments
);

public record CreateOrUpdateTeamCrewPayload(
    string TeamCode,
    string TeamName,
    int PrimaryDriverEmployeeId,
    string PrimaryDriverName,
    int SecondaryDriverEmployeeId,
    string SecondaryDriverName,
    string AssignedTractorEconomicNumber,
    string SplitType,
    decimal PrimaryDriverSplitPercentage,
    decimal SecondaryDriverSplitPercentage,
    decimal BonusPerMileRate,
    bool IsCertifiedHazmat,
    bool IsCertifiedFastC_TPAT,
    string? Remarks
);

public record CreateOrUpdateDollyLinkPayload(
    string ConfigurationCode,
    string DollyEconomicNumber,
    string LeadTrailerEconomicNumber,
    string RearTrailerEconomicNumber,
    string SctFullPermitFolio,
    DateTime SctPermitValidityDateUtc,
    decimal TotalCombinationWeightTons,
    decimal TotalCombinationLengthMeters,
    bool HasAutomaticBrakingAbs,
    bool HasElectronicStabilityControl,
    string? Notes
);
