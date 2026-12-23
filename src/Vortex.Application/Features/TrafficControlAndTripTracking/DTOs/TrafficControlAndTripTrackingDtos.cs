namespace Vortex.Application.Features.TrafficControlAndTripTracking.DTOs;

public record TrafficControlKpiDto(
    int ActiveTripsInTransit,
    int DelayedTripsCount,
    int ActiveCriticalAlerts,
    int ScheduledReShipments,
    int PendingPodAudits,
    decimal OnTimeArrivalRatePercent,
    int FleetEquipmentPlacementsActive,
    int TotalMonitoredUnits
);

public record TripTrackingLogEntryDto(
    int Id,
    int CompanyId,
    string TripFolio,
    int AssignmentOrderId,
    string UnitCode,
    string OperatorName,
    string CheckpointName,
    string EventType,
    DateTime EventTimestampUtc,
    decimal? Latitude,
    decimal? Longitude,
    decimal OdometerKm,
    decimal SpeedKmh,
    decimal FuelLevelPercent,
    string Comments,
    string SeverityLevel,
    string ReportedBySource,
    DateTime CreatedAtUtc
);

public record RecordTripTrackingLogRequest(
    int CompanyId,
    string TripFolio,
    int AssignmentOrderId,
    string UnitCode,
    string OperatorName,
    string CheckpointName,
    string EventType,
    decimal? Latitude,
    decimal? Longitude,
    decimal OdometerKm,
    decimal SpeedKmh,
    decimal FuelLevelPercent,
    string Comments,
    string SeverityLevel,
    string ReportedBySource
);

public record MasterTrafficMonitoringItemDto(
    int Id,
    int CompanyId,
    string TripFolio,
    int AssignmentOrderId,
    string CustomerName,
    string OriginCity,
    string DestinationCity,
    string UnitCode,
    string TrailerCode,
    string OperatorName,
    string OperatorPhone,
    string CurrentStatus,
    DateTime DepartureTimeUtc,
    DateTime EtaUtc,
    DateTime? ActualArrivalTimeUtc,
    int DelayMinutes,
    DateTime LastReportUtc,
    string LastReportLocation,
    decimal ProgressPercent,
    bool IsLoaded,
    bool IsLate,
    bool IsPanicTriggered
);

public record UpdateTrafficMonitoringStatusRequest(
    int Id,
    int CompanyId,
    string CurrentStatus,
    int DelayMinutes,
    string LastReportLocation,
    decimal ProgressPercent,
    bool IsPanicTriggered
);

public record TripReShipmentConfigurationDto(
    int Id,
    int CompanyId,
    string Folio,
    int OriginalAssignmentOrderId,
    string OriginalTripFolio,
    int? NewAssignmentOrderId,
    string? NewTripFolio,
    string OriginUnitCode,
    string TargetUnitCode,
    string TransferTerminal,
    string TransferReason,
    string AuthorizedBy,
    DateTime ScheduledTransferUtc,
    DateTime? CompletedTransferUtc,
    int TransferredPalletsCount,
    decimal TransferredWeightTons,
    string Status,
    bool IsActive
);

public record CreateTripReShipmentRequest(
    int CompanyId,
    string Folio,
    int OriginalAssignmentOrderId,
    string OriginalTripFolio,
    int? NewAssignmentOrderId,
    string? NewTripFolio,
    string OriginUnitCode,
    string TargetUnitCode,
    string TransferTerminal,
    string TransferReason,
    string AuthorizedBy,
    DateTime ScheduledTransferUtc,
    int TransferredPalletsCount,
    decimal TransferredWeightTons
);

public record CompleteTripReShipmentRequest(
    int Id,
    int CompanyId,
    int? NewAssignmentOrderId,
    string? NewTripFolio,
    string CompletedByNotes
);

public record TripOperationalAlertDto(
    int Id,
    int CompanyId,
    string AlertCode,
    string TripFolio,
    string UnitCode,
    string AlertCategory,
    string AlertSeverity,
    string Description,
    string Location,
    DateTime TriggeredAtUtc,
    DateTime? AcknowledgedAtUtc,
    string? AcknowledgedBy,
    DateTime? ResolvedAtUtc,
    string? ResolvedBy,
    string? ResolutionNotes,
    bool IsResolved
);

public record TriggerTripAlertRequest(
    int CompanyId,
    string AlertCode,
    string TripFolio,
    string UnitCode,
    string AlertCategory,
    string AlertSeverity,
    string Description,
    string Location
);

public record AcknowledgeTrafficAlertRequest(
    int Id,
    int CompanyId,
    string AcknowledgedBy
);

public record ResolveTrafficAlertRequest(
    int Id,
    int CompanyId,
    string ResolvedBy,
    string ResolutionNotes
);

public record FleetEquipmentPlacementDto(
    int Id,
    int CompanyId,
    string PlacementFolio,
    int CustomerId,
    string CustomerName,
    int? OriginLocationId,
    string OriginLocationName,
    string DestinationLocationName,
    string UnitCode,
    string TrailerCode,
    DateTime PlacementDateUtc,
    DateTime TargetLoadingDateUtc,
    string Status,
    decimal TariffAmount,
    string Currency,
    string Observations
);

public record CreateFleetEquipmentPlacementRequest(
    int CompanyId,
    string PlacementFolio,
    int CustomerId,
    string CustomerName,
    int? OriginLocationId,
    string OriginLocationName,
    string DestinationLocationName,
    string UnitCode,
    string TrailerCode,
    DateTime PlacementDateUtc,
    DateTime TargetLoadingDateUtc,
    decimal TariffAmount,
    string Currency,
    string Observations
);

public record UpdateEquipmentPlacementStatusRequest(
    int Id,
    int CompanyId,
    string Status,
    string? UnitCode,
    string? TrailerCode,
    string Observations
);

public record TripProofOfDeliveryDocumentDto(
    int Id,
    int CompanyId,
    string TripFolio,
    int AssignmentOrderId,
    string WaybillFolio,
    string DocumentType,
    string ReceivedByName,
    DateTime ReceivedDateUtc,
    string FileStorageUri,
    long FileSizeBytes,
    bool IsSignedPod,
    bool HasStamp,
    string ValidationStatus,
    string? AuditedBy,
    DateTime? AuditedAtUtc,
    string? AuditNotes
);

public record SubmitTripProofOfDeliveryRequest(
    int CompanyId,
    string TripFolio,
    int AssignmentOrderId,
    string WaybillFolio,
    string DocumentType,
    string ReceivedByName,
    DateTime ReceivedDateUtc,
    string FileStorageUri,
    long FileSizeBytes,
    bool IsSignedPod,
    bool HasStamp
);

public record AuditProofOfDeliveryRequest(
    int Id,
    int CompanyId,
    string ValidationStatus, 
    string AuditedBy,
    string AuditNotes
);

public record TripTrackingFilterDto(
    int CompanyId,
    string? TripFolio,
    string? UnitCode,
    string? EventType,
    DateTime? FromDate,
    DateTime? ToDate
);

public record TrafficControlTowerFilterDto(
    int CompanyId,
    string? Status,
    string? CustomerName,
    bool? OnlyLate,
    bool? OnlyAlerts
);

public record OperationalAlertFilterDto(
    int CompanyId,
    string? AlertCategory,
    string? AlertSeverity,
    bool? OnlyUnresolved
);
