namespace Vortex.Application.Features.CustomerPortalTracking.Dtos;

public record CustomerPortalAccountDto(
    int Id,
    int CompanyId,
    string Username,
    string Email,
    int CustomerId,
    string CustomerName,
    string ContactName,
    string PhoneNumber,
    bool IsActive,
    DateTime? LastLoginUtc,
    string AllowedModules,
    bool RestrictToOwnBranches,
    string AllowedBranchCodes
);

public record CreateCustomerPortalAccountRequest(
    string Username,
    string Email,
    string Password,
    int CustomerId,
    string CustomerName,
    string ContactName,
    string PhoneNumber,
    string AllowedModules,
    bool RestrictToOwnBranches,
    string AllowedBranchCodes
);

public record FreightShipmentTrackingDto(
    int Id,
    int CompanyId,
    string ShipmentFolio,
    int OrderId,
    int CustomerId,
    string CustomerName,
    string OriginCity,
    string DestinationCity,
    string CurrentStatus,
    string VehicleUnitEconomic,
    string TrailerEconomic,
    string OperatorName,
    DateTime ScheduledPickupUtc,
    DateTime? ActualPickupUtc,
    DateTime EstimatedDeliveryUtc,
    DateTime? ActualDeliveryUtc,
    decimal TotalDistanceKm,
    decimal ProgressPercent,
    decimal? LastKnownLatitude,
    decimal? LastKnownLongitude,
    decimal? CurrentTemperatureCelsius,
    bool IsHazmat,
    bool IsTemperatureControlled,
    string DestinationAddress
);

public record CreateFreightShipmentRequest(
    string ShipmentFolio,
    int OrderId,
    int CustomerId,
    string CustomerName,
    string OriginCity,
    string DestinationCity,
    string VehicleUnitEconomic,
    string TrailerEconomic,
    string OperatorName,
    DateTime ScheduledPickupUtc,
    DateTime EstimatedDeliveryUtc,
    decimal TotalDistanceKm,
    bool IsHazmat,
    bool IsTemperatureControlled,
    string DestinationAddress
);

public record GpsAssetPositionDto(
    int Id,
    int CompanyId,
    string VehicleUnitEconomic,
    string TrailerEconomic,
    int? ShipmentId,
    decimal Latitude,
    decimal Longitude,
    decimal SpeedKmh,
    decimal HeadingDegrees,
    DateTime TimestampUtc,
    int BatteryPercent,
    bool IgnitionOn,
    string NearestLocationName,
    string GeocodedAddress,
    string TelematicsProvider,
    decimal? TemperatureSensorsAvg
);

public record RecordGpsPositionRequest(
    string VehicleUnitEconomic,
    string TrailerEconomic,
    int? ShipmentId,
    decimal Latitude,
    decimal Longitude,
    decimal SpeedKmh,
    decimal HeadingDegrees,
    int BatteryPercent,
    bool IgnitionOn,
    string NearestLocationName,
    string GeocodedAddress,
    string TelematicsProvider,
    decimal? TemperatureSensorsAvg
);

public record FreightCheckpointEventDto(
    int Id,
    int CompanyId,
    int ShipmentId,
    string ShipmentFolio,
    string EventCode,
    string EventDescription,
    DateTime EventTimeUtc,
    string LocationName,
    decimal? Latitude,
    decimal? Longitude,
    string RecordedBy,
    bool IsDeviation,
    string Comments
);

public record RecordCheckpointEventRequest(
    int ShipmentId,
    string EventCode,
    string EventDescription,
    string LocationName,
    decimal? Latitude,
    decimal? Longitude,
    string RecordedBy,
    bool IsDeviation,
    string Comments
);

public record DeliveryProofEvidenceDto(
    int Id,
    int CompanyId,
    int ShipmentId,
    string ShipmentFolio,
    int CustomerId,
    string DocumentType,
    string OriginalFileName,
    string StorageRelativePath,
    long FileSizeBytes,
    string FileSha256Hash,
    string ReceivedByPersonName,
    string ReceiverComments,
    DateTime EvidenceCapturedUtc,
    bool IsValidatedByAudit
);

public record RegisterDeliveryProofRequest(
    int ShipmentId,
    int CustomerId,
    string DocumentType,
    string OriginalFileName,
    string StorageRelativePath,
    long FileSizeBytes,
    string FileSha256Hash,
    string ReceivedByPersonName,
    string ReceiverComments
);

public record SuatSecurityAlertDto(
    int Id,
    int CompanyId,
    int ShipmentId,
    string ShipmentFolio,
    string VehicleUnitEconomic,
    string AlertType,
    string Severity,
    DateTime TriggeredAtUtc,
    decimal Latitude,
    decimal Longitude,
    string LocationDescription,
    bool IsResolved,
    DateTime? ResolvedAtUtc,
    string ResolutionNotes,
    string ResolvedBy
);

public record ResolveSuatAlertRequest(
    int AlertId,
    string ResolutionNotes,
    string ResolvedBy
);

public record CustomerAccountStatementItemDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime IssueDate,
    DateTime DueDate,
    decimal TotalAmount,
    decimal BalancePending,
    string Currency,
    string Status,
    int OverdueDays
);

public record CustomerPaymentReceiptDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string PaymentFolio,
    DateTime PaymentDate,
    decimal TotalPaidAmount,
    string Currency,
    string PaymentMethodSat,
    string BankName,
    string TransactionReference,
    string AssociatedInvoices
);

public record CustomerGeofenceLocationDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string LocationName,
    string LocationType,
    decimal Latitude,
    decimal Longitude,
    decimal RadiusMeters,
    string FullAddress,
    bool NotifyOnEntry,
    bool NotifyOnExit,
    bool IsActive
);

public record CreateCustomerGeofenceRequest(
    int CustomerId,
    string LocationName,
    string LocationType,
    decimal Latitude,
    decimal Longitude,
    decimal RadiusMeters,
    string FullAddress,
    bool NotifyOnEntry,
    bool NotifyOnExit
);

public record CustomerPortalAuditSessionDto(
    int Id,
    int CompanyId,
    int PortalAccountId,
    int CustomerId,
    string Username,
    string ActionType,
    string ResourceAccessed,
    string ClientIpAddress,
    string UserAgent,
    DateTime SessionTimestampUtc
);

public record CustomerPortalKpisDto(
    int TotalActivePortalUsers,
    int ActiveShipmentsInTransit,
    int DeliveredOnTimeCount,
    int VerifiedPodEvidencesCount,
    int ActiveSuatSecurityAlerts,
    decimal OnTimeDeliveryPercentage
);
