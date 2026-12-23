using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Security.DTOs;

public record AccidentClaimRecordDto(
    int Id,
    int CompanyId,
    string Folio,
    string InsuranceClaimNumber,
    string InternalReportFolio,
    string InsuranceCompany,
    int? AssignmentOrderId,
    string OrderFolio,
    int UnitId,
    string TractorEconomicNumber,
    string Trailer1EconomicNumber,
    string Trailer2EconomicNumber,
    string DollyEconomicNumber,
    int OperatorId,
    string OperatorName,
    DateTime IncidentDateUtc,
    string LocationDescription,
    double Latitude,
    double Longitude,
    string IncidentType,
    string Severity,
    bool HasInjuries,
    bool HasFatalities,
    bool IsCompanyAtFault,
    decimal TowingCostMxn,
    decimal TrafficFinesCostMxn,
    decimal MaintenanceRepairCostMxn,
    decimal InsuranceDeductibleCostMxn,
    bool WithOperatorCharge,
    decimal OperatorChargeAmountMxn,
    decimal TotalIncidentCostMxn,
    string Status,
    string StatusTractorEquipment,
    string StatusTrailerEquipment,
    string AdjusterName,
    string AdjusterPhone,
    string Notes);

public record SecurityEscortMissionDto(
    int Id,
    int CompanyId,
    string Folio,
    int? AssignmentOrderId,
    string OrderFolio,
    string CustomerName,
    string TractorEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    string EscortType,
    string SecurityVendorName,
    string EscortVehiclePlates,
    string LeadOfficerName,
    string LeadOfficerPhone,
    string RouteOrigin,
    string RouteDestination,
    string HighRiskCorridorName,
    string Status,
    DateTime ScheduledStartUtc,
    DateTime? ActualStartUtc,
    DateTime? CompletedAtUtc,
    int CheckpointsReportedCount,
    string Notes);

public record RemoteEngineCutProtocolDto(
    int Id,
    int CompanyId,
    string Folio,
    int UnitId,
    string TractorEconomicNumber,
    string TriggerReason,
    string RequestedBy,
    string AuthorizedBy,
    string ExecutionType,
    double CurrentSpeedKmHAtExecution,
    double LatitudeAtExecution,
    double LongitudeAtExecution,
    string LocationDescriptionAtExecution,
    string Status,
    DateTime? ExecutedAtUtc,
    DateTime? RestoredAtUtc,
    string? RestoredBy,
    string Notes);

public record CreateAccidentClaimRequest(
    string InsuranceClaimNumber,
    string InsuranceCompany,
    int? AssignmentOrderId,
    string OrderFolio,
    int UnitId,
    string TractorEconomicNumber,
    string Trailer1EconomicNumber,
    int OperatorId,
    string OperatorName,
    DateTime IncidentDateUtc,
    string LocationDescription,
    double Latitude,
    double Longitude,
    string IncidentType,
    string Severity,
    bool HasInjuries,
    bool HasFatalities,
    bool IsCompanyAtFault,
    decimal TowingCostMxn,
    decimal TrafficFinesCostMxn,
    decimal MaintenanceRepairCostMxn,
    decimal InsuranceDeductibleCostMxn,
    string AdjusterName,
    string AdjusterPhone,
    string Notes);

public record UpdateAccidentClaimStatusRequest(
    string Status,
    string StatusTractorEquipment,
    string StatusTrailerEquipment,
    string Notes);

public record CreateSecurityEscortRequest(
    int? AssignmentOrderId,
    string OrderFolio,
    string CustomerName,
    decimal CargoValueMxn,
    bool IsNightTravel,
    string TractorEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    string EscortType,
    string SecurityVendorName,
    string EscortVehiclePlates,
    string LeadOfficerName,
    string LeadOfficerPhone,
    string RouteOrigin,
    string RouteDestination,
    string HighRiskCorridorName,
    DateTime ScheduledStartUtc);

public record UpdateSecurityEscortStatusRequest(
    string Status,
    int CheckpointsIncrement,
    string Notes);

public record RequestEngineCutRequest(
    int UnitId,
    string TractorEconomicNumber,
    string TriggerReason,
    string RequestedBy,
    string AuthorizedBy,
    string ExecutionType,
    double CurrentSpeedKmH,
    double Latitude,
    double Longitude,
    string LocationDescription);

public record RestoreEngineCutRequest(
    string RestoredBy,
    string Reason);

public record SecurityRiskDashboardSummaryDto(
    int ActiveAccidentClaimsCount,
    int TotalSiniestrosYearToDate,
    decimal TotalClaimsCostMxnYearToDate,
    int ActiveEscortMissionsCount,
    int TotalEscortsCompletedMonthToDate,
    int ActiveEngineCutBlocksCount,
    IReadOnlyList<AccidentClaimRecordDto> RecentClaims,
    IReadOnlyList<SecurityEscortMissionDto> ActiveEscorts,
    IReadOnlyList<RemoteEngineCutProtocolDto> RecentEngineCuts);
