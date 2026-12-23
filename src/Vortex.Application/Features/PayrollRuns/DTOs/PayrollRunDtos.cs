using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.PayrollRuns.DTOs;

public record PayrollRunKpiSummary(
    decimal TotalOrdinaryPayrollMonth,
    int TotalActiveEmployeesInRun,
    decimal StampedCfdiPercentage,
    decimal TotalStateTaxAccrued,
    decimal TotalImssVariabilityAdjusted,
    int UnresolvedSuaDifferencesCount,
    decimal CrossBorderDispersalUsd
);

public record PayrollRunHeaderDto(
    int Id,
    int CompanyId,
    string Folio,
    int FiscalYear,
    int PeriodNumber,
    PayrollPeriodType PeriodType,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    DateTime PaymentDate,
    DateTime CutoffDate,
    PayrollRunStatus Status,
    int TotalEmployees,
    decimal TotalGrossSalary,
    decimal TotalTaxablePerceptions,
    decimal TotalExemptPerceptions,
    decimal TotalOtherPayments,
    decimal TotalIsrWithheld,
    decimal TotalImssWorkerWithheld,
    decimal TotalOtherDeductions,
    decimal TotalNetPayable,
    decimal TotalStatePayrollTax,
    bool IsAuthorized,
    DateTime? AuthorizedAtUtc,
    string? AuthorizedBy,
    string? AuthorizationNotes,
    bool IsDispersed,
    DateTime? DispersedAtUtc,
    string? BankingDispersalReference,
    DateTime CreatedAtUtc
);

public record PayrollRunReceiptDto(
    int Id,
    int PayrollRunHeaderId,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Rfc,
    string Curp,
    string Nss,
    string JobPosition,
    string Department,
    int? CostCenterId,
    decimal BaseDailySalary,
    decimal IntegratedDailySalary,
    decimal DaysWorked,
    decimal DaysAbsence,
    decimal DaysIncapacity,
    decimal RegularSalaryAmount,
    decimal OvertimeAmount,
    decimal SundayBonusAmount,
    decimal HolidayBonusAmount,
    decimal ProductivityBonusAmount,
    decimal OtherPerceptionsAmount,
    decimal GrossPerceptionsTotal,
    decimal IsrWithheld,
    decimal ImssWorkerQuota,
    decimal InfonavitAmortization,
    decimal FonacotWithheld,
    decimal AlimonyWithheld,
    decimal ScheduledDeductionsWithheld,
    decimal TotalDeductions,
    decimal EmploymentSubsidy,
    decimal NetPayableAmount,
    PayrollReceiptStatus Status,
    string? CfdiUuid,
    DateTime? StampedAtUtc,
    string? BankName,
    string? BankClabe,
    bool IsDispersed
);

public record PayrollImssVariabilityRecordDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    VariabilityBiMonth BiMonth,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    decimal FixedBaseDailySalary,
    decimal SeniorityFactor,
    decimal FixedSbc,
    decimal VariablePerceptionsTotal,
    int DaysWorkedInBiMonth,
    decimal AverageDailyVariableAmount,
    decimal CalculatedTotalSbc,
    decimal CappedSbcApplied,
    decimal PreviousSbc,
    decimal SbcVarianceDelta,
    bool IsApproved,
    DateTime? ApprovedAtUtc,
    string? ApprovedBy,
    bool IsNotifiedToImssIdse,
    string? IdseFolioLote
);

public record PayrollSuaInfonavitConfrontaDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int MonthNumber,
    string EmployerRegistrationNumber,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    string? InfonavitCreditNumber,
    decimal InternalPayrollAmount,
    decimal SuaEmittedAmount,
    decimal ImssCedulaAmount,
    decimal InfonavitEbaAmount,
    decimal NetDifferenceAmount,
    ConfrontaDifferenceType DifferenceType,
    string ExplanationNotes,
    bool IsResolved,
    DateTime? ResolvedAtUtc,
    string? ResolvedBy
);

public record StatePayrollTaxConfigDto(
    int Id,
    int CompanyId,
    string StateCode,
    string StateName,
    decimal TaxRatePercentage,
    decimal SurchargeOrEcologicalRatePercentage,
    decimal TotalEffectiveRate,
    bool AllowsExemptBonuses,
    string LegalTreasuryKey,
    bool IsActive
);

public record CrossBorderPayrollBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    int FiscalYear,
    int PeriodNumber,
    string Description,
    decimal ExchangeRateUsdMxn,
    int TotalDriversCount,
    decimal TotalGrossUsd,
    decimal TotalGrossMxnEquivalent,
    decimal TotalWithholdingUsd,
    decimal TotalNetPayableUsd,
    CrossBorderPaymentStatus PaymentStatus,
    string? AchPaymentBatchReference,
    DateTime CreatedAtUtc
);

public record OperatorSalaryBandCategoryDto(
    int Id,
    int CompanyId,
    string CategoryCode,
    string CategoryName,
    string OperationType,
    decimal BaseSalaryWeekly,
    decimal GuaranteedDailyRate,
    decimal RatePerKilometer,
    decimal PerformanceFuelBonusTarget,
    decimal FuelBonusAmountPerTarget,
    bool IsActive
);

public record PayrollCostCenterItemDto(
    int Id,
    int CompanyId,
    string CostCenterCode,
    string CostCenterName,
    string DepartmentCode,
    decimal TotalPerceptionsAllocated,
    decimal TotalDeductionsAllocated,
    decimal TotalNetAllocated,
    string AccountingLedgerAccount,
    bool IsActive
);

public record PayrollRunLookupItemDto(
    int Id,
    int CompanyId,
    string LookupType,
    string Code,
    string Name,
    string? Description,
    decimal NumericValue,
    bool IsActive
);

public record CreatePayrollRunRequest(
    int FiscalYear,
    int PeriodNumber,
    PayrollPeriodType PeriodType,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    DateTime PaymentDate,
    DateTime CutoffDate
);

public record CalculatePayrollRunRequest(
    int RunHeaderId,
    string StateCode = "NL",
    decimal UmaValue = 0m
);

public record AuthorizePayrollRunRequest(
    int RunHeaderId,
    string AuthorizedBy,
    string AuthorizationNotes
);

public record DispersePayrollRunRequest(
    int RunHeaderId,
    string BankingDispersalReference
);

public record CalculateVariabilityRequest(
    int FiscalYear,
    VariabilityBiMonth BiMonth,
    decimal UmaDailyValue = 0m
);

public record ImportSuaConfrontaRequest(
    int FiscalYear,
    int MonthNumber,
    string EmployerRegistrationNumber,
    List<SuaConfrontaItemInput> Items
);

public record SuaConfrontaItemInput(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    string? InfonavitCreditNumber,
    decimal InternalPayrollAmount,
    decimal SuaEmittedAmount,
    decimal ImssCedulaAmount,
    decimal InfonavitEbaAmount,
    string ExplanationNotes
);

public record UpsertStateTaxConfigRequest(
    string StateCode,
    string StateName,
    decimal TaxRatePercentage,
    decimal SurchargeOrEcologicalRatePercentage,
    bool AllowsExemptBonuses,
    string LegalTreasuryKey
);

public record GenerateCrossBorderBatchRequest(
    int FiscalYear,
    int PeriodNumber,
    string Description,
    decimal ExchangeRateUsdMxn
);

public record UpsertOperatorSalaryBandRequest(
    string CategoryCode,
    string CategoryName,
    string OperationType,
    decimal BaseSalaryWeekly,
    decimal GuaranteedDailyRate,
    decimal RatePerKilometer,
    decimal PerformanceFuelBonusTarget,
    decimal FuelBonusAmountPerTarget
);


public record OperatorSalaryClassificationTierDto(
    int Id,
    int CompanyId,
    int TabulatorId,
    string TabulatorName,
    string CategoryName,
    DateTime EffectiveFromDate,
    decimal StartKm,
    decimal EndKm,
    decimal OperatorLoadedKmRate,
    decimal OperatorEmptyKmRate,
    decimal HelperLoadedKmRate,
    decimal HelperEmptyKmRate,
    bool IsActive,
    string Message
);

public record CreateOperatorSalaryClassificationTierRequest(
    int TabulatorId,
    string TabulatorName,
    string CategoryName,
    DateTime? EffectiveFromDate,
    string? EffectiveFromDateText,
    decimal StartKm,
    decimal EndKm,
    decimal OperatorLoadedKmRate,
    decimal OperatorEmptyKmRate,
    decimal HelperLoadedKmRate,
    decimal HelperEmptyKmRate,
    string? User
);
