using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L812: brwdictamenesverificacionuva.aspx
public record UvaVerificationDictamenLegacyDto(
    int Id,
    int CompanyId,
    string InspectionFolio,
    string EconomicNumber,
    string UvaDictamenFolio,
    string UvaVerificationCenter,
    string UvaHologramNumber,
    DateTime InspectionDateUtc,
    DateTime UvaValidityExpirationDateUtc,
    string OverallResult,
    string InspectionType,
    string InspectorName,
    bool IsExpired,
    string? Notes);

public record UvaVerificationDictamenSummaryLegacyDto(
    int TotalCount,
    int ApprovedCount,
    int RejectedCount,
    int ExpiredCount,
    IReadOnlyList<UvaVerificationDictamenLegacyDto> Items);

public record UpsertUvaVerificationDictamenLegacyRequest(
    int CompanyId,
    string InspectionFolio,
    string EconomicNumber,
    string UvaDictamenFolio,
    string UvaVerificationCenter,
    string UvaHologramNumber,
    DateTime InspectionDateUtc,
    DateTime UvaValidityExpirationDateUtc,
    string OverallResult,
    string InspectionType,
    string InspectorName,
    string? Notes,
    string User);

// L813: brwdispensadorespatio.aspx
public record YardFuelDispenserAuditLegacyDto(
    int Id,
    int CompanyId,
    string TransactionFolio,
    string TankCode,
    string DispenserHoseCode,
    string EconomicNumber,
    string OperatorName,
    DateTime DispensedAtUtc,
    decimal LitersDispensed,
    decimal OdometerKm,
    decimal EcmOdometerKm,
    decimal PreviousOdometerKm,
    decimal CalculatedEfficiencyKmpl,
    decimal ExpectedEfficiencyKmpl,
    string EfficiencyStatus);

public record YardFuelDispenserAuditSummaryLegacyDto(
    int TotalTransactions,
    decimal TotalLitersDispensed,
    decimal AverageEfficiencyKmpl,
    int AnomalyCount,
    IReadOnlyList<YardFuelDispenserAuditLegacyDto> Items);

public record RegisterYardFuelDispenserAuditLegacyRequest(
    int CompanyId,
    string TransactionFolio,
    string TankCode,
    string DispenserHoseCode,
    string EconomicNumber,
    string OperatorName,
    DateTime DispensedAtUtc,
    decimal LitersDispensed,
    decimal OdometerKm,
    decimal EcmOdometerKm,
    decimal PreviousOdometerKm,
    decimal ExpectedEfficiencyKmpl,
    string User);

// L814: brwDispersionViajes.aspx
public record TripDispersionOrderLegacyDto(
    int Id,
    int CompanyId,
    int OrderId,
    string LoadNumber,
    string AgreementName,
    string TripType,
    decimal NetRateAmount,
    int StopsCount,
    string OriginCity,
    string DestinationCity,
    DateTime OrderReceivedAtUtc,
    int? AssignedProviderId,
    string? AssignedProviderName,
    int? AssignedPowerUnitId,
    string? AssignedPowerUnitCode,
    string DispersionStatus,
    int WeekNumber);

public record TripDispersionOrderFilterLegacyRequest(
    int CompanyId,
    int? OrderId = null,
    string? AgreementName = null,
    string? TripType = null,
    string? ProviderName = null,
    string? Status = null,
    int? WeekNumber = null,
    string? LoadNumber = null,
    string? OriginCity = null,
    string? DestinationCity = null,
    int? MinStops = null,
    int? MaxStops = null,
    bool ShowAssigned = true,
    bool ShowFinished = false,
    DateTime? ReceivedFromUtc = null,
    DateTime? ReceivedToUtc = null);

public record TripDispersionOrderPowerUnitItemLegacyDto(
    int OrderId,
    int? PowerUnitId,
    string? PowerUnitCode);

public record AssignCarrierToDispersionOrdersLegacyRequest(
    int CompanyId,
    int ProviderId,
    string ProviderName,
    IReadOnlyList<TripDispersionOrderPowerUnitItemLegacyDto> Orders,
    string User);

public record UpsertTripDispersionOrderLegacyRequest(
    int CompanyId,
    int OrderId,
    string LoadNumber,
    string AgreementName,
    string TripType,
    decimal NetRateAmount,
    int StopsCount,
    string OriginCity,
    string DestinationCity,
    DateTime OrderReceivedAtUtc,
    int WeekNumber,
    string? SuatPayloadJson,
    string User);

public record TripDispersionSuatPayloadLegacyDto(
    int OrderId,
    string LoadNumber,
    string SuatPayloadJson);

// L815 & L816: brwDisponibilidadRemolques.aspx & brwDisponibilidadTractos.aspx
public record UnitGroupOptionLegacyDto(
    int UnitGroupId,
    string UnitGroupName);

public record FleetUnitMonitoringRowLegacyDto(
    int Id,
    int CompanyId,
    int UnitGroupId,
    string UnitGroupName,
    string UnitCategory,
    string ClassificationOrType,
    string EconomicNumber,
    string? OperatorName,
    string? ClientName,
    string? RouteName,
    string? OriginLocation,
    string? DestinationLocation,
    DateTime? MovementOrDispatchDateUtc,
    DateTime? RouteEndDateUtc,
    string? RowColorHex,
    string MonitoringStatus);

public record FleetUnitMonitoringResultLegacyDto(
    IReadOnlyList<UnitGroupOptionLegacyDto> UnitGroups,
    IReadOnlyList<FleetUnitMonitoringRowLegacyDto> Rows);

public record UpsertFleetUnitMonitoringLegacyRequest(
    int CompanyId,
    int UnitGroupId,
    string UnitGroupName,
    string UnitCategory,
    string ClassificationOrType,
    string EconomicNumber,
    string? OperatorName,
    string? ClientName,
    string? RouteName,
    string? OriginLocation,
    string? DestinationLocation,
    DateTime? MovementOrDispatchDateUtc,
    DateTime? RouteEndDateUtc,
    string? RowColorHex,
    string MonitoringStatus,
    string User);

// L817: brwDisponibilidadUnidades.aspx
public record UnitAvailabilityYardRowLegacyDto(
    int Id,
    int CompanyId,
    string EconomicNumber,
    string CoordinatorName,
    DateTime AvailabilityDateUtc,
    string? ZoneName,
    string? CommentText,
    string? FollowUpStatusStart,
    DateTime? FollowUpStartAtUtc,
    string? FollowUpStatusFinal,
    DateTime? FollowUpFinalAtUtc);

public record UnitAvailabilityGridResultLegacyDto(
    bool IsStartWindowOpen,
    bool IsFinalWindowOpen,
    string StartWindowFromHm,
    string StartWindowToHm,
    string FinalWindowFromHm,
    string FinalWindowToHm,
    IReadOnlyList<UnitAvailabilityYardRowLegacyDto> Rows);

public record UpdateUnitAvailabilityZonesBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<string> EconomicNumbers,
    DateTime AvailabilityDateUtc,
    string? ZoneName,
    bool ClearZone,
    string CoordinatorName,
    string User);

public record UpdateUnitAvailabilityCommentsBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<string> EconomicNumbers,
    DateTime AvailabilityDateUtc,
    string? CommentText,
    bool ClearComment,
    string CoordinatorName,
    string User);

public record RegisterUnitAvailabilityFollowUpLegacyRequest(
    int CompanyId,
    string EconomicNumber,
    DateTime AvailabilityDateUtc,
    string Moment,
    string? FollowUpStatus,
    bool ClearFollowUp,
    string? SimulatedTimeOfDayHm,
    string CoordinatorName,
    string User);

public record SaveUnitAvailabilityFollowUpWindowConfigLegacyRequest(
    int CompanyId,
    string StartWindowFromHm,
    string StartWindowToHm,
    string FinalWindowFromHm,
    string FinalWindowToHm,
    string User);
