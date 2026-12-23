using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// Sub-lote D-01.125: DTOs para Lashing, Trip Details, Lowes, Unit Groups y Fuel Audit
// ============================================================================

#region Cargo Lashing DTOs (brwAsignacionAmarresBitacoras.aspx)

public sealed record CargoLashingAssignmentFilterDto(
    int? CompanyId = null,
    bool? SinAmarre = null,
    string? Bitacora = null,
    string? Origen = null,
    string? Unidad = null,
    DateTime? FechaIn = null,
    DateTime? FechaFin = null,
    int? IdTrabajador = null
);

public sealed record CargoLashingAssignmentItemDto(
    int Id,
    int CompanyId,
    int AssignmentOrderId,
    string AssignmentFolio,
    int WorkerId,
    string WorkerName,
    DateTime LashingDateUtc,
    string LashingType,
    decimal DiurnoFactor,
    decimal NocturnoFactor,
    bool HasMealAllowance,
    bool IsForeignTrip,
    bool IsHolidayTrip,
    string Status
);

public sealed record SaveCargoLashingAssignmentRequest(
    int CompanyId,
    int AssignmentOrderId,
    int WorkerId,
    string Tipo,
    decimal Diurno,
    decimal Nocturno,
    bool Cena,
    bool Foraneo,
    bool Festivo,
    DateTime FechaAmarre
);

#endregion

#region Trip Details & Toll Booths DTOs (brwAsignacionDetalleReadOnly.aspx / B1)

public sealed record AssignmentOrderTripDetailResponse(
    int AssignmentOrderId,
    string Folio,
    int CompanyId,
    string UnitEconomicNumber,
    string? DollyEconomicNumber,
    string? Trailer1EconomicNumber,
    string? Trailer2EconomicNumber,
    bool IsIntermodalTied,
    string? LeadOperatorName,
    string? AssistantOperatorName,
    decimal OperatorAdvanceAmount,
    decimal AssistantAdvanceAmount,
    decimal TotalKilometers,
    decimal TotalMiles,
    decimal TotalDieselLiters,
    DateTime? ScheduledDepartureUtc,
    DateTime? ScheduledArrivalUtc,
    string? CasetaValidationUser,
    DateTime? CasetaValidationDateUtc,
    bool CasetaValidationActive,
    IReadOnlyList<RouteLegDetailDto> RouteLegs,
    IReadOnlyList<TripTollBoothItemDto> TollBooths,
    decimal TotalTollAmount,
    decimal TotalAgreementAmount,
    decimal TotalCashAmount,
    IReadOnlyList<ReeferThermoEngineHoursDto> Thermos,
    IReadOnlyList<FreightOrderExternalDataDto> FreightOrders
);

public sealed record RouteLegDetailDto(
    int LegId,
    string LegName,
    decimal Kilometers,
    decimal Miles,
    string MovementType
);

public sealed record TripTollBoothItemDto(
    int Id,
    int AssignmentOrderId,
    int? RouteLegId,
    string? RouteLegName,
    int TollBoothId,
    string TollBoothName,
    string? CrossingType,
    decimal Amount,
    bool HasAgreement,
    bool IsReconciled,
    int SortOrder,
    string Status,
    DateTime? ValidatedAtUtc,
    string? ValidatedBy
);

public sealed record ReeferThermoEngineHoursDto(
    int TrailerId,
    string TrailerEconomicNumber,
    int InitialEngineHours,
    int FinalEngineHours,
    int LastSettlementEngineHours
);

public sealed record FreightOrderExternalDataDto(
    int OrderId,
    string? InternalScaleFolio,
    string? InternalCustomerFolio,
    string? WaybillRemision,
    string? NetWeight,
    string? CustomerWeight
);

public sealed record SaveTripTollBoothRequest(
    int CompanyId,
    int AssignmentOrderId,
    int? RouteLegId,
    int TollBoothId,
    string TollBoothName,
    decimal Amount,
    string? CrossingType = null,
    bool HasAgreement = false
);

public sealed record UpdateReeferThermoHoursRequest(
    int AssignmentOrderId,
    int TrailerId,
    int InitialHours,
    int FinalHours,
    int LastSettlementHours
);

public sealed record SaveFreightOrderExternalDataRequest(
    int OrderId,
    string? InternalScaleFolio,
    string? InternalCustomerFolio,
    string? WaybillRemision,
    string? NetWeight,
    string? CustomerWeight
);

public sealed record UpdateTripRouteTollsRequest(
    int AssignmentOrderId,
    int RelationLegId,
    int RouteLegId
);

#endregion

#region Lowes Corporate Cards DTOs (brwAsignacionMasivaTarjetasLowes.aspx)

public sealed record LowesCardWorkerAssignmentFilterDto(
    int? CompanyId = null,
    string? Filtro = "TODOS",
    int? CardId = null,
    string? WorkerSearch = null,
    string? CardNumber = null
);

public sealed record LowesCardWorkerAssignmentItemDto(
    int AssignmentId,
    int CardId,
    string CardNumber,
    int EmployeeId,
    string EmployeeName,
    DateTime AssignmentStartUtc,
    DateTime? AssignmentEndUtc,
    string Status,
    string? DeactivationReason
);

public sealed record SaveLowesCardAssignmentRequest(
    int CompanyId,
    int CardId,
    int EmployeeId,
    DateTime AssignmentStartUtc,
    DateTime? AssignmentEndUtc = null
);

public sealed record LowesCardBajaRequest(
    int CardId,
    string MotivoBaja
);

public sealed record UpdateLowesCardAssignmentEndDateRequest(
    int AssignmentId,
    DateTime AssignmentEndUtc
);

public sealed record BatchLowesCardAssignmentItemDto(
    string CardNumber,
    string EmployeeCodeOrRfc,
    DateTime AssignmentStartUtc,
    DateTime? AssignmentEndUtc
);

public sealed record BatchSaveLowesCardAssignmentRequest(
    int CompanyId,
    IReadOnlyList<BatchLowesCardAssignmentItemDto> Items
);

#endregion

#region Fleet Unit Group Relations DTOs (brwAsignacionUnidadesGrupo.aspx)

public sealed record FleetUnitGroupItemDto(
    int GroupId,
    string GroupName,
    string? Description,
    int AssignedUnitCount
);

public sealed record FleetUnitOptionDto(
    int UnitId,
    string EconomicNumber,
    string? PlateNumber,
    string? UnitType,
    string Status
);

public sealed record AssignUnitToGroupRequest(
    int CompanyId,
    int GroupId,
    int UnitId
);

public sealed record BatchAssignUnitsToGroupRequest(
    int CompanyId,
    int GroupId,
    IReadOnlyList<int> UnitIds
);

public sealed record UnitGroupAssignmentOperationResultDto(
    int UnitId,
    int StatusCode,
    string Status,
    string Message
);

#endregion

#region Fuel Audit DTOs (brwauditoriacombustible.aspx)

public sealed record FuelTripAuditFilterDto(
    int? CompanyId = null,
    string? AuditStatus = "TODOS",
    string? UnitEconomicNumber = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null
);

public sealed record FuelTripAuditItemDto(
    int Id,
    int CompanyId,
    int SettlementId,
    string SettlementFolio,
    int UnitId,
    string UnitEconomicNumber,
    int OperatorId,
    string OperatorName,
    decimal TotalKmTraveled,
    decimal TotalLitersLoaded,
    decimal ActualEfficiencyKmPerLiter,
    decimal TargetEfficiencyKmPerLiter,
    decimal EfficiencyVariancePercent,
    decimal FuelDeductionAmount,
    decimal FuelBonusAmount,
    string AuditStatus,
    DateTime? AuditedAtUtc,
    string? AuditedBy
);

public sealed record RegisterFuelTripAuditRequest(
    int CompanyId,
    int SettlementId,
    string SettlementFolio,
    int UnitId,
    string UnitEconomicNumber,
    int OperatorId,
    string OperatorName,
    decimal TotalKmTraveled,
    decimal TotalLitersLoaded,
    decimal TargetEfficiencyKmPerLiter,
    decimal DieselPricePerLiter = 24.50m,
    decimal BonusRatePerLiter = 2.00m
);

public sealed record FuelAuditSummaryDto(
    int TotalAuditedTrips,
    int GreenCount,
    int YellowCount,
    int RedCount,
    decimal TotalDeductionsAmount,
    decimal TotalBonusAmount
);

#endregion
