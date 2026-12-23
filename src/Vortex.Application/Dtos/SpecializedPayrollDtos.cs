using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record YearEndBonusCalculationDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    string JobPosition,
    DateTime HireDate,
    decimal DailySalary,
    decimal IntegratedSalarySbc,
    int DaysWorkedInYear,
    int StatutoryBonusDays,
    decimal ProportionalBonusDays,
    decimal GrossBonusAmountFiscal,
    decimal ExemptAmountUmas,
    decimal TaxableAmount,
    decimal WithheldIsrAmount,
    decimal NetFiscalBonusPayable,
    decimal NonFiscalBonusAmount,
    decimal TotalNetBonusPayable,
    string PaymentStatus,
    DateTime? DisbursementDateUtc,
    string BankAccountOrClabe,
    string BankName,
    string TreasuryDisbursementFolio,
    string FiscalUuid,
    DateTime? StampedAtUtc,
    string Notes,
    DateTime CreatedAtUtc
);

public record CalculateYearEndBonusRequest(
    int FiscalYear,
    int? EmployeeId,
    int? OverrideStatutoryBonusDays,
    string? Notes
);

public record AdjustYearEndBonusRecordRequest(
    int RecordId,
    int DaysWorkedInYear,
    decimal DailySalary,
    decimal NonFiscalBonusAmount,
    string Reason
);

public record DisburseYearEndBonusBatchRequest(
    int FiscalYear,
    List<int> RecordIds,
    string PaymentMethod,
    string? ApprovalToken
);

public record PtuProfitSharingCalculationDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    int DaysWorkedInFiscalYear,
    decimal AnnualAccruedSalary,
    decimal PtuPortionDaysFactor,
    decimal PtuPortionSalaryFactor,
    decimal RawPtuAmount,
    decimal ThreeMonthsSalaryCap,
    decimal ThreeYearsPtuAverageCap,
    decimal FinalCappedPtuAmount,
    decimal ExemptAmountUmas,
    decimal TaxableAmount,
    decimal WithheldIsrAmount,
    decimal NetPtuPayable,
    string PaymentStatus,
    DateTime? DisbursementDateUtc,
    string BankAccountOrClabe,
    string TreasuryDisbursementFolio,
    string FiscalUuid,
    DateTime? StampedAtUtc,
    string Remarks,
    DateTime CreatedAtUtc
);

public record CalculatePtuBatchRequest(
    int FiscalYear,
    decimal TotalDistributablePtuAmount,
    string? Notes
);

public record AdjustPtuRecordRequest(
    int RecordId,
    int DaysWorkedInFiscalYear,
    decimal AnnualAccruedSalary,
    string Reason
);

public record DisbursePtuBatchRequest(
    int FiscalYear,
    List<int> RecordIds,
    string? ApprovalToken
);

public record EmployeeCourtOrderedAlimonyDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string CourtOrderNumber,
    string FamilyCourtName,
    string BeneficiaryName,
    string DiscountType,
    decimal DiscountPercentage,
    decimal FixedDiscountAmount,
    bool ApplyToOrdinaries,
    bool ApplyToBonusAndPtu,
    bool PayInCash,
    string BeneficiaryBankName,
    string BeneficiaryAccountNumber,
    string BeneficiaryClabe,
    string Status,
    string Observations,
    DateTime CreatedAtUtc
);

public record RegisterCourtOrderedAlimonyRequest(
    int EmployeeId,
    string CourtOrderNumber,
    string FamilyCourtName,
    string BeneficiaryName,
    string DiscountType,
    decimal DiscountPercentage,
    decimal FixedDiscountAmount,
    bool ApplyToOrdinaries,
    bool ApplyToBonusAndPtu,
    bool PayInCash,
    string BeneficiaryBankName,
    string BeneficiaryAccountNumber,
    string BeneficiaryClabe,
    string? Observations,
    string? ApprovalToken
);

public record UpdateCourtOrderedAlimonyStatusRequest(
    int AlimonyId,
    string Status,
    string Reason,
    string? ApprovalToken
);

public record EmployeeFonacotCreditDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string CreditNumber,
    decimal MonthlyRetentionAmount,
    decimal PeriodRetentionAmount,
    decimal TotalCreditAmount,
    decimal OutstandingBalance,
    int TotalTermsMonths,
    int MonthsPaid,
    string Status,
    string Remarks,
    DateTime CreatedAtUtc
);

public record RegisterFonacotCreditRequest(
    int EmployeeId,
    string CreditNumber,
    decimal MonthlyRetentionAmount,
    decimal TotalCreditAmount,
    int TotalTermsMonths,
    string? Remarks
);

public record FonacotLayoutBatchImportDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    int Year,
    int Month,
    int TotalCreditsCount,
    decimal TotalBilledByFonacot,
    decimal TotalWithheldByPayroll,
    decimal DiscrepancyAmount,
    string DiscrepancyStatus,
    string FileName,
    string Status,
    DateTime CreatedAtUtc
);

public record ImportFonacotLayoutBatchRequest(
    int Year,
    int Month,
    string FileName,
    decimal TotalBilledByFonacot,
    int TotalCreditsCount
);

public record PayrollLaborLiabilityProvisionRuleDto(
    int Id,
    int CompanyId,
    string ProvisionCode,
    string Name,
    string Description,
    decimal MonthlyAccrualPercentage,
    int? DebitAccountingAccountId,
    int? CreditAccountingAccountId,
    string AccountingAccountCode,
    string LiabilityAccountCode,
    string DepartmentScope,
    bool AutoGenerateMonthlyLedgerPolicy,
    string Status,
    DateTime CreatedAtUtc
);

public record CreatePayrollProvisionRuleRequest(
    string ProvisionCode,
    string Name,
    string? Description,
    decimal MonthlyAccrualPercentage,
    string? AccountingAccountCode,
    string? LiabilityAccountCode,
    string DepartmentScope,
    bool AutoGenerateMonthlyLedgerPolicy
);

public record StatePayrollTaxRateConfigurationDto(
    int Id,
    int CompanyId,
    string StateCode,
    string StateName,
    decimal TaxRatePercentage,
    bool AppliesToBonuses,
    bool AppliesToOvertime,
    bool AppliesToFoodVouchersExempt,
    decimal MonthlyEstimatedBase,
    decimal MonthlyTaxPayable,
    string Status,
    DateTime CreatedAtUtc
);

public record UpsertStatePayrollTaxRateRequest(
    string StateCode,
    string StateName,
    decimal TaxRatePercentage,
    bool AppliesToBonuses,
    bool AppliesToOvertime,
    bool AppliesToFoodVouchersExempt,
    decimal MonthlyEstimatedBase
);

public record SpecializedPayrollKpiSummaryDto(
    int TotalEmployeesEligibleForBonus,
    decimal TotalGrossBonusFiscalAmount,
    decimal TotalNonFiscalBonusAmount,
    decimal TotalWithheldIsrBonus,
    int TotalEmployeesEligibleForPtu,
    decimal TotalDistributedPtuAmount,
    int ActiveAlimonyOrdersCount,
    decimal MonthlyAlimonyWithholdingTotal,
    int ActiveFonacotCreditsCount,
    decimal MonthlyFonacotWithholdingTotal,
    decimal MonthlyStateTaxTotalPayable,
    decimal MonthlyLaborProvisionReserveTotal
);
