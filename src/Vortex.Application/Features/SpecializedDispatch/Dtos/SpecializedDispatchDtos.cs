namespace Vortex.Application.Features.SpecializedDispatch.Dtos;

public record SpecializedDispatchSummaryDto(
    int TotalActiveDispatches,
    int PendingReverseLogistics,
    int UnitsHeldAtClients,
    int MyScaniaSyncedUnits,
    int SpecialRoutesCount,
    decimal TotalDemurrageEstimated
);

public record SpecializedDispatchOrderDto(
    int Id,
    string Folio,
    int ServiceOrderId,
    string TripReference,
    int CustomerId,
    string CustomerName,
    string OriginLocation,
    string DestinationLocation,
    string DispatchType,
    string Status,
    int VehicleCount,
    int? CotizacionId,
    int? UnitId,
    string UnitEconomicNumber,
    int? OperatorId,
    string OperatorName,
    DateTime DepartureDateUtc,
    DateTime? ArrivalDateUtc,
    bool IsReverseLogistics,
    string AgreementCode,
    string Notes,
    int CompanyId,
    DateTime CreatedAtUtc
);

public record CreateSpecializedDispatchRequest(
    int ServiceOrderId,
    string TripReference,
    int CustomerId,
    string CustomerName,
    string OriginLocation,
    string DestinationLocation,
    string DispatchType,
    int VehicleCount,
    int? CotizacionId,
    int? UnitId,
    string UnitEconomicNumber,
    int? OperatorId,
    string OperatorName,
    DateTime DepartureDateUtc,
    string AgreementCode,
    string Notes
);

public record ReturnTripOrderDto(
    int Id,
    string Folio,
    int OriginalServiceOrderId,
    string OriginalTripReference,
    int CustomerId,
    string CustomerName,
    string ReturnType,
    string OriginLocation,
    string DestinationLocation,
    int InvertedSegmentsCount,
    decimal TotalDistanceKm,
    int? AgreementId,
    string AgreementNumber,
    string ReturnStatus,
    string AuthorizedBy,
    string AuthorizationCode,
    DateTime? AuthorizedAtUtc,
    string Notes,
    int CompanyId,
    DateTime CreatedAtUtc
);

public record CreateReturnTripRequest(
    int OriginalServiceOrderId,
    string OriginalTripReference,
    int CustomerId,
    string CustomerName,
    string ReturnType,
    string OriginLocation,
    string DestinationLocation,
    int InvertedSegmentsCount,
    decimal TotalDistanceKm,
    int? AgreementId,
    string AgreementNumber,
    string Notes
);

public record AuthorizeReturnTripRequest(
    string AuthorizationCode,
    string Notes
);

public record SpecialRouteDto(
    int Id,
    string RouteCode,
    string RouteName,
    int BaseOriginId,
    string BaseOriginName,
    string DestinationCity,
    decimal TotalKilometers,
    decimal EstimatedTollCost,
    decimal DefaultFuelEfficiencyBenchmark,
    decimal ExtraDieselApprovedLiters,
    bool IsActive,
    string Notes,
    int CompanyId,
    List<SpecialRouteSegmentDto> Segments,
    List<SpecialRouteFuelBenchmarkDto> FuelBenchmarks
);

public record SpecialRouteSegmentDto(
    int Id,
    int SpecialRouteId,
    int SegmentOrder,
    string OriginName,
    string DestinationName,
    decimal DistanceKm,
    int TollBoothCount,
    decimal TollCost,
    decimal EstimatedHours
);

public record SpecialRouteFuelBenchmarkDto(
    int Id,
    int SpecialRouteId,
    string VehicleFamily,
    decimal StandardKmPerLiter,
    decimal ExtraDieselApprovedLiters,
    string Notes
);

public record CreateSpecialRouteRequest(
    string RouteCode,
    string RouteName,
    int BaseOriginId,
    string BaseOriginName,
    string DestinationCity,
    decimal TotalKilometers,
    decimal EstimatedTollCost,
    decimal DefaultFuelEfficiencyBenchmark,
    decimal RoadDifficultyFactor,
    string Notes,
    List<CreateSpecialRouteSegmentItem> Segments,
    List<CreateSpecialRouteFuelBenchmarkItem> FuelBenchmarks
);

public record CreateSpecialRouteSegmentItem(
    int SegmentOrder,
    string OriginName,
    string DestinationName,
    decimal DistanceKm,
    int TollBoothCount,
    decimal TollCost,
    decimal EstimatedHours
);

public record CreateSpecialRouteFuelBenchmarkItem(
    string VehicleFamily,
    decimal StandardKmPerLiter,
    decimal ExtraDieselApprovedLiters,
    string Notes
);

public record MyScaniaTelemetrySnapshotDto(
    int Id,
    string UnitEconomicNumber,
    string Vin,
    decimal OdometerKm,
    decimal FuelLevelPercentage,
    decimal EngineHours,
    decimal TotalFuelConsumedLiters,
    int ActiveDtcFaultsCount,
    string LastKnownCoordinates,
    string SyncStatus,
    DateTime LastSignalUtc,
    int CompanyId
);

public record SyncMyScaniaTelemetryRequest(
    string UnitEconomicNumber,
    string Vin,
    decimal OdometerKm,
    decimal FuelLevelPercentage,
    decimal EngineHours,
    decimal TotalFuelConsumedLiters,
    int ActiveDtcFaultsCount,
    string LastKnownCoordinates
);

public record UnitBaseReallocationDto(
    int Id,
    int UnitId,
    string UnitEconomicNumber,
    int PreviousBaseId,
    string PreviousBaseName,
    int TargetBaseId,
    string TargetBaseName,
    DateTime ReallocationDateUtc,
    string Reason,
    string Status,
    string AuthorizedBy,
    int CompanyId
);

public record ReallocateUnitBaseRequest(
    int UnitId,
    string UnitEconomicNumber,
    int PreviousBaseId,
    string PreviousBaseName,
    int TargetBaseId,
    string TargetBaseName,
    string Reason
);

public record UnitClientRetentionHoldDto(
    int Id,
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
    string ReleaseStatus,
    bool SupervisorNotified,
    DateTime? ReleasedAtUtc,
    string ReleaseNotes,
    int CompanyId
);

public record RegisterUnitRetentionHoldRequest(
    int UnitId,
    string UnitEconomicNumber,
    int CustomerId,
    string CustomerName,
    string DestinationFacility,
    DateTime ArrivalAtFacilityUtc,
    decimal HoursOnSite
);

public record ReleaseUnitHoldRequest(
    string ReleaseNotes
);

public record UnitEquipmentRelationDto(
    int Id,
    int PrimaryUnitId,
    string PrimaryEconomicNumber,
    int SecondaryUnitId,
    string SecondaryEconomicNumber,
    string SecondaryType,
    string RelationshipType,
    bool IsActive,
    DateTime CoupledDateUtc,
    DateTime? DecoupledDateUtc,
    string DecoupledReason,
    int CompanyId
);

public record CoupleEquipmentRelationRequest(
    int PrimaryUnitId,
    string PrimaryEconomicNumber,
    int SecondaryUnitId,
    string SecondaryEconomicNumber,
    string SecondaryType,
    string RelationshipType
);

public record DecoupleEquipmentRelationRequest(
    string DecoupledReason
);

public record CarrierInstructionDto(
    int Id,
    int CarrierId,
    string CarrierName,
    string ContactName,
    string ContactPhone,
    string OperatingZones,
    string InsurancePolicyNumber,
    DateTime? InsuranceExpiryDate,
    bool HasGpsTrackingAgreement,
    string SpecialInstructions,
    bool IsActive,
    int CompanyId
);

public record UpdateCarrierInstructionRequest(
    int CarrierId,
    string CarrierName,
    string ContactName,
    string ContactPhone,
    string OperatingZones,
    string InsurancePolicyNumber,
    DateTime? InsuranceExpiryDate,
    bool HasGpsTrackingAgreement,
    string SpecialInstructions
);
