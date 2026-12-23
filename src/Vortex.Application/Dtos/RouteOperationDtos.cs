using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record OperationalRouteDto(
    int Id,
    string RouteCode,
    string Name,
    string Description,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal DistanceKm,
    decimal EstimatedTransitHours,
    decimal StandardTollCost,
    decimal FullTollCost,
    string RouteType,
    string SctAuthorizedRouteCode,
    bool IsSecurityCorridor,
    bool HasDangerousMaterialsRestriction,
    string Status,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    string? DigitalSealSha256,
    int CompanyId,
    DateTime CreatedAtUtc,
    int SubSegmentsCount,
    int CheckpointsCount,
    int GeofencesCount
);

public record CreateOperationalRouteRequest(
    string RouteCode,
    string Name,
    string Description,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal DistanceKm,
    decimal EstimatedTransitHours,
    decimal StandardTollCost,
    decimal FullTollCost,
    string RouteType,
    string SctAuthorizedRouteCode,
    bool IsSecurityCorridor,
    bool HasDangerousMaterialsRestriction
);

public record UpdateOperationalRouteRequest(
    string Name,
    string Description,
    decimal DistanceKm,
    decimal EstimatedTransitHours,
    decimal StandardTollCost,
    decimal FullTollCost,
    string RouteType,
    string SctAuthorizedRouteCode,
    bool IsSecurityCorridor,
    bool HasDangerousMaterialsRestriction,
    string Status
);

public record RouteSubSegmentDto(
    int Id,
    int RouteId,
    int SequenceOrder,
    string SegmentCode,
    string OriginPointName,
    string DestinationPointName,
    decimal DistanceKm,
    int EstimatedDurationMinutes,
    string RoadType,
    bool HasTollPlaza,
    decimal TollCost,
    string HighwayName,
    string ConcessionaireName,
    decimal MaxAllowedSpeedKmH
);

public record CreateRouteSubSegmentRequest(
    int RouteId,
    int SequenceOrder,
    string SegmentCode,
    string OriginPointName,
    string DestinationPointName,
    decimal DistanceKm,
    int EstimatedDurationMinutes,
    string RoadType,
    bool HasTollPlaza,
    decimal TollCost,
    string HighwayName,
    string ConcessionaireName,
    decimal MaxAllowedSpeedKmH
);

public record RouteCheckpointDto(
    int Id,
    int RouteId,
    string CheckpointCode,
    string Name,
    string CheckpointType,
    double Latitude,
    double Longitude,
    int SequenceOrder,
    bool IsMandatoryStop,
    int MaxAllowedStayMinutes,
    bool HasArmedSecurityGuard,
    bool HasCctvSurveillance,
    bool HasFuelStation,
    bool HasSafeParking,
    string TagIaveIdentifier
);

public record CreateRouteCheckpointRequest(
    int RouteId,
    string CheckpointCode,
    string Name,
    string CheckpointType,
    double Latitude,
    double Longitude,
    int SequenceOrder,
    bool IsMandatoryStop,
    int MaxAllowedStayMinutes,
    bool HasArmedSecurityGuard,
    bool HasCctvSurveillance,
    bool HasFuelStation,
    bool HasSafeParking,
    string TagIaveIdentifier
);

public record RouteGeofenceDto(
    int Id,
    int RouteId,
    string GeofenceCode,
    string Name,
    string GeofenceType,
    double CenterLatitude,
    double CenterLongitude,
    int RadiusMeters,
    string PolygonCoordinatesGeoJson,
    int MaxAllowedDeviationMeters,
    string ActionOnDeviation,
    bool IsActive
);

public record CreateRouteGeofenceRequest(
    int RouteId,
    string GeofenceCode,
    string Name,
    string GeofenceType,
    double CenterLatitude,
    double CenterLongitude,
    int RadiusMeters,
    string PolygonCoordinatesGeoJson,
    int MaxAllowedDeviationMeters,
    string ActionOnDeviation
);

public record RouteTransitTimeMatrixDto(
    int Id,
    int RouteId,
    string VehicleConfigurationType,
    string CargoType,
    decimal MinTransitHours,
    decimal MaxTransitHours,
    decimal MaxSpeedHighwayKmH,
    decimal MaxSpeedUrbanKmH,
    decimal MaxContinuousDrivingHours,
    int MandatoryRestMinutes,
    bool NightDrivingAllowed,
    string RestrictedHoursStart,
    string RestrictedHoursEnd,
    bool IsActive
);

public record CreateRouteTransitTimeMatrixRequest(
    int RouteId,
    string VehicleConfigurationType,
    string CargoType,
    decimal MinTransitHours,
    decimal MaxTransitHours,
    decimal MaxSpeedHighwayKmH,
    decimal MaxSpeedUrbanKmH,
    decimal MaxContinuousDrivingHours,
    int MandatoryRestMinutes,
    bool NightDrivingAllowed,
    string RestrictedHoursStart,
    string RestrictedHoursEnd
);

public record RouteSafetyRestrictionDto(
    int Id,
    int RouteId,
    string RestrictionCode,
    string RestrictionType,
    string SeverityLevel,
    string Description,
    bool RequiresSecurityEscort,
    bool RequiresArmedConvoy,
    DateTime? ValidFromUtc,
    DateTime? ValidToUtc,
    bool IsActive
);

public record CreateRouteSafetyRestrictionRequest(
    int RouteId,
    string RestrictionCode,
    string RestrictionType,
    string SeverityLevel,
    string Description,
    bool RequiresSecurityEscort,
    bool RequiresArmedConvoy,
    DateTime? ValidFromUtc,
    DateTime? ValidToUtc
);

public record VerifyRouteComplianceRequest(
    int RouteId,
    double CurrentLatitude,
    double CurrentLongitude,
    double DeviationMeters,
    decimal CurrentSpeedKmH,
    string VehicleConfigurationType,
    string CurrentTime,
    bool HasArmedEscort
);

public record RouteTelemetryComplianceResultDto(
    bool IsCompliant,
    double DeviationMeters,
    bool IsSpeedCompliant,
    bool IsScheduleCompliant,
    bool IsGeofenceCompliant,
    string ActionRequired,
    string Message,
    string SctComplianceStatus
);

public record RouteAuditSummaryDto(
    int TotalRoutes,
    int SecurityCorridorsCount,
    int ActiveGeofencesCount,
    int TotalCheckpointsCount,
    int CertifiedRestStopsCount
);
