using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.TerminalYardControl.DTOs;

public record TerminalYardFacilityDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string LocationAddress,
    decimal? Latitude,
    decimal? Longitude,
    int TotalSpotsCapacity,
    int OccupiedSpotsCount,
    decimal OccupancyRatePercentage,
    bool IsGroupingYard,
    bool ShowInDriverApp,
    bool IsActive,
    string OperatingHours,
    string ManagerContact,
    DateTime CreatedAtUtc
);

public record TerminalYardParkingSpotDto(
    int Id,
    int CompanyId,
    int YardFacilityId,
    string YardFacilityName,
    int SpotNumber,
    string SpotName,
    string BlockZone,
    TerminalSpotType SpotType,
    TerminalSpotOccupancyStatus OccupancyStatus,
    string? OccupyingUnitNumber,
    string? OccupyingVinOrSerial,
    string? OccupyingTrailerNumber,
    DateTime? OccupiedSinceUtc,
    string? LastMovementFolio,
    DateTime CreatedAtUtc
);

public record TerminalYardInspectionChecklistDto(
    int Id,
    int YardGateAccessEventId,
    string SectionName,
    string ItemName,
    bool IsCompliant,
    string SeverityLevel,
    string? InspectorNotes,
    string? EvidencePhotoUrl
);

public record TerminalYardGateEventDto(
    int Id,
    int CompanyId,
    int YardFacilityId,
    string YardFacilityName,
    string Folio,
    TerminalGateEventType EventType,
    DateTime AccessTimestampUtc,
    string TractorUnitNumber,
    string TractorPlates,
    string? TrailerNumber,
    string? ContainerNumber,
    string? SealNumber,
    string? SecondarySealNumber,
    string DriverName,
    string DriverLicense,
    string CarrierName,
    string? DispatchOrderFolio,
    string? CustomerName,
    string? OriginOrDestination,
    TerminalGateInspectionStatus InspectionStatus,
    string? RejectionReason,
    string SecurityGuardUsername,
    int? AssignedParkingSpotId,
    string? AssignedSpotName,
    string? DigitalSignatureHash,
    string? Observations,
    List<TerminalYardInspectionChecklistDto> ChecklistItems
);

public record TerminalYardOperationExpenseDto(
    int Id,
    int YardSpottingMovementId,
    string ExpenseType,
    decimal Amount,
    string Currency,
    string? AuthorizedBy,
    string? ReceiptOrTicketNumber,
    string? ExpenseDescription,
    bool IsReimbursed,
    DateTime CreatedAtUtc
);

public record TerminalYardSpottingMovementDto(
    int Id,
    int CompanyId,
    int YardFacilityId,
    string YardFacilityName,
    string Folio,
    TerminalMovementType MovementType,
    TerminalMovementStatus Status,
    string UnitOrTrailerIdentifier,
    int? SourceSpotId,
    string? SourceSpotName,
    int? TargetSpotId,
    string? TargetSpotName,
    int? HostlerOperatorId,
    string HostlerOperatorName,
    string? SpotterTruckUnitNumber,
    DateTime RequestedAtUtc,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    decimal? InitialOdometer,
    decimal? FinalOdometer,
    decimal SpottingFeeAmount,
    bool IsBilled,
    string? BillingInvoiceFolio,
    string? DispatchOrderFolio,
    string? Observations,
    List<TerminalYardOperationExpenseDto> OperationExpenses
);

public record TerminalYardSummaryKpisDto(
    int TotalFacilitiesCount,
    int TotalCapacitySpots,
    int OccupiedSpotsCount,
    decimal OccupancyRatePercentage,
    int GateAccessTodayCount,
    int PendingSpottingMovementsCount,
    int CompletedSpottingMovementsCount,
    decimal TotalSpottingFeesAmount,
    decimal TotalExpensesAmount
);

public record CreateTerminalYardFacilityRequest(
    string Code,
    string Name,
    string LocationAddress,
    decimal? Latitude,
    decimal? Longitude,
    int TotalSpotsCapacity,
    bool IsGroupingYard,
    bool ShowInDriverApp,
    string OperatingHours,
    string ManagerContact
);

public record CreateTerminalYardParkingSpotRequest(
    int YardFacilityId,
    int SpotNumber,
    string SpotName,
    string BlockZone,
    TerminalSpotType SpotType
);

public record UpdateTerminalParkingSpotStatusRequest(
    int SpotId,
    TerminalSpotOccupancyStatus Status,
    string? OccupyingUnitNumber,
    string? OccupyingVinOrSerial,
    string? OccupyingTrailerNumber,
    string? MovementFolio
);

public record TerminalChecklistItemInput(
    string SectionName,
    string ItemName,
    bool IsCompliant,
    string SeverityLevel,
    string? InspectorNotes,
    string? EvidencePhotoUrl
);

public record RegisterTerminalGateAccessRequest(
    int YardFacilityId,
    TerminalGateEventType EventType,
    string TractorUnitNumber,
    string TractorPlates,
    string? TrailerNumber,
    string? ContainerNumber,
    string? SealNumber,
    string? SecondarySealNumber,
    string DriverName,
    string DriverLicense,
    string CarrierName,
    string? DispatchOrderFolio,
    string? CustomerName,
    string? OriginOrDestination,
    int? AssignedParkingSpotId,
    string? Observations,
    List<TerminalChecklistItemInput>? ChecklistItems
);

public record CreateTerminalSpottingMovementRequest(
    int YardFacilityId,
    TerminalMovementType MovementType,
    string UnitOrTrailerIdentifier,
    int? SourceSpotId,
    int? TargetSpotId,
    int? HostlerOperatorId,
    string HostlerOperatorName,
    string? SpotterTruckUnitNumber,
    decimal? SpottingFeeAmount,
    string? DispatchOrderFolio,
    string? Observations
);

public record CompleteTerminalSpottingMovementRequest(
    int MovementId,
    decimal? FinalOdometer,
    string? Observations
);

public record RegisterTerminalOperationExpenseRequest(
    int YardSpottingMovementId,
    string ExpenseType,
    decimal Amount,
    string Currency,
    string? AuthorizedBy,
    string? ReceiptOrTicketNumber,
    string? ExpenseDescription
);
