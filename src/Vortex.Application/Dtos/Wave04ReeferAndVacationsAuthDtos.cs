using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ReeferTempTelemetryRowWave04Dto(
    int Id,
    int ColdChainTripOrderId,
    int ReeferUnitAssetId,
    string ReeferEquipmentCode,
    DateTime TelemetryTimestampUtc,
    decimal SetPointCelsius,
    decimal ReturnAirTempCelsius,
    decimal DischargeAirTempCelsius,
    decimal AmbientTempCelsius,
    string OperatingMode,
    decimal FuelLevelPercent,
    decimal BatteryVoltage,
    bool IsOutOfRange);

public record ReeferTempTelemetryBrowserWave04ResponseDto(
    int TotalCount,
    int OutOfRangeCount,
    IReadOnlyList<ReeferTempTelemetryRowWave04Dto> Items);

public record LeaveAuthorizationRowWave04Dto(
    int RequestId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    DateTime StartDate,
    DateTime EndDate,
    int RequestedDays,
    string Status,
    string? ImmediateSupervisorName,
    DateTime? ApprovedBySupervisorDate,
    string? HrApproverName,
    DateTime? ApprovedByHrDate);

public record LeaveAuthorizationActionWave04Request(
    IReadOnlyList<int> RequestIds,
    string AuthorityLevel,
    string Action,
    string? Reason = null);

public record LeaveAuthorizationResultWave04Dto(
    int ProcessedCount,
    string AuthorityLevel,
    string Action,
    string Message);

public record UniformPayrollCostRowWave04Dto(
    int OrderId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime IssuanceDate,
    string IssuanceType,
    string DeliveryYard,
    string Status,
    int TotalPieces,
    decimal TotalValue);

public record UniformPayrollCostResponseWave04Dto(
    int TotalCount,
    int TotalPieces,
    decimal TotalCost,
    IReadOnlyList<UniformPayrollCostRowWave04Dto> Items);
