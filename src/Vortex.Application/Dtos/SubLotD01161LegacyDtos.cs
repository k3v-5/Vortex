using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// L848: brwGraficasPorGrupo.aspx
// =================================================================================================

public record KpiChartGroupPermissionLegacyDto(
    int Id,
    int CompanyId,
    int GroupId,
    string GroupName,
    int UserId,
    string KpiChartCode,
    string KpiChartTitle,
    int DisplayOrder);

public record KpiChartGroupSummaryLegacyDto(
    int GroupId,
    string GroupName,
    List<KpiChartGroupPermissionLegacyDto> Charts);

public record SaveKpiChartGroupPermissionLegacyRequest(
    int Id,
    int CompanyId,
    int GroupId,
    string GroupName,
    int UserId,
    string KpiChartCode,
    string KpiChartTitle,
    int DisplayOrder,
    string User = "SYSTEM");

// =================================================================================================
// L849: brwHerramienta.aspx
// =================================================================================================

public record AssignedToolLoanLegacyDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerName,
    int WarehouseId,
    int ToolId,
    string ToolName,
    string BitacoraFolio,
    string TrailerNumber,
    DateTime LoanDateUtc,
    decimal AssignedQty,
    decimal PendingReturnQty,
    int LastMovementType);

public record UpsertAssignedToolLoanLegacyRequest(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerName,
    int WarehouseId,
    int ToolId,
    string ToolName,
    string BitacoraFolio,
    string TrailerNumber,
    DateTime LoanDateUtc,
    decimal AssignedQty,
    string User = "SYSTEM");

public record ReturnAssignedToolLegacyRequest(
    int CompanyId,
    int LoanId,
    decimal ReturnQty,
    string User = "SYSTEM");

// =================================================================================================
// L850–L851: brwHistorialBitacoras.aspx & brwHistorialBitacorasLogistica.aspx
// =================================================================================================

public record TripLogTrackingHistoryLegacyDto(
    int Id,
    int CompanyId,
    string ChannelMode,
    string BitacoraFolio,
    int AssignmentOrderId,
    string UnitNumber,
    string TrailerNumber,
    string OperatorName,
    string CorridorName,
    string ContainerNumber,
    string CartaPorteFolio,
    string MovementType,
    bool IsCarrierOwned,
    bool IsLoading,
    bool IsUnloading,
    bool HasOrderEvidence,
    bool IsSettled,
    string Status,
    decimal OdometerKm,
    DateTime? RealDepartureUtc,
    DateTime? RealArrivalUtc);

public record UpsertTripLogTrackingHistoryLegacyRequest(
    int Id,
    int CompanyId,
    string ChannelMode,
    string BitacoraFolio,
    int AssignmentOrderId,
    string UnitNumber,
    string TrailerNumber,
    string OperatorName,
    string CorridorName,
    string ContainerNumber,
    string CartaPorteFolio,
    string MovementType,
    bool IsCarrierOwned,
    bool IsSettled,
    string Status,
    decimal OdometerKm,
    DateTime? RealDepartureUtc,
    DateTime? RealArrivalUtc,
    string User = "SYSTEM");

public record UpdateTripLogStageFlagLegacyRequest(
    int CompanyId,
    int TrackingId,
    bool FlagValue,
    string User = "SYSTEM");

// =================================================================================================
// L852: brwHistorialMovimientosPatio.aspx
// =================================================================================================

public record YardMovementHistoryLegacyDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    DateTime MovementDateUtc,
    string UnitNumber,
    string OperatorName,
    string OriginLocation,
    string DestinationLocation,
    string ContainerNumber,
    string MovementType,
    decimal Amount,
    string BusinessUnit,
    string Observations);

public record YardMovementHistorySummaryLegacyDto(
    int TotalMovements,
    decimal TotalAmount,
    List<YardMovementHistoryLegacyDto> Items);

public record UpsertYardMovementHistoryLegacyRequest(
    int Id,
    int CompanyId,
    string MovementFolio,
    DateTime MovementDateUtc,
    string UnitNumber,
    string OperatorName,
    string OriginLocation,
    string DestinationLocation,
    string ContainerNumber,
    string MovementType,
    decimal Amount,
    string BusinessUnit,
    string Observations,
    string User = "SYSTEM");

// =================================================================================================
// L853: BrwHistorialPosiciones.aspx
// =================================================================================================

public record GpsUnitPositionPointLegacyDto(
    int Id,
    int UnitId,
    string UnitNumber,
    int? BitacoraId,
    string? BitacoraFolio,
    DateTime PositionTimeUtc,
    decimal Latitude,
    decimal Longitude,
    string IgnitionStatus,
    decimal SpeedKmh,
    int HeadingDegrees);

public record GpsUnitPositionRouteSummaryLegacyDto(
    int PositionCount,
    int StoppedPointsCount,
    decimal? MinLatitude,
    decimal? MaxLatitude,
    decimal? MinLongitude,
    decimal? MaxLongitude,
    List<GpsUnitPositionPointLegacyDto> Points);

public record RecordGpsUnitPositionLegacyRequest(
    int CompanyId,
    int UnitId,
    string UnitNumber,
    int? BitacoraId,
    string? BitacoraFolio,
    DateTime PositionTimeUtc,
    decimal Latitude,
    decimal Longitude,
    string IgnitionStatus,
    decimal SpeedKmh,
    int HeadingDegrees);
