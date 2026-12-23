using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FleetTeams.DTOs;

public record FleetTeamCrewDto(
    int Id,
    int CompanyId,
    string TeamCode,
    string Name,
    int TractorUnitId,
    string TractorUnitEconomicNumber,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int? SecondaryOperatorId,
    string SecondaryOperatorName,
    int? Trailer1Id,
    string Trailer1EconomicNumber,
    int? Trailer2Id,
    string Trailer2EconomicNumber,
    int? DollyId,
    string DollyEconomicNumber,
    int? OperatingBaseId,
    string OperatingBaseName,
    int? ProjectId,
    string ProjectName,
    bool IsMultipleTripsAllowed,
    bool IsSpecializedHazmat,
    bool IsRefrigeratedCertified,
    string Status,
    string Comments,
    DateTime CreatedAtUtc
);

public record CreateOrUpdateFleetTeamCrewRequest(
    int? Id,
    string TeamCode,
    string Name,
    int TractorUnitId,
    string TractorUnitEconomicNumber,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int? SecondaryOperatorId,
    string? SecondaryOperatorName,
    int? Trailer1Id,
    string? Trailer1EconomicNumber,
    int? Trailer2Id,
    string? Trailer2EconomicNumber,
    int? DollyId,
    string? DollyEconomicNumber,
    int? OperatingBaseId,
    string? OperatingBaseName,
    int? ProjectId,
    string? ProjectName,
    bool IsMultipleTripsAllowed,
    bool IsSpecializedHazmat,
    bool IsRefrigeratedCertified,
    string Status,
    string? Comments
);

public record FleetUnitOperationalStatusDto(
    int Id,
    int CompanyId,
    string StatusCode,
    string Name,
    string Description,
    string ColorHex,
    bool RequiresReason,
    bool AllowsDispatch,
    bool IsActive
);

public record CreateOrUpdateUnitStatusRequest(
    int? Id,
    string StatusCode,
    string Name,
    string Description,
    string ColorHex,
    bool RequiresReason,
    bool AllowsDispatch,
    bool IsActive
);

public record FleetUnitStatusTransitionDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    string PreviousStatus,
    string NewStatus,
    string Reason,
    string Location,
    string Notes,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record RecordUnitStatusTransitionRequest(
    int UnitId,
    string UnitEconomicNumber,
    string NewStatus,
    string Reason,
    string? Location,
    string? Notes
);

public record FleetUnitGroupDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string Name,
    string Description,
    string OperatingBase,
    string DedicatedClient,
    int TotalUnits,
    bool IsActive
);

public record CreateOrUpdateUnitGroupRequest(
    int? Id,
    string GroupCode,
    string Name,
    string Description,
    string OperatingBase,
    string DedicatedClient,
    int TotalUnits,
    bool IsActive
);

public record FleetUnitCategoryDto(
    int Id,
    int CompanyId,
    string CategoryCode,
    string Name,
    string Description,
    string AxleConfiguration,
    decimal MaxGrossWeightTon,
    bool AppliesToFleet,
    bool IsActive
);

public record CreateOrUpdateUnitCategoryRequest(
    int? Id,
    string CategoryCode,
    string Name,
    string Description,
    string AxleConfiguration,
    decimal MaxGrossWeightTon,
    bool AppliesToFleet,
    bool IsActive
);

public record FleetForeignUnitTransferDto(
    int Id,
    int CompanyId,
    string UnitEconomicNumber,
    string Vin,
    string UsDotNumber,
    string McNumber,
    string ForeignPlateState,
    string ForeignPlateNumber,
    string SctCrossBorderPermit,
    string CarrierOwner,
    string CrossBorderStatus,
    DateTime? PermitExpirationDateUtc,
    string Notes
);

public record CreateOrUpdateForeignUnitRequest(
    int? Id,
    string UnitEconomicNumber,
    string Vin,
    string UsDotNumber,
    string McNumber,
    string ForeignPlateState,
    string ForeignPlateNumber,
    string SctCrossBorderPermit,
    string CarrierOwner,
    string CrossBorderStatus,
    DateTime? PermitExpirationDateUtc,
    string? Notes
);

public record FleetTeamShiftLogDto(
    int Id,
    int CompanyId,
    int TeamId,
    int? TripId,
    int ActiveOperatorId,
    string ActiveOperatorName,
    DateTime ShiftStartUtc,
    DateTime? ShiftEndUtc,
    decimal DrivingHours,
    decimal OdometerStart,
    decimal OdometerEnd,
    string StartLocation,
    string EndLocation,
    string Notes
);

public record RegisterShiftLogRequest(
    int TeamId,
    int? TripId,
    int ActiveOperatorId,
    string ActiveOperatorName,
    DateTime ShiftStartUtc,
    DateTime? ShiftEndUtc,
    decimal DrivingHours,
    decimal OdometerStart,
    decimal OdometerEnd,
    string? StartLocation,
    string? EndLocation,
    string? Notes
);

public record ModifyAssignedUnitOrOperatorRequest(
    int? TripId,
    int? OrderId,
    int? TeamId,
    int? NewUnitId,
    string? NewUnitEconomicNumber,
    int? NewPrimaryOperatorId,
    string? NewPrimaryOperatorName,
    int? NewSecondaryOperatorId,
    string? NewSecondaryOperatorName,
    int? NewTrailer1Id,
    string? NewTrailer1EconomicNumber,
    int? NewTrailer2Id,
    string? NewTrailer2EconomicNumber,
    string Reason,
    string? Notes
);

public record FleetTeamSummaryDto(
    int TotalTeams,
    int ActiveTeams,
    int InRouteTeams,
    int TotalForeignUnits,
    int ActiveOperationalStatuses,
    int RegisteredUnitGroups,
    int RegisteredCategories
);
