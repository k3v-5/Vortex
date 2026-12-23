using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.OperationalTracking.Dtos;

public record TripLogDto(
    int Id,
    int CompanyId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int TractorUnitId,
    string TractorEconomicNumber,
    int? TrailerUnitId,
    string TrailerEconomicNumber,
    int DriverEmployeeId,
    string DriverFullName,
    string Origin,
    string Destination,
    string RouteName,
    decimal RouteDistanceKm,
    DateTime ScheduledDepartureUtc,
    DateTime? ActualDepartureUtc,
    DateTime ScheduledArrivalUtc,
    DateTime? ActualArrivalUtc,
    string CurrentStatus,
    string CurrentLocationName,
    decimal? LastLatitude,
    decimal? LastLongitude,
    int InitialOdometer,
    int CurrentOdometer,
    int? FinalOdometer,
    bool IsRefrigerated,
    decimal? TargetTemperatureCelsius,
    decimal? CurrentTemperatureCelsius,
    decimal? ThermoFuelLevelPercent,
    string ThermoStatusAlarmCode,
    bool IsLoadingCompleted,
    bool IsUnloadingCompleted,
    bool IsRouteFinished,
    DateTime? RouteFinishedAtUtc,
    string RouteFinishedBy,
    bool IsTruncated,
    string TruncatedReason,
    int CheckpointsCount,
    int ObservationsCount,
    int DeviationsCount,
    DateTime CreatedAtUtc
);

public record TripLogDetailDto(
    TripLogDto Header,
    List<TripLogCheckpointDto> Checkpoints,
    List<TripLogObservationDto> Observations,
    List<TripRouteDeviationDto> RouteDeviations,
    List<TripTemperatureReadingDto> TemperatureReadings
);

public record TripLogCheckpointDto(
    int Id,
    int TripLogId,
    string EventType,
    string EventDescription,
    string LocationName,
    decimal? Latitude,
    decimal? Longitude,
    int Odometer,
    DateTime EventTimestampUtc,
    decimal? TemperatureCelsius,
    decimal? ThermoFuelLevelPercent,
    string ThermoAlarmCode,
    string StatusIndicator,
    string Notes,
    string ReportedBy
);

public record TripLogObservationDto(
    int Id,
    int TripLogId,
    string Category,
    string Severity,
    string Title,
    string Comments,
    DateTime RecordedAtUtc,
    string RecordedBy,
    bool IsResolved,
    DateTime? ResolvedAtUtc,
    string ResolutionNotes
);

public record TripRouteDeviationDto(
    int Id,
    int TripLogId,
    string OriginalRouteName,
    string DeviatedRouteName,
    string Reason,
    decimal AdditionalDistanceKm,
    decimal AdditionalTollCost,
    string AuthorizedBy,
    DateTime DeviatedAtUtc
);

public record TripTemperatureReadingDto(
    int Id,
    int TripLogId,
    string SensorChannel,
    decimal TemperatureCelsius,
    decimal? HumidityPercent,
    decimal SetpointCelsius,
    bool IsWithinTolerance,
    DateTime RecordedAtUtc
);

public record CreateTripLogRequest(
    int CompanyId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int TractorUnitId,
    string TractorEconomicNumber,
    int? TrailerUnitId,
    string TrailerEconomicNumber,
    int DriverEmployeeId,
    string DriverFullName,
    string Origin,
    string Destination,
    string RouteName,
    decimal RouteDistanceKm,
    DateTime ScheduledDepartureUtc,
    DateTime ScheduledArrivalUtc,
    int InitialOdometer,
    bool IsRefrigerated,
    decimal? TargetTemperatureCelsius
);

public record AddTripCheckpointRequest(
    int TripLogId,
    string EventType,
    string LocationName,
    decimal? Latitude,
    decimal? Longitude,
    int Odometer,
    decimal? TemperatureCelsius,
    decimal? ThermoFuelLevelPercent,
    string ThermoAlarmCode,
    string Notes,
    string ReportedBy
);

public record AddTripObservationRequest(
    int TripLogId,
    string Category,
    string Severity,
    string Title,
    string Comments,
    string RecordedBy
);

public record RecordRouteDeviationRequest(
    int TripLogId,
    string OriginalRouteName,
    string DeviatedRouteName,
    string Reason,
    decimal AdditionalDistanceKm,
    decimal AdditionalTollCost,
    string AuthorizedBy
);

public record TruncateRouteRequest(
    int TripLogId,
    string ReasonCategory,
    string Description,
    string SalvageAction,
    string AuthorizedBy
);

public record FinishRouteRequest(
    int TripLogId,
    int FinalOdometer,
    string FinishedBy,
    string ClosureNotes
);

public record UpdateLoadingStatusRequest(
    int TripLogId,
    bool IsLoadingCompleted,
    string User
);

public record UpdateUnloadingStatusRequest(
    int TripLogId,
    bool IsUnloadingCompleted,
    string User
);

public record OperationalTrackingSummaryDto(
    int ActiveTrips,
    int RefrigeratedTripsInTransit,
    int UnresolvedIncidents,
    int RoutesCompletedToday,
    int TotalOdometerKmRecorded
);
