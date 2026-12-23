using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record TripDispatchAuthorizationDto(
    int Id,
    int CompanyId,
    int FreightOrderId,
    string FreightOrderFolio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string DispatchFolio,
    int DriverEmployeeId,
    string DriverFullName,
    string TractorUnitCode,
    string Trailer1Code,
    string? Trailer2Code,
    string RouteOrigin,
    string RouteDestination,
    DateTime ScheduledDepartureTimeUtc,
    DateTime? ActualDepartureTimeUtc,
    TripDispatchStatus Status,
    bool CartaPorteInvoiced,
    string? CartaPorteFiscalUuid,
    string? SecuritySealNumber1,
    string? SecuritySealNumber2,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? Notes,
    string? DigitalSignatureSha256,
    List<TripRouteStretchLogDto>? Stretches,
    List<TripDispatchExceptionDto>? Exceptions,
    DateTime CreatedAtUtc
);

public record CreateTripDispatchAuthorizationDto(
    int CompanyId,
    int FreightOrderId,
    string FreightOrderFolio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int DriverEmployeeId,
    string DriverFullName,
    string TractorUnitCode,
    string Trailer1Code,
    string? Trailer2Code,
    string RouteOrigin,
    string RouteDestination,
    DateTime ScheduledDepartureTimeUtc,
    bool CartaPorteInvoiced,
    string? CartaPorteFiscalUuid = null,
    string? SecuritySealNumber1 = null,
    string? SecuritySealNumber2 = null,
    string? Notes = null
);

public record AuthorizeTripDispatchDto(
    int DispatchId,
    string AuthorizerUser,
    bool Approved,
    string? SecuritySealNumber1 = null,
    string? SecuritySealNumber2 = null,
    string? Notes = null
);

public record ReleaseTripDispatchDto(
    int DispatchId,
    string GateOfficerUser,
    decimal DepartureOdometerKm,
    string SecuritySealVerified,
    string? Notes = null
);

public record DispatchDocumentRequirementDto(
    int Id,
    int CompanyId,
    DispatchDocumentType DocumentType,
    string DocumentName,
    string Description,
    bool IsMandatory,
    bool AppliesToHazmatOnly,
    bool AppliesToCrossBorderOnly,
    string FileExtensionAllowed,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record SaveDispatchDocumentRequirementDto(
    int CompanyId,
    DispatchDocumentType DocumentType,
    string DocumentName,
    string Description,
    bool IsMandatory,
    bool AppliesToHazmatOnly,
    bool AppliesToCrossBorderOnly,
    string FileExtensionAllowed,
    bool IsActive
);

public record TripRouteStretchLogDto(
    int Id,
    int CompanyId,
    int DispatchAuthorizationId,
    string DispatchFolio,
    int StretchOrder,
    string OriginLocationName,
    string DestinationLocationName,
    decimal DistanceKm,
    decimal EstimatedHours,
    bool IsTollHighway,
    bool IsCriticalRiskRoute,
    DateTime? CheckpointArrivalUtc,
    string? CheckpointComments,
    DateTime CreatedAtUtc
);

public record AddTripRouteStretchDto(
    int DispatchAuthorizationId,
    string DispatchFolio,
    int StretchOrder,
    string OriginLocationName,
    string DestinationLocationName,
    decimal DistanceKm,
    decimal EstimatedHours,
    bool IsTollHighway = true,
    bool IsCriticalRiskRoute = false
);

public record RecordCheckpointArrivalDto(
    int StretchLogId,
    DateTime ArrivalTimeUtc,
    string CheckpointComments,
    string ReportedByUser
);

public record TripDispatchExceptionDto(
    int Id,
    int CompanyId,
    int DispatchAuthorizationId,
    string DispatchFolio,
    string ExceptionReasonCode,
    string Description,
    decimal DelayMinutes,
    string ReportedByUser,
    DateTime ReportedAtUtc,
    bool IsResolved,
    string? ResolutionNotes,
    DateTime CreatedAtUtc
);

public record ReportDispatchExceptionDto(
    int CompanyId,
    int DispatchAuthorizationId,
    string DispatchFolio,
    string ExceptionReasonCode,
    string Description,
    decimal DelayMinutes,
    string ReportedByUser
);

public record ResolveDispatchExceptionDto(
    int ExceptionId,
    string ResolutionNotes,
    string ResolvedByUser
);

public record YardExpressDepartureDto(
    int Id,
    int CompanyId,
    string DepartureFolio,
    int DispatchAuthorizationId,
    string DispatchFolio,
    YardDepartureType DepartureType,
    string TractorUnitCode,
    string TrailerCode,
    int DriverEmployeeId,
    string DriverFullName,
    decimal DepartureOdometerKm,
    string SecuritySealNumber,
    string GateOfficerUser,
    DateTime DepartureTimestampUtc,
    string YardGateLocationCode,
    string? DepartureHashSha256,
    DateTime CreatedAtUtc
);

public record RegisterYardExpressDepartureDto(
    int CompanyId,
    int DispatchAuthorizationId,
    string DispatchFolio,
    YardDepartureType DepartureType,
    string TractorUnitCode,
    string TrailerCode,
    int DriverEmployeeId,
    string DriverFullName,
    decimal DepartureOdometerKm,
    string SecuritySealNumber,
    string GateOfficerUser,
    string YardGateLocationCode = "GATE-01"
);

public record TripDispatchSummaryDto(
    int TotalDispatchesCount,
    int PendingDocumentationCount,
    int ReadyForDispatchCount,
    int DispatchedInRouteCount,
    int RetainedAtGateCount,
    int ExpressDeparturesCount,
    int ActiveExceptionsCount,
    decimal TotalDispatchedKilometers
);
