using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record OperatorSchoolPeriodDto(
    int Id,
    int CompanyId,
    string PeriodFolio,
    string PeriodName,
    int PeriodNumber,
    int FiscalYear,
    DateTime StartDate,
    DateTime EndDate,
    string Status,
    decimal TotalDisbursedPerceptions,
    decimal TotalDisbursedDeductions,
    decimal TotalNetDisbursed,
    int TotalCadetsEnrolled,
    string? AuthorizationToken
);

public record CreateOperatorSchoolPeriodRequest(
    int FiscalYear,
    int PeriodNumber,
    string PeriodName,
    DateTime StartDate,
    DateTime EndDate
);

public record OperatorSchoolTariffDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    string TariffCode,
    string ProgramLevel,
    decimal DailyStipendAmount,
    decimal GuaranteedMinimumDailyWage,
    decimal DailyImssWithholding,
    decimal DailyUnionFeeWithholding,
    decimal DailyIsrBaseSalary,
    decimal IsrWithholdingPercentage,
    decimal MealAllowanceDaily,
    bool RequiresSimulatorApproval,
    bool IsActive
);

public record UpsertOperatorSchoolTariffRequest(
    int FiscalYear,
    string TariffCode,
    string ProgramLevel,
    decimal DailyStipendAmount,
    decimal GuaranteedMinimumDailyWage,
    decimal DailyImssWithholding,
    decimal DailyUnionFeeWithholding,
    decimal DailyIsrBaseSalary,
    decimal IsrWithholdingPercentage,
    decimal MealAllowanceDaily,
    bool RequiresSimulatorApproval,
    bool IsActive
);

public record OperatorSchoolReceiptDto(
    int Id,
    int CompanyId,
    int PeriodId,
    int OperatorId,
    string OperatorName,
    string OperatorEmployeeNumber,
    DateTime ReceiptDate,
    decimal DaysAttended,
    decimal DaysAbsentUnjustified,
    decimal DaysSuspended,
    decimal DaysMedicalLeave,
    decimal DailyRate,
    decimal GrossPerceptions,
    decimal TotalDeductions,
    decimal NetPayment,
    decimal SimulatorEvaluationScore,
    bool MeetsAttendanceIncentive,
    decimal AttendanceBonus,
    string Status,
    string? BankDepositReference,
    string? BankClabe,
    string? AuthorizationToken,
    DateTime? AuthorizedAtUtc,
    string? AuthorizedBy
);

public record CalculateCadetPayrollRequest(
    int PeriodId,
    int OperatorId,
    string OperatorName,
    string OperatorEmployeeNumber,
    decimal DaysAttended,
    decimal DaysAbsentUnjustified,
    decimal DaysSuspended,
    decimal DaysMedicalLeave,
    decimal SimulatorEvaluationScore,
    string? BankClabe
);

public record CargoLashingPeriodDto(
    int Id,
    int CompanyId,
    string PeriodFolio,
    string PeriodName,
    int PeriodNumber,
    int FiscalYear,
    DateTime StartDate,
    DateTime EndDate,
    string Status,
    decimal TotalDisbursedPerceptions,
    decimal TotalDisbursedDeductions,
    decimal TotalNetDisbursed,
    int TotalWorkersCount,
    string? AuthorizationToken
);

public record CreateCargoLashingPeriodRequest(
    int FiscalYear,
    int PeriodNumber,
    string PeriodName,
    DateTime StartDate,
    DateTime EndDate
);

public record CargoLashingTariffDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    string TariffCode,
    string PlatformType,
    decimal DayShiftRate,
    decimal NightShiftRate,
    decimal DinnerAllowanceRate,
    decimal HolidayShiftRate,
    decimal OutOfTownDayRate,
    decimal OutOfTownNightRate,
    decimal OutOfTownHolidayRate,
    decimal HazmatRiskSurchargeRate,
    decimal MinimumDailyGuaranteedWage,
    decimal MinimumWeeklyGuaranteedWage,
    decimal UnionFeePercentage,
    bool IsActive
);

public record UpsertCargoLashingTariffRequest(
    int FiscalYear,
    string TariffCode,
    string PlatformType,
    decimal DayShiftRate,
    decimal NightShiftRate,
    decimal DinnerAllowanceRate,
    decimal HolidayShiftRate,
    decimal OutOfTownDayRate,
    decimal OutOfTownNightRate,
    decimal OutOfTownHolidayRate,
    decimal HazmatRiskSurchargeRate,
    decimal MinimumDailyGuaranteedWage,
    decimal MinimumWeeklyGuaranteedWage,
    decimal UnionFeePercentage,
    bool IsActive
);

public record CargoLashingReceiptDto(
    int Id,
    int CompanyId,
    int PeriodId,
    int WorkerId,
    string WorkerName,
    string EmployeeNumber,
    DateTime ReceiptDate,
    int DayShiftsCompleted,
    int NightShiftsCompleted,
    int HolidayShiftsCompleted,
    int HazmatLashingsCompleted,
    decimal GrossPerceptions,
    decimal GuaranteedMinimumAdjustment,
    decimal TotalDeductions,
    decimal NetPayment,
    string Status,
    string? BankDepositReference,
    string? BankClabe,
    string? AuthorizationToken,
    DateTime? AuthorizedAtUtc,
    string? AuthorizedBy
);

public record CalculateCargoLashingPayrollRequest(
    int PeriodId,
    int WorkerId,
    string WorkerName,
    string EmployeeNumber,
    int DayShiftsCompleted,
    int NightShiftsCompleted,
    int HolidayShiftsCompleted,
    int HazmatLashingsCompleted,
    string? BankClabe
);

public record SpecializedBonusRuleDto(
    int Id,
    int CompanyId,
    string BonusCode,
    string BonusName,
    string PositionCategory,
    string CalculationMetric,
    decimal TargetThreshold,
    decimal BaseBonusAmount,
    decimal OverachievementBonusAmount,
    bool IsTaxable,
    bool IsActive
);

public record UpsertProductivityBonusRequest(
    string BonusCode,
    string BonusName,
    string PositionCategory,
    string CalculationMetric,
    decimal TargetThreshold,
    decimal BaseBonusAmount,
    decimal OverachievementBonusAmount,
    bool IsTaxable,
    bool IsActive
);

public record CorporateBenefitPackageDto(
    int Id,
    int CompanyId,
    string PackageCode,
    string PackageName,
    string ApplicableCategory,
    decimal GroceryVoucherMonthlyAmount,
    decimal SavingsFundEmployerMatchPercentage,
    decimal LifeInsuranceCoverageAmount,
    decimal TransportationStipendDailyAmount,
    decimal MajorMedicalInsuranceCoverage,
    bool IsActive
);

public record UpsertBenefitPackageRequest(
    string PackageCode,
    string PackageName,
    string ApplicableCategory,
    decimal GroceryVoucherMonthlyAmount,
    decimal SavingsFundEmployerMatchPercentage,
    decimal LifeInsuranceCoverageAmount,
    decimal TransportationStipendDailyAmount,
    decimal MajorMedicalInsuranceCoverage,
    bool IsActive
);

public record FleetGroupDeductionDto(
    int Id,
    int CompanyId,
    string DeductionCode,
    string DeductionName,
    string TargetGroup,
    string DeductionType,
    decimal AmountOrPercentage,
    string Frequency,
    string SatDeductionKey,
    string AccountingAccountCode,
    bool RequiresSoxTokenToModify,
    bool IsActive
);

public record UpsertFleetGroupDeductionRequest(
    string DeductionCode,
    string DeductionName,
    string TargetGroup,
    string DeductionType,
    decimal AmountOrPercentage,
    string Frequency,
    string SatDeductionKey,
    string AccountingAccountCode,
    bool RequiresSoxTokenToModify,
    bool IsActive,
    string? SoxSecurityToken
);

public record ExtraordinaryReceiptDto(
    int Id,
    int CompanyId,
    string ReceiptFolio,
    int EmployeeId,
    string EmployeeName,
    string EmployeeNumber,
    string ReceiptType,
    int? LinkedTripLiquidationId,
    int? LinkedLogbookId,
    DateTime IssueDate,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetAmount,
    string ReasonDescription,
    string Status,
    string? CfdiUuid,
    string? AuthorizationToken,
    DateTime? AuthorizedAtUtc,
    string? AuthorizedBy
);

public record CreateExtraordinaryReceiptRequest(
    int EmployeeId,
    string EmployeeName,
    string EmployeeNumber,
    string ReceiptType,
    int? LinkedTripLiquidationId,
    int? LinkedLogbookId,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    string ReasonDescription,
    string? SoxSecurityToken
);

public record AuthorizeBatchRequest(
    int PeriodId,
    string? SoxSecurityToken
);

public record SpecializedOperationsKpiSummaryDto(
    int ActiveCadetsCount,
    decimal CadetsDisbursedAmountMonth,
    int ActiveLashersCount,
    decimal LashingsDisbursedAmountMonth,
    int ActiveBonusRulesCount,
    int ActiveFleetDeductionsCount,
    int PendingExtraordinaryReceiptsCount,
    decimal TotalExtraordinaryDisbursedMonth
);

public record UnionDeathBenefitSupportDto(
    int Id,
    int CompanyId,
    int OperatorId,
    string OperatorName,
    string SupportType,
    string BeneficiaryName,
    decimal TotalAmount,
    decimal AmountPerOperator,
    int ActiveContributingOperatorsCount,
    decimal InstallmentDays,
    DateTime EffectiveDate,
    bool IsDeductionSuspended,
    string? SuspendedBy,
    DateTime? SuspendedAtUtc,
    string Status
);

public record CreateUnionSupportRequest(
    int OperatorId,
    string OperatorName,
    string SupportType,
    string BeneficiaryName,
    decimal TotalAmount,
    decimal AmountPerOperator,
    int ActiveContributingOperatorsCount,
    decimal InstallmentDays,
    DateTime? EffectiveDate
);
