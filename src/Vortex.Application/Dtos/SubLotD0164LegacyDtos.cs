using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record MasterSettlementV2DeductionLineItem(
    int DeductionConceptId,
    string ConceptName,
    decimal Amount,
    string? Currency = "MXN"
);

public record CalculateMasterSettlementV2LegacyRequest(
    int CompanyId,
    int Operator1Id,
    int? Operator2Id,
    int TractorId,
    DateTime? ReceiptDate,
    DateTime? ReceiptStartDate,
    DateTime? ReceiptEndDate,
    decimal OdometerStart,
    decimal OdometerEnd,
    int? PeriodId,
    string? Bitacoras,
    decimal TripSalary1,
    decimal OtherIncome1,
    decimal Advances1,
    decimal Gastos1,
    decimal Deductions1,
    decimal? TripSalary2 = 0m,
    decimal? OtherIncome2 = 0m,
    decimal? Advances2 = 0m,
    decimal? Gastos2 = 0m,
    decimal? Deductions2 = 0m,
    List<MasterSettlementV2DeductionLineItem>? DeductionsList = null
);

public record SaveMasterSettlementV2LegacyRequest(
    int CompanyId,
    int Operator1Id,
    int? Operator2Id,
    int TractorId,
    DateTime? ReceiptDate,
    DateTime? ReceiptStartDate,
    DateTime? ReceiptEndDate,
    decimal OdometerStart,
    decimal OdometerEnd,
    int? PeriodId,
    string? Bitacoras,
    decimal TripSalary1,
    decimal OtherIncome1,
    decimal Advances1,
    decimal Gastos1,
    decimal Deductions1,
    decimal? TripSalary2 = 0m,
    decimal? OtherIncome2 = 0m,
    decimal? Advances2 = 0m,
    decimal? Gastos2 = 0m,
    decimal? Deductions2 = 0m,
    string? Observations = null,
    string? User = null,
    List<MasterSettlementV2DeductionLineItem>? DeductionsList = null
);

public record MasterSettlementV2LegacyResponse(
    int Id,
    string SettlementFolio,
    string SettlementToken,
    int Operator1Id,
    int? Operator2Id,
    int CalculatedDays,
    decimal NetTotal1,
    decimal NetFiscal1,
    decimal NetNoFiscal1,
    decimal NetTotal2,
    string Message
);

public record PartnerSettlementExpenseConceptDto(
    int Id,
    int CompanyId,
    string ConceptName,
    bool IsPerception,
    bool IsDeduction,
    bool IsActive
);

public record SavePartnerSettlementExpenseConceptRequest(
    int? Id,
    string ConceptName,
    bool IsPerception,
    bool IsDeduction,
    bool? IsActive = true
);

public record MassSettlementPendingTripsFilter(
    int? OperatorId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int? BusinessUnitId = null,
    string? OrderBy = null,
    bool LiquidacionNegativa = false
);

public record MassSettlementPendingTripDto(
    int TripAssignmentId,
    string TripFolio,
    int OperatorId,
    string OperatorName,
    int TractorId,
    string TractorEconomicNumber,
    DateTime TripDateUtc,
    decimal FreightAmount,
    decimal AdvancesAmount,
    decimal FuelAmount,
    decimal EstimatedNetPay,
    bool IsNegative
);

public record ProcessMassSettlementTripRequest(
    int TripAssignmentId,
    int OperatorId,
    string? User = null,
    string? Notes = null
);

public record MassSettlementOperationResponse(
    bool Success,
    int TripAssignmentId,
    int OperatorId,
    string Action,
    string? SettlementFolio,
    string Message
);

public record PieceworkSettlementCalculationRequest(
    int CompanyId,
    int OperatorId,
    decimal MetricValue,
    string MetricType,
    decimal RatePerUnit,
    decimal MinimumGuaranteedSalary,
    decimal AdditionalBonuses,
    decimal Deductions
);

public record PieceworkSettlementCalculationResponse(
    int OperatorId,
    decimal CalculatedSalary,
    decimal MinimumGuaranteedSalary,
    decimal EffectiveSalary,
    decimal GrossPay,
    decimal NetPay,
    string FormulaApplied
);

public record SettlementCompanyPeriodDto(
    int Id,
    int CompanyId,
    int PeriodTypeId,
    string PeriodTypeName,
    int FiscalYear,
    int Month,
    int PeriodNumber,
    DateTime StartDate,
    DateTime EndDate,
    int IsMonthStart,
    int IsMonthEnd,
    int? PaymentPeriodicitySatId,
    string? PaymentPeriodicity,
    string Status,
    bool HasActiveReceipts
);

public record SaveSettlementCompanyPeriodRequest(
    int? Id,
    int PeriodTypeId,
    string? PeriodTypeName,
    int FiscalYear,
    int Month,
    int PeriodNumber,
    DateTime StartDate,
    DateTime EndDate,
    int IsMonthStart,
    int IsMonthEnd,
    int? PaymentPeriodicitySatId,
    string? PaymentPeriodicity
);
