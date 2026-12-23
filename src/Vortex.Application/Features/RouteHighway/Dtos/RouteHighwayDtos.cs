using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.RouteHighway.Dtos;

public record HighwaySegmentDto(
    int Id,
    int CompanyId,
    string SegmentCode,
    string SegmentName,
    int OriginLocalityId,
    string OriginLocalityName,
    int DestinationLocalityId,
    string DestinationLocalityName,
    decimal DistanceKm,
    decimal DistanceMiles,
    decimal StandardTransitHours,
    decimal FullTransitHours,
    decimal FuelEfficiencySingle,
    decimal FuelEfficiencyFull,
    bool IsCriticalRoute,
    bool IsEmptyReturn,
    bool AvoidTollBooths,
    string SctHighwayConfiguration,
    bool IsHazmatCertified,
    string EncodedPolyline,
    string HighwayGroup,
    string TollBoothSummary,
    decimal EstimatedTollCostMxn,
    string Status,
    string Notes,
    DateTime CreatedAtUtc
);

public record GeographicLocalityDto(
    int Id,
    int CompanyId,
    string LocalityCode,
    string Name,
    string State,
    string Municipality,
    string PostalCode,
    double Latitude,
    double Longitude,
    string HubType,
    string ContactPhone,
    bool HasOperatingGeofence,
    int GeofenceRadiusMeters,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record SegmentMovementClassificationDto(
    int Id,
    int CompanyId,
    string ClassificationCode,
    string Description,
    string MovementType,
    decimal DriverPayRateMultiplier,
    decimal FuelAllowanceFactor,
    bool RequiresAuthorizedSecurityEscort,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record RouteTrajectoryGeometryDto(
    int Id,
    int CompanyId,
    int SegmentId,
    string TrajectoryName,
    string RouteType,
    double OriginLat,
    double OriginLon,
    string OriginName,
    double DestLat,
    double DestLon,
    string DestName,
    decimal DistanceKm,
    string DurationFormatted,
    string EncodedWaypointsJson,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record RouteMapCheckpointDto(
    int Id,
    int CompanyId,
    int SegmentId,
    string CheckpointName,
    double Latitude,
    double Longitude,
    int RadiusMeters,
    string GeofenceCategory,
    bool IsMandatoryReport,
    int MaxDwellTimeMinutes,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record RoutePlanningSummaryDto(
    int TotalHighwaySegments,
    int TotalGeographicLocalities,
    int CriticalRoutesCount,
    decimal AverageDistanceKm,
    int HazmatCertifiedSegmentsCount,
    int ActiveTrajectoryGeometriesCount,
    int ActiveCheckpointsCount,
    decimal EstimatedFleetDieselEfficiencyKmPerLiter
);

public record CreateOrUpdateHighwaySegmentPayload(
    string SegmentCode,
    string SegmentName,
    int OriginLocalityId,
    int DestinationLocalityId,
    decimal DistanceKm,
    decimal? DistanceMiles,
    decimal StandardTransitHours,
    decimal? FullTransitHours,
    decimal? FuelEfficiencySingle,
    decimal? FuelEfficiencyFull,
    bool IsCriticalRoute,
    bool IsEmptyReturn,
    bool AvoidTollBooths,
    string SctHighwayConfiguration,
    bool IsHazmatCertified,
    string? EncodedPolyline,
    string? HighwayGroup,
    string? TollBoothSummary,
    decimal? EstimatedTollCostMxn,
    string? Notes
);

public record CreateOrUpdateGeographicLocalityPayload(
    string LocalityCode,
    string Name,
    string State,
    string Municipality,
    string PostalCode,
    double Latitude,
    double Longitude,
    string HubType,
    string? ContactPhone,
    bool HasOperatingGeofence,
    int? GeofenceRadiusMeters
);

public record RegisterMovementClassificationPayload(
    string ClassificationCode,
    string Description,
    string MovementType,
    decimal DriverPayRateMultiplier,
    decimal FuelAllowanceFactor,
    bool RequiresAuthorizedSecurityEscort
);

public record RegisterTrajectoryGeometryPayload(
    int SegmentId,
    string TrajectoryName,
    string RouteType,
    double OriginLat,
    double OriginLon,
    string OriginName,
    double DestLat,
    double DestLon,
    string DestName,
    decimal DistanceKm,
    string? DurationFormatted,
    string? EncodedWaypointsJson
);

public record CreateRouteCheckpointPayload(
    int SegmentId,
    string CheckpointName,
    double Latitude,
    double Longitude,
    int RadiusMeters,
    string GeofenceCategory,
    bool IsMandatoryReport,
    int MaxDwellTimeMinutes
);

public record TransferWarehouseBodegaDto(
    int Id,
    int CompanyId,
    string Clave,
    string NombreBodega,
    int CountryId,
    string Observations,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record SaveTransferWarehouseBodegaRequest(
    int? Id,
    string Clave,
    string NombreBodega,
    int CountryId,
    string? Observations
);


public record SaveLegacySegmentMovementClassificationRequest(
    int Id,
    string Name,
    string? User
);

public record LegacySegmentMovementClassificationResultDto(
    int Id,
    int CompanyId,
    string Name,
    int StatusCode,
    string Message
);
