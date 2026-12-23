using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record EcmDownloadAuditRecordDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    int DriverId,
    string DriverFullName,
    string DownloadFolio,
    DateTime DownloadDateUtc,
    string EngineBrand,
    decimal EcmOdometrosKm,
    decimal GpsOdometrosKm,
    decimal EngineTotalHours,
    decimal IdleHours,
    decimal TotalFuelConsumedLiters,
    decimal IdleFuelConsumedLiters,
    decimal FuelPumpDispensedLiters,
    decimal OdometerDeviationPercentage,
    decimal FuelEfficiencyKmPerLiter,
    decimal AllowedTolerancePercentage,
    decimal ExcessFuelConsumedLiters,
    decimal UnitCostPerLiter,
    decimal DeductionAmountToDriver,
    string AuditStatus,
    string? ReviewedBy,
    DateTime? ReviewedAtUtc,
    decimal ExtractionCost,
    string ExtractionCostStatus,
    string? Notes,
    int EventsCount,
    int AttachmentsCount,
    DateTime CreatedAtUtc
);

public record RegisterEcmDownloadRequest(
    int UnitId,
    int DriverId,
    string EngineBrand,
    decimal EcmOdometrosKm,
    decimal GpsOdometrosKm,
    decimal EngineTotalHours,
    decimal IdleHours,
    decimal TotalFuelConsumedLiters,
    decimal IdleFuelConsumedLiters,
    decimal FuelPumpDispensedLiters,
    decimal UnitCostPerLiter,
    decimal ExtractionCost,
    bool DriverResponsible,
    string? Notes
);

public record ReviewEcmAuditRequest(
    int RecordId,
    string DecisionStatus, 
    decimal FinalDeductionAmount,
    string ReviewNotes
);

public record AuthorizeExtractionCostRequest(
    int RecordId,
    bool IsAuthorized,
    string AuthorizationNotes
);

public record EcmCriticalEngineEventDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    int DriverId,
    string DriverFullName,
    int? DownloadRecordId,
    DateTime EventTimestampUtc,
    string EventType,
    decimal MetricValue,
    string MetricUnit,
    decimal ThresholdLimit,
    int DurationSeconds,
    double Latitude,
    double Longitude,
    string GeographicReference,
    string Severity,
    bool IsResolved,
    string? ResolutionComments,
    DateTime CreatedAtUtc
);

public record LogCriticalEngineEventRequest(
    int UnitId,
    int DriverId,
    int? DownloadRecordId,
    string EventType,
    decimal MetricValue,
    string MetricUnit,
    decimal ThresholdLimit,
    int DurationSeconds,
    double Latitude,
    double Longitude,
    string GeographicReference,
    string? ResolutionComments
);

public record ResolveCriticalEventRequest(
    int EventId,
    string ResolutionComments
);

public record GpsExternalDeviceHardwareDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    string ProviderName,
    string DeviceType,
    string SerialNumber,
    string Imei,
    string SimCardIccid,
    string Carrier,
    string? PhoneNumber,
    DateTime InstallationDateUtc,
    decimal MonthlyServiceCost,
    string HardwareStatus,
    string? Notes,
    DateTime CreatedAtUtc
);

public record RegisterExternalGpsHardwareRequest(
    int UnitId,
    string ProviderName,
    string DeviceType,
    string SerialNumber,
    string Imei,
    string SimCardIccid,
    string Carrier,
    string? PhoneNumber,
    decimal MonthlyServiceCost,
    string? Notes
);

public record UpdateHardwareStatusRequest(
    int HardwareId,
    string NewStatus, 
    string? Notes
);

public record GpsDeviceReplacementRequestDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    int OriginalHardwareId,
    string ReplacementFolio,
    string FailureReason,
    DateTime IncidentDateUtc,
    decimal EstimatedReplacementCost,
    bool ChargeToDriver,
    int? ResponsibleDriverId,
    string? ResponsibleDriverFullName,
    string WorkshopDiagnosisNotes,
    string ApprovalStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? SecurityHmacToken,
    string? NewSerialNumber,
    string? NewImei,
    DateTime CreatedAtUtc
);

public record RequestHardwareReplacementRequest(
    int UnitId,
    int OriginalHardwareId,
    string FailureReason,
    decimal EstimatedReplacementCost,
    bool ChargeToDriver,
    int? ResponsibleDriverId,
    string WorkshopDiagnosisNotes
);

public record AuthorizeHardwareReplacementRequest(
    int RequestId,
    bool IsApproved,
    string RejectionOrApprovalNotes
);

public record ConfirmHardwareInstallationRequest(
    int RequestId,
    string NewSerialNumber,
    string NewImei,
    string InstallationNotes
);

public record EcmDownloadAttachmentDto(
    int Id,
    int CompanyId,
    int DownloadRecordId,
    string DocumentType,
    string FileName,
    string FileExtension,
    long SizeBytes,
    string StoragePath,
    string UploadedBy,
    DateTime UploadedAtUtc
);

public record UploadEcmAttachmentRequest(
    int DownloadRecordId,
    string DocumentType,
    string FileName,
    string FileExtension,
    long SizeBytes,
    string StoragePath
);

public record HistoricalPositionPointDto(
    DateTime TimestampUtc,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    double HeadingDegrees,
    bool IgnitionOn,
    string GeographicReference,
    bool InSecureGeofence
);

public record LatestAssetPositionDto(
    int UnitId,
    string UnitEconomicNumber,
    string AssetType, 
    string ProviderName,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    bool IgnitionOn,
    string LocationName,
    DateTime LastReportUtc,
    bool HasActivePanicAlert
);

public record EcmTelematicsDashboardDto(
    int TotalDownloadsThisMonth,
    int DisputedAuditsCount,
    decimal TotalDeductionsApplied,
    int HardBrakingEventsCount,
    int SpeedingAlertsCount,
    int PendingReplacementsCount,
    int ActiveGpsUnitsCount,
    List<LatestAssetPositionDto> LatestPositions
);
