using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record TripTrackingControlMasterDto(
    int Id,
    int CompanyId,
    string Folio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string VehiclePlate,
    string VehicleEconomicNumber,
    string TrailerPlate,
    string TrailerEconomicNumber,
    string OriginCity,
    string DestinationCity,
    decimal TotalDistanceKm,
    decimal CoveredDistanceKm,
    decimal RemainingDistanceKm,
    DateTime PlannedDepartureUtc,
    DateTime? ActualDepartureUtc,
    DateTime PlannedEtaUtc,
    DateTime? ActualArrivalUtc,
    int DelayMinutes,
    TripTrackingStatus Status,
    decimal LastLatitude,
    decimal LastLongitude,
    decimal LastSpeedKph,
    decimal LastFuelLevelPercentage,
    string LastLocationDescription,
    DateTime? LastPingUtc,
    string CurrentCheckpointName,
    int SecurityRiskLevel,
    bool PanicAlertActive,
    bool RouteDeviationDetected,
    string FirstControllerName,
    string SecondSupervisorName,
    string DigitalSealSha256,
    string Observations,
    DateTime CreatedAtUtc,
    List<TripTrackingRouteCheckpointDto> Checkpoints,
    List<TripTrackingIncidentLogDto> Incidents,
    List<TripTrackingGpsPositionDto> RecentPings
);

public record TripTrackingRouteCheckpointDto(
    int Id,
    int CompanyId,
    int TripTrackingControlMasterId,
    int SequenceOrder,
    string Name,
    string City,
    string State,
    decimal DistanceKmFromOrigin,
    decimal Latitude,
    decimal Longitude,
    DateTime PlannedArrivalUtc,
    DateTime? ActualArrivalUtc,
    DateTime PlannedDepartureUtc,
    DateTime? ActualDepartureUtc,
    int DwellTimeMinutes,
    CheckpointStatus Status,
    string Notes
);

public record TripTrackingIncidentLogDto(
    int Id,
    int CompanyId,
    int TripTrackingControlMasterId,
    TrackingIncidentType IncidentType,
    TrackingIncidentSeverity Severity,
    string Description,
    string ReportedByUsername,
    DateTime ReportedAtUtc,
    decimal Latitude,
    decimal Longitude,
    string LocationName,
    bool IsResolved,
    string ResolutionNotes,
    DateTime? ResolvedAtUtc,
    string ResolvedByUsername
);

public record TripTrackingGpsPositionDto(
    int Id,
    int CompanyId,
    int TripTrackingControlMasterId,
    decimal Latitude,
    decimal Longitude,
    decimal SpeedKph,
    decimal HeadingDegrees,
    decimal OdometerKm,
    decimal FuelLevelPercentage,
    decimal BatteryVoltage,
    bool InGeofence,
    string GeofenceName,
    bool PanicButtonPressed,
    bool DoorSensorOpen,
    bool JammerSignalDetected,
    string AddressReverseGeocoded,
    DateTime RecordedAtUtc
);

public record CreateTripTrackingCheckpointItem(
    int SequenceOrder,
    string Name,
    string City,
    string State,
    decimal DistanceKmFromOrigin,
    decimal Latitude,
    decimal Longitude,
    DateTime PlannedArrivalUtc,
    DateTime PlannedDepartureUtc
);

public record CreateTripTrackingMasterRequest(
    int CompanyId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string VehiclePlate,
    string VehicleEconomicNumber,
    string TrailerPlate,
    string TrailerEconomicNumber,
    string OriginCity,
    string DestinationCity,
    decimal TotalDistanceKm,
    DateTime PlannedDepartureUtc,
    DateTime PlannedEtaUtc,
    string FirstControllerName,
    string Observations,
    List<CreateTripTrackingCheckpointItem>? Checkpoints
);

public record RecordCheckpointArrivalRequest(
    int CheckpointId,
    DateTime ActualArrivalUtc,
    DateTime? ActualDepartureUtc,
    string Notes
);

public record ReportTrackingIncidentRequest(
    int MasterTrackingId,
    TrackingIncidentType IncidentType,
    TrackingIncidentSeverity Severity,
    string Description,
    string ReportedByUsername,
    decimal Latitude,
    decimal Longitude,
    string LocationName
);

public record ResolveTrackingIncidentRequest(
    int IncidentId,
    string ResolutionNotes,
    string ResolvedByUsername
);

public record IngestGpsPingRequest(
    int MasterTrackingId,
    decimal Latitude,
    decimal Longitude,
    decimal SpeedKph,
    decimal HeadingDegrees,
    decimal OdometerKm,
    decimal FuelLevelPercentage,
    decimal BatteryVoltage,
    bool InGeofence,
    string GeofenceName,
    bool PanicButtonPressed,
    bool DoorSensorOpen,
    bool JammerSignalDetected,
    string AddressReverseGeocoded,
    DateTime? RecordedAtUtc
);

public record CloseTripTrackingRequest(
    int MasterTrackingId,
    DateTime ActualArrivalUtc,
    string FirstControllerSignature,
    string? SecondSupervisorSignature,
    string ClosureNotes
);

public record TripTrackingDashboardSummaryDto(
    int TotalActiveTrips,
    int InTransitTrips,
    int DelayedTrips,
    int HighRiskOrPanicTrips,
    int RouteDeviationTrips,
    int CompletedTodayTrips,
    decimal AverageFleetSpeedKph,
    decimal OnTimeDeliveryPercentage
);

public record TripTrackingQueryFilter(
    string? Search = null,
    string? AssignmentOrderFolio = null,
    string? UnitEconomicNumber = null,
    string? DriverName = null,
    string? OriginCity = null,
    string? DestinationCity = null,
    DateTime? DateFromUtc = null,
    DateTime? DateToUtc = null,
    bool HasPanicOrCritical = false,
    bool RouteDeviationOnly = false,
    TripTrackingStatus? Status = null
);

public record UpdateCheckpointOperationStateRequest(
    int CheckpointId,
    string OperationState,
    string? Notes = null
);
