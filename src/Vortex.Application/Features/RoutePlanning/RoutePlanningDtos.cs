using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.RoutePlanning;

public record MasterRouteDto(
    int Id,
    int CompanyId,
    string RouteCode,
    string RouteName,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal TotalDistanceKm,
    int EstimatedDurationMinutes,
    int TollBoothsCount,
    decimal EstimatedTollCostSingle,
    decimal EstimatedTollCostFull,
    RouteCategory RouteType,
    bool IsCriticalRoute,
    bool IsActive,
    string ApprovedByUser,
    DateTime? ApprovalDateUtc,
    string Comments,
    string AuditSignatureSha256
);

public record CreateMasterRouteCommand(
    string RouteCode,
    string RouteName,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal TotalDistanceKm,
    int EstimatedDurationMinutes,
    int TollBoothsCount,
    decimal EstimatedTollCostSingle,
    decimal EstimatedTollCostFull,
    RouteCategory RouteType,
    bool IsCriticalRoute,
    string Comments
);

public record UpdateMasterRouteCommand(
    int Id,
    string RouteName,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal TotalDistanceKm,
    int EstimatedDurationMinutes,
    int TollBoothsCount,
    decimal EstimatedTollCostSingle,
    decimal EstimatedTollCostFull,
    RouteCategory RouteType,
    bool IsCriticalRoute,
    bool IsActive,
    string Comments
);

public record ApproveRouteCommand(
    int RouteId,
    string ApprovedByUser,
    string Comments
);

public record RouteLegDto(
    int Id,
    int CompanyId,
    string LegCode,
    string LegName,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal DistanceKm,
    int StandardTimeMinutes,
    int FullTimeMinutes,
    decimal SingleFuelEfficiencyKmpl,
    decimal FullFuelEfficiencyKmpl,
    bool IsCriticalLeg,
    bool IsAuthorized,
    string RoadType,
    int MaxSpeedLimitKmH,
    string Comments
);

public record CreateRouteLegCommand(
    string LegCode,
    string LegName,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal DistanceKm,
    int StandardTimeMinutes,
    int FullTimeMinutes,
    decimal SingleFuelEfficiencyKmpl,
    decimal FullFuelEfficiencyKmpl,
    bool IsCriticalLeg,
    string RoadType,
    int MaxSpeedLimitKmH,
    string Comments
);

public record UpdateRouteLegCommand(
    int Id,
    string LegName,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal DistanceKm,
    int StandardTimeMinutes,
    int FullTimeMinutes,
    decimal SingleFuelEfficiencyKmpl,
    decimal FullFuelEfficiencyKmpl,
    bool IsCriticalLeg,
    bool IsAuthorized,
    string RoadType,
    int MaxSpeedLimitKmH,
    string Comments
);

public record RouteLegSequenceItem(
    int RouteLegId,
    int SequenceOrder,
    decimal CumulativeDistanceKm,
    int EstimatedLegDurationMinutes,
    bool IsMandatoryLeg
);

public record RouteLegSequenceDto(
    int Id,
    int CompanyId,
    int MasterRouteId,
    int RouteLegId,
    string LegCode,
    string LegName,
    int SequenceOrder,
    decimal CumulativeDistanceKm,
    int EstimatedLegDurationMinutes,
    bool IsMandatoryLeg
);

public record ConfigureRouteLegsSequenceCommand(
    int MasterRouteId,
    List<RouteLegSequenceItem> Legs
);

public record ClientCommercialRouteDto(
    int Id,
    int CompanyId,
    int MasterRouteId,
    string RouteCode,
    string RouteName,
    int CustomerId,
    string CustomerName,
    string AgreementFolio,
    RouteBillingType BillingType,
    decimal RatePerKm,
    decimal RatePerTrip,
    decimal RatePerPassenger,
    decimal AdditionalChargeAmount,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    bool IsActive,
    string Comments
);

public record CreateClientCommercialRouteCommand(
    int MasterRouteId,
    int CustomerId,
    string CustomerName,
    string AgreementFolio,
    RouteBillingType BillingType,
    decimal RatePerKm,
    decimal RatePerTrip,
    decimal RatePerPassenger,
    decimal AdditionalChargeAmount,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    string Comments
);

public record UpdateClientCommercialRouteCommand(
    int Id,
    RouteBillingType BillingType,
    decimal RatePerKm,
    decimal RatePerTrip,
    decimal RatePerPassenger,
    decimal AdditionalChargeAmount,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    bool IsActive,
    string Comments
);

public record RouteOperationalParameterDto(
    int Id,
    int CompanyId,
    int MasterRouteId,
    string ParameterType,
    string VehicleAssetType,
    bool IsHazardousMaterialAllowed,
    int MaxAllowedStops,
    int GpsGeofenceRadiusMeters,
    bool AllowNightDriving,
    int MandatoryCheckpointsCount
);

public record SaveRouteOperationalParametersCommand(
    int MasterRouteId,
    string ParameterType,
    string VehicleAssetType,
    bool IsHazardousMaterialAllowed,
    int MaxAllowedStops,
    int GpsGeofenceRadiusMeters,
    bool AllowNightDriving,
    int MandatoryCheckpointsCount
);

public record RouteLegExecutionLogDto(
    int Id,
    int CompanyId,
    int TripAssignmentId,
    string TripFolio,
    int RouteLegId,
    string LegName,
    DateTime ActualStartTimeUtc,
    DateTime? ActualEndTimeUtc,
    decimal RecordedDistanceKm,
    decimal FuelConsumedLiters,
    decimal CalculatedEfficiencyKmpl,
    int DriverId,
    string DriverName,
    string VehicleEconomicNumber,
    RouteExecutionStatus ExecutionStatus,
    string DeviationReason,
    string LogSignatureSha256
);

public record RecordRouteLegExecutionCommand(
    int TripAssignmentId,
    string TripFolio,
    int RouteLegId,
    DateTime ActualStartTimeUtc,
    DateTime? ActualEndTimeUtc,
    decimal RecordedDistanceKm,
    decimal FuelConsumedLiters,
    int DriverId,
    string DriverName,
    string VehicleEconomicNumber,
    RouteExecutionStatus ExecutionStatus,
    string DeviationReason
);

public record RoutePlanningKpisDto(
    int TotalRoutes,
    int TotalLegs,
    int ActiveClientAgreements,
    int CriticalRoutesCount,
    int ExecutedLegsMonth,
    decimal AverageEfficiencyKmpl
);
