namespace Vortex.Application.Dtos;

public record YardLocationDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Address,
    string City,
    string State,
    string YardType,
    int TotalCapacitySlots,
    int OccupiedSlots,
    int AvailableSlots,
    string ContactName,
    string Phone,
    bool IsActive
);

public record CreateYardLocationRequest(
    int CompanyId,
    string Code,
    string Name,
    string Address,
    string City,
    string State,
    string YardType,
    int TotalCapacitySlots,
    string ContactName,
    string Phone
);

public record YardSpotDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string SpotCode,
    string Zone,
    string SpotType,
    string Status,
    string? OccupyingUnitCode,
    DateTime? OccupiedAtUtc
);

public record YardGateEventDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string YardName,
    string EventType,
    string Folio,
    DateTime EventDateUtc,
    string TractorCode,
    string TractorPlate,
    string? Trailer1Code,
    string? Trailer2Code,
    string? DollyCode,
    string DriverName,
    string DriverLicense,
    string CarrierCompany,
    decimal Odometer,
    string FuelLevel,
    string CargoStatus,
    string? SealNumber1,
    string? SealNumber2,
    string Purpose,
    string InspectionStatus,
    int? PhysicalInspectionId,
    int? CtpatInspectionId,
    string? Remarks,
    string GuardUserName
);

public record RegisterGateEventRequest(
    int CompanyId,
    int YardLocationId,
    string EventType,
    string TractorCode,
    string TractorPlate,
    string? Trailer1Code,
    string? Trailer2Code,
    string? DollyCode,
    string DriverName,
    string DriverLicense,
    string CarrierCompany,
    decimal Odometer,
    string FuelLevel,
    string CargoStatus,
    string? SealNumber1,
    string? SealNumber2,
    string Purpose,
    string? Remarks,
    string GuardUserName
);

public record PhysicalInspectionItemDto(
    int Id,
    string Category,
    string PointDescription,
    bool IsCritical,
    bool Passed,
    string? ObservedValue,
    string DefectSeverity,
    string? CorrectiveAction
);

public record PhysicalInspectionRecordDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string Folio,
    DateTime InspectionDateUtc,
    string TractorCode,
    string? TrailerCode,
    string DriverName,
    string InspectorName,
    decimal Odometer,
    int TotalPointsInspected,
    int PassedPoints,
    int FailedPoints,
    bool HasCriticalFailures,
    string ResultStatus,
    bool PassedNom068,
    string? Remarks,
    string? AuthorizedBy,
    IReadOnlyList<PhysicalInspectionItemDto> Items
);

public record PhysicalInspectionItemInput(
    string Category,
    string PointDescription,
    bool IsCritical,
    bool Passed,
    string? ObservedValue,
    string DefectSeverity,
    string? CorrectiveAction
);

public record CreatePhysicalInspectionRequest(
    int CompanyId,
    int YardLocationId,
    string TractorCode,
    string? TrailerCode,
    string DriverName,
    string InspectorName,
    decimal Odometer,
    string? Remarks,
    List<PhysicalInspectionItemInput> Items
);

public record CtpatInspectionPointDto(
    int Id,
    int PointNumber,
    string SectionName,
    string InspectionCriteria,
    bool IsCompliant,
    string? AnomalyDescription,
    string? PhotoEvidenceUrl
);

public record CtpatInspectionRecordDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string Folio,
    DateTime InspectionDateUtc,
    string TractorCode,
    string TrailerOrContainerCode,
    string ContainerType,
    string SealNumberIso17712,
    bool VvttMethodVerified,
    string DriverName,
    string? DriverB1FastCard,
    string InspectorName,
    string DestinationCity,
    int TotalPointsEvaluated,
    int PointsCompliant,
    bool HasAnomaliesOrTampering,
    string Status,
    bool SecurityAlertDispatched,
    string? DigitalSignatureToken,
    IReadOnlyList<CtpatInspectionPointDto> Points
);

public record CtpatInspectionPointInput(
    int PointNumber,
    string SectionName,
    string InspectionCriteria,
    bool IsCompliant,
    string? AnomalyDescription,
    string? PhotoEvidenceUrl
);

public record CreateCtpatInspectionRequest(
    int CompanyId,
    int YardLocationId,
    string TractorCode,
    string TrailerOrContainerCode,
    string ContainerType,
    string SealNumberIso17712,
    bool VvttMethodVerified,
    string DriverName,
    string? DriverB1FastCard,
    string InspectorName,
    string DestinationCity,
    List<CtpatInspectionPointInput> Points
);

public record YardMovementDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string YardName,
    string Folio,
    string TrailerOrContainerCode,
    string OriginSpot,
    string DestinationSpot,
    string HostlerUnitCode,
    string HostlerDriverName,
    string MovementType,
    DateTime RequestedAtUtc,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    string Status,
    string Priority,
    string? Notes
);

public record CreateYardMovementRequest(
    int CompanyId,
    int YardLocationId,
    string TrailerOrContainerCode,
    string OriginSpot,
    string DestinationSpot,
    string HostlerUnitCode,
    string HostlerDriverName,
    string MovementType,
    string Priority,
    string? Notes
);

public record YardDashboardSummaryDto(
    int TotalYards,
    int TotalCapacitySlots,
    int TotalOccupiedSlots,
    int AvailableSlots,
    int TodayGateIns,
    int TodayGateOuts,
    int Nom068InspectionsPassed,
    int Nom068InspectionsRejected,
    int CtpatInspectionsApproved,
    int CtpatSecurityAlerts,
    int PendingYardMovements
);
