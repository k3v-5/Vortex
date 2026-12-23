using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record MaintenanceIncidentTrackingItemWave03Dto(
    int WorkOrderId,
    string Folio,
    string OrderType,
    string UnitEconomicNumber,
    string WorkshopName,
    string? FailureReported,
    decimal EstimatedCost,
    string Status,
    DateTime CreatedAtUtc);

public sealed record MaintenanceIncidentsTrackingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    int OpenIncidentsCount,
    IReadOnlyList<MaintenanceIncidentTrackingItemWave03Dto> Items);

public sealed record ExternalMaintenanceItemWave03Dto(
    int WorkOrderId,
    string Folio,
    string UnitEconomicNumber,
    string WorkshopName,
    decimal LaborCost,
    decimal PartsCost,
    decimal EstimatedCost,
    string Status,
    DateTime CreatedAtUtc);

public sealed record ExternalMaintenanceTrackingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalEstimatedCost,
    IReadOnlyList<ExternalMaintenanceItemWave03Dto> Items);

public sealed record YardMovementTrackingItemWave03Dto(
    int RecordId,
    string Folio,
    string YardName,
    string TrailerOrContainerCode,
    string OriginSpot,
    string DestinationSpot,
    string HostlerUnitCode,
    string MovementType,
    DateTime RequestedAtUtc,
    string Status);

public sealed record YardMovementsTrackingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<YardMovementTrackingItemWave03Dto> Items);

public sealed record TransferMovementTrackingItemWave03Dto(
    int RecordId,
    int OrderId,
    string Trailer1Code,
    string Trailer2Code,
    string OriginLocalityName,
    string DestinationLocalityName,
    string SegmentDescription,
    string SegmentStatus,
    DateTime AssignedAtUtc);

public sealed record TransferMovementsTrackingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<TransferMovementTrackingItemWave03Dto> Items);

public sealed record ServiceRequestTrackingItemWave03Dto(
    int RecordId,
    string YardName,
    string UnitEconomicNumber,
    string ServiceCode,
    string ServiceTypeName,
    string OperatorName,
    decimal TotalCost,
    string AlertLevel,
    DateTime ExecutionDateUtc);

public sealed record ServiceRequestsTrackingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalCost,
    IReadOnlyList<ServiceRequestTrackingItemWave03Dto> Items);

public sealed record UpdateTrackingTrailerWave03Request(
    string TrailerCode,
    string? SecondaryTrailerCode = null,
    string? PerformedBy = null);

public sealed record UpdateTrackingTrailerWave03Response(
    int RecordId,
    string TrailerCode,
    string Message);
