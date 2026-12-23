using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.PayrollCompensation.DTOs;

public record PayrollCompensationKpiSummaryDto(
    decimal TotalBonusProjected,
    decimal TotalBonusStampedPercentage,
    int TotalSeveranceSettlementsCount,
    decimal TotalActiveDeductionsBalance,
    decimal AverageSeniorityYears
);

public record AnnualBonusBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    int FiscalYear,
    string CalculationType,
    DateTime CutoffDate,
    int TotalEmployees,
    decimal TotalGrossAmount,
    decimal TotalExemptAmount,
    decimal TotalTaxableAmount,
    decimal TotalIsrWithheld,
    decimal TotalNetAmount,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? CfdiTimbreUuid,
    DateTime? StampedAtUtc,
    string? ProvisionAccountingVoucher,
    string? Notes,
    DateTime CreatedAtUtc
);

public record AnnualBonusEmployeeReceiptDto(
    int Id,
    int CompanyId,
    int BatchId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Rfc,
    string Curp,
    decimal SeniorityYears,
    int DaysWorkedInYear,
    int DaysAbsenceUnexcused,
    decimal EligibleDays,
    decimal DailyBaseSalary,
    decimal IntegratedDailySalary,
    int ContractBonusDays,
    decimal GrossBonusAmount,
    decimal ExemptBonusAmount,
    decimal TaxableBonusAmount,
    decimal CalculatedIsr,
    decimal AdjustmentAmount,
    string? AdjustmentReason,
    decimal NetBonusAmount,
    string Status,
    string? CfdiReceiptUuid
);

public record CalculateBonusBatchRequest(
    int FiscalYear,
    BonusCalculationType CalculationType,
    DateTime CutoffDate,
    string? Notes
);

public record AdjustBonusReceiptRequest(
    int ReceiptId,
    decimal AdjustmentAmount,
    string AdjustmentReason
);

public record EmploymentSeveranceSettlementDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    string JobTitle,
    DateTime HireDate,
    DateTime TerminationDate,
    string Reason,
    decimal BaseDailySalary,
    decimal IntegratedDailySalary,
    decimal SeniorityYears,
    int SeniorityDays,
    decimal ProportionalBonusAmount,
    decimal ProportionalVacationAmount,
    decimal ProportionalVacationPremiumAmount,
    decimal ConstitutionalIndemnityAmount,
    decimal SeniorityPremiumAmount,
    decimal TwentyDaysPerYearAmount,
    decimal OtherPerceptionsAmount,
    decimal TotalGrossAmount,
    decimal TaxableAmount,
    decimal ExemptAmount,
    decimal IsrSettlementWithheld,
    decimal LoansOrDamagesDeduction,
    decimal TotalDeductionsAmount,
    decimal NetPayableAmount,
    DateTime? PaymentDate,
    string? BankDispersalReference,
    string Status,
    string? LegalRatificationAuthority,
    string? RatificationActNumber,
    bool HasRatificationAct,
    string? Notes
);

public record CalculateSeveranceRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    string JobTitle,
    DateTime HireDate,
    DateTime TerminationDate,
    TerminationReason Reason,
    decimal BaseDailySalary,
    decimal IntegratedDailySalary,
    decimal LoansOrDamagesDeduction,
    string? Notes
);

public record ApproveSeveranceRequest(
    int SettlementId,
    string ApprovedBy,
    string? LegalAuthority,
    string? RatificationActNumber
);

public record DisperseSeveranceRequest(
    int SettlementId,
    string BankDispersalReference
);

public record PayrollScheduledDeductionDto(
    int Id,
    int CompanyId,
    string DeductionCode,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string DeductionType,
    string Description,
    decimal TotalDebtAmount,
    decimal BalanceRemaining,
    decimal ScheduledPeriodAmount,
    string Frequency,
    int TotalPeriods,
    int PeriodsPaid,
    bool IsActive,
    int PriorityOrder,
    DateTime StartDate,
    DateTime? EndDate
);

public record UpdateDeductionBalanceRequest(
    int DeductionId,
    decimal NewBalance,
    decimal ScheduledPeriodAmount
);

public record ChildSupportAlimonyRetentionDto(
    int Id,
    int CompanyId,
    string RetentionFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string JudicialCourtNumber,
    string CourtCaseNumber,
    string BeneficiaryName,
    string? BeneficiaryRfc,
    string BeneficiaryBankName,
    string BeneficiaryClabe,
    string RetentionType,
    decimal PercentageOrAmount,
    bool DeductFromAnnualBonus,
    bool DeductFromSeverance,
    bool IsActive
);

public record CreateAlimonyRetentionRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string JudicialCourtNumber,
    string CourtCaseNumber,
    string BeneficiaryName,
    string? BeneficiaryRfc,
    string BeneficiaryBankName,
    string BeneficiaryClabe,
    AlimonyRetentionType RetentionType,
    decimal PercentageOrAmount,
    bool DeductFromAnnualBonus,
    bool DeductFromSeverance
);

public record FonacotRetentionCreditDto(
    int Id,
    int CompanyId,
    string LayoutBatchNumber,
    string CreditNumber,
    string FonacotWorkerId,
    string Rfc,
    string EmployeeName,
    int? EmployeeId,
    decimal MonthlyRetentionFee,
    decimal RealWithheldFee,
    int TermMonths,
    int InstallmentsPaid,
    decimal TotalDebt,
    decimal TotalPaid,
    string Status
);

public record FonacotLayoutItemDto(
    string CreditNumber,
    string FonacotWorkerId,
    string Rfc,
    string EmployeeName,
    int? EmployeeId,
    decimal MonthlyRetentionFee,
    int TermMonths,
    int InstallmentsPaid,
    decimal TotalDebt
);

public record ImportFonacotLayoutRequest(
    string LayoutBatchNumber,
    List<FonacotLayoutItemDto> Items
);

public record SeniorityBenefitMatrixDto(
    int Id,
    int CompanyId,
    int SeniorityYears,
    int VacationDays,
    decimal VacationPremiumPercentage,
    int BonusDays,
    decimal IntegrationFactor,
    DateTime EffectiveDateFrom,
    DateTime? EffectiveDateTo,
    bool IsProgressive
);
