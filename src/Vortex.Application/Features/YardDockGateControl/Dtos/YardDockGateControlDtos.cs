using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.YardDockGateControl.Dtos;

public record CreateYardLocationPayload(
    string Code,
    string Name,
    string Address,
    string City,
    string State,
    string PostalCode,
    decimal Latitude,
    decimal Longitude,
    int TotalCapacity,
    string ContactName,
    string Phone
);

public record YardLocationDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string City,
    string State,
    decimal Latitude,
    decimal Longitude,
    int TotalCapacity,
    int OccupiedSlots,
    int AvailableSlots,
    int ActiveDocksCount,
    string ContactName,
    string Phone,
    bool IsActive
);

public record ConfigureDockBayPayload(
    int YardLocationId,
    string BayNumber,
    string Section,
    DockType DockType,
    string? Notes
);

public record DockBayDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    string YardName,
    string BayNumber,
    string Section,
    string DockType,
    string Status,
    string? CurrentUnitNumber,
    string? CurrentTrailerNumber,
    int? CurrentAssignmentOrderId,
    DateTime? OccupiedSinceUtc,
    string? Notes
);

public record RegisterGateAccessPayload(
    int YardLocationId,
    GateMovementType MovementType,
    string UnitEconomicNumber,
    string UnitPlate,
    string? Trailer1Number,
    string? Trailer1Plate,
    string? Trailer2Number,
    string? Trailer2Plate,
    string? DollyNumber,
    int OperatorEmployeeId,
    string OperatorName,
    int GuardEmployeeId,
    string GuardName,
    decimal OdometerKm,
    decimal FuelLevelPercentage,
    string? TripFolio,
    int? AssignmentOrderId,
    string PhysicalConditionNotes,
    bool HasDiscrepancies,
    string? DiscrepancyDetails
);

public record GateAccessLogDto(
    int Id,
    int CompanyId,
    string Folio,
    int YardLocationId,
    string YardName,
    string MovementType,
    DateTime AccessTimestampUtc,
    string UnitEconomicNumber,
    string UnitPlate,
    string? Trailer1Number,
    string? Trailer2Number,
    string? DollyNumber,
    string OperatorName,
    string GuardName,
    decimal OdometerKm,
    decimal FuelLevelPercentage,
    string? TripFolio,
    bool HasDiscrepancies,
    string? DiscrepancyDetails,
    int SealInspectionsCount
);

public record RegisterSecuritySealInspectionPayload(
    int GateAccessLogId,
    int? AssignmentOrderId,
    string TrailerNumber,
    string SealNumber1,
    string? SealNumber2,
    string? SealNumber3,
    SealInspectionStatus SealStatus,
    string FiscalAuthorityOrigin,
    string InspectorName,
    string? PhotoEvidenceUrl,
    string? DiscrepancyNotes
);

public record SecuritySealInspectionDto(
    int Id,
    int CompanyId,
    int GateAccessLogId,
    string GateAccessFolio,
    string TrailerNumber,
    string SealNumber1,
    string? SealNumber2,
    string? SealNumber3,
    string SealStatus,
    string FiscalAuthorityOrigin,
    string InspectorName,
    string? PhotoEvidenceUrl,
    bool IsAuditedByMesaControl,
    string? AuditedBy,
    DateTime? AuditedAtUtc,
    string? DiscrepancyNotes,
    DateTime CreatedAtUtc
);

public record CreateYardManeuverPayload(
    int YardLocationId,
    int? YardDockBayId,
    string UnitEconomicNumber,
    string? TrailerNumber,
    string ManeuverType,
    string AssignedCrewTeamName,
    string ManeuverOperatorName,
    DateTime ScheduledStartUtc,
    decimal CostAmount,
    string? Notes
);

public record UpdateManeuverStatusPayload(
    int ManeuverId,
    ManeuverStatus NewStatus,
    DateTime? TimestampUtc,
    int DemurrageMinutes,
    bool IsDemurrageImputableToClient,
    string? Notes
);

public record YardManeuverDto(
    int Id,
    int CompanyId,
    string Folio,
    int YardLocationId,
    string YardName,
    int? YardDockBayId,
    string? BayNumber,
    string UnitEconomicNumber,
    string? TrailerNumber,
    string ManeuverType,
    string AssignedCrewTeamName,
    string ManeuverOperatorName,
    DateTime ScheduledStartUtc,
    DateTime? ActualStartUtc,
    DateTime? ActualEndUtc,
    int DurationMinutes,
    string Status,
    int DemurrageMinutes,
    bool IsDemurrageImputableToClient,
    decimal CostAmount,
    string? Notes
);

public record RecordDockDemurragePayload(
    int YardDockBayId,
    int? AssignmentOrderId,
    string UnitEconomicNumber,
    string TrailerNumber,
    DateTime ArrivalAtDockUtc,
    DateTime? OperationsStartUtc,
    DateTime? OperationsEndUtc,
    DateTime? DepartureFromDockUtc,
    int AllowedFreeMinutes,
    decimal CustomerChargeAmount,
    string? Justification
);

public record DockDemurrageDto(
    int Id,
    int CompanyId,
    int YardDockBayId,
    string BayNumber,
    int? AssignmentOrderId,
    string UnitEconomicNumber,
    string TrailerNumber,
    DateTime ArrivalAtDockUtc,
    DateTime? OperationsStartUtc,
    DateTime? OperationsEndUtc,
    DateTime? DepartureFromDockUtc,
    int AllowedFreeMinutes,
    int TotalMinutesAtDock,
    int ExcessDemurrageMinutes,
    string ColorSemaphore,
    string DemurrageStatus,
    decimal CustomerChargeAmount,
    string? Justification
);

public record RegisterEquipmentToolInspectionPayload(
    int? GateAccessLogId,
    string UnitEconomicNumber,
    string? TrailerNumber,
    string OperatorName,
    bool HasTarpaulins,
    int TarpaulinsCount,
    bool HasChains,
    int ChainsCount,
    bool HasBinders,
    int BindersCount,
    bool HasExtinguisher,
    bool HasReflectiveTriangles,
    bool HasToolkit,
    InspectionApprovalStatus InspectionResult,
    string? Observations
);

public record EquipmentToolInspectionDto(
    int Id,
    int CompanyId,
    int? GateAccessLogId,
    string UnitEconomicNumber,
    string? TrailerNumber,
    string OperatorName,
    DateTime InspectionDateUtc,
    bool HasTarpaulins,
    int TarpaulinsCount,
    bool HasChains,
    int ChainsCount,
    bool HasBinders,
    int BindersCount,
    bool HasExtinguisher,
    bool HasReflectiveTriangles,
    bool HasToolkit,
    string InspectionResult,
    string? Observations
);

public record YardControlSummaryDto(
    int TotalUnitsInYard,
    int ActiveDocksOccupied,
    int TotalActiveDocks,
    int DemurrageAlertsCount,
    int PendingSealAuditsCount,
    int TodayGateMovementsCount,
    decimal AverageDockStayMinutes
);

public record AuditSealRequest(string AuditorName, string? Notes);
