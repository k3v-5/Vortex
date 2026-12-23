using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum BonusCalculationType
{
    Fiscal = 1,
    ComplementaryNonFiscal = 2
}

public enum AnnualBonusBatchStatus
{
    Draft = 1,
    Calculated = 2,
    Authorized = 3,
    StampedCfdi = 4,
    Dispersed = 5,
    Cancelled = 6
}

public enum BonusEmployeeReceiptStatus
{
    Pending = 1,
    Approved = 2,
    Adjusted = 3,
    Stamped = 4,
    Paid = 5
}

public enum TerminationReason
{
    VoluntaryResignation = 1,
    MutualAgreement = 2,
    JustifiedDismissal = 3,
    UnjustifiedDismissal = 4,
    ContractEnd = 5
}

public enum SettlementStatus
{
    Draft = 1,
    Calculated = 2,
    LegalApproved = 3,
    SignedByWorker = 4,
    Dispersed = 5,
    Cancelled = 6
}

public enum ScheduledDeductionType
{
    Fonacot = 1,
    AlimonyChildSupport = 2,
    AnnualUnionDues = 3,
    EquipmentDamage = 4,
    CompanyLoan = 5,
    UniformsSafetyGear = 6,
    AnnualOperationalRetention = 7
}

public enum AlimonyRetentionType
{
    FixedAmount = 1,
    PercentageOfOrdinarySalary = 2,
    PercentageOfTotalNetIncome = 3,
    PercentageTotalIncludingBonus = 4
}

public enum FonacotCreditStatus
{
    Active = 1,
    Completed = 2,
    Transferred = 3,
    Discrepancy = 4
}

public class AnnualBonusBatch
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public BonusCalculationType CalculationType { get; set; } = BonusCalculationType.Fiscal;
    public DateTime CutoffDate { get; set; }
    public int TotalEmployees { get; set; }
    public decimal TotalGrossAmount { get; set; }
    public decimal TotalExemptAmount { get; set; }
    public decimal TotalTaxableAmount { get; set; }
    public decimal TotalIsrWithheld { get; set; }
    public decimal TotalNetAmount { get; set; }
    public AnnualBonusBatchStatus Status { get; set; } = AnnualBonusBatchStatus.Draft;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? CfdiTimbreUuid { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public string? ProvisionAccountingVoucher { get; set; }
    public string? Notes { get; set; }

    public ICollection<AnnualBonusEmployeeReceipt> Receipts { get; set; } = new List<AnnualBonusEmployeeReceipt>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AnnualBonusEmployeeReceipt
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BatchId { get; set; }
    public AnnualBonusBatch? Batch { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public decimal SeniorityYears { get; set; }
    public int DaysWorkedInYear { get; set; }
    public int DaysAbsenceUnexcused { get; set; }
    public decimal EligibleDays { get; set; }
    public decimal DailyBaseSalary { get; set; }
    public decimal IntegratedDailySalary { get; set; }
    public int ContractBonusDays { get; set; }
    public decimal GrossBonusAmount { get; set; }
    public decimal ExemptBonusAmount { get; set; }
    public decimal TaxableBonusAmount { get; set; }
    public decimal CalculatedIsr { get; set; }
    public decimal AdjustmentAmount { get; set; }
    public string? AdjustmentReason { get; set; }
    public decimal NetBonusAmount { get; set; }
    public BonusEmployeeReceiptStatus Status { get; set; } = BonusEmployeeReceiptStatus.Pending;
    public string? CfdiReceiptUuid { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmploymentSeveranceSettlement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime TerminationDate { get; set; }
    public TerminationReason Reason { get; set; } = TerminationReason.VoluntaryResignation;
    public decimal BaseDailySalary { get; set; }
    public decimal IntegratedDailySalary { get; set; }
    public decimal SeniorityYears { get; set; }
    public int SeniorityDays { get; set; }

    public decimal ProportionalBonusAmount { get; set; }
    public decimal ProportionalVacationAmount { get; set; }
    public decimal ProportionalVacationPremiumAmount { get; set; }
    public decimal ConstitutionalIndemnityAmount { get; set; }
    public decimal SeniorityPremiumAmount { get; set; }
    public decimal TwentyDaysPerYearAmount { get; set; }
    public decimal OtherPerceptionsAmount { get; set; }
    public decimal TotalGrossAmount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal ExemptAmount { get; set; }
    public decimal IsrSettlementWithheld { get; set; }

    public decimal LoansOrDamagesDeduction { get; set; }
    public decimal TotalDeductionsAmount { get; set; }
    public decimal NetPayableAmount { get; set; }

    public DateTime? PaymentDate { get; set; }
    public string? BankDispersalReference { get; set; }
    public SettlementStatus Status { get; set; } = SettlementStatus.Draft;
    public string? LegalRatificationAuthority { get; set; }
    public string? RatificationActNumber { get; set; }
    public bool HasRatificationAct { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollScheduledDeduction
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DeductionCode { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public ScheduledDeductionType DeductionType { get; set; } = ScheduledDeductionType.CompanyLoan;
    public string Description { get; set; } = string.Empty;
    public decimal TotalDebtAmount { get; set; }
    public decimal BalanceRemaining { get; set; }
    public decimal ScheduledPeriodAmount { get; set; }
    public string Frequency { get; set; } = "Biweekly";
    public int TotalPeriods { get; set; }
    public int PeriodsPaid { get; set; }
    public bool IsActive { get; set; } = true;
    public int PriorityOrder { get; set; } = 1;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ChildSupportAlimonyRetention
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RetentionFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string JudicialCourtNumber { get; set; } = string.Empty;
    public string CourtCaseNumber { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string? BeneficiaryRfc { get; set; }
    public string BeneficiaryBankName { get; set; } = string.Empty;
    public string BeneficiaryClabe { get; set; } = string.Empty;
    public AlimonyRetentionType RetentionType { get; set; } = AlimonyRetentionType.PercentageOfTotalNetIncome;
    public decimal PercentageOrAmount { get; set; }
    public bool DeductFromAnnualBonus { get; set; } = true;
    public bool DeductFromSeverance { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollFonacotCredit
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LayoutBatchNumber { get; set; } = string.Empty;
    public string CreditNumber { get; set; } = string.Empty;
    public string FonacotWorkerId { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public int? EmployeeId { get; set; }
    public decimal MonthlyRetentionFee { get; set; }
    public decimal RealWithheldFee { get; set; }
    public int TermMonths { get; set; }
    public int InstallmentsPaid { get; set; }
    public decimal TotalDebt { get; set; }
    public decimal TotalPaid { get; set; }
    public FonacotCreditStatus Status { get; set; } = FonacotCreditStatus.Active;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeniorityBenefitMatrix
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SeniorityYears { get; set; }
    public int VacationDays { get; set; }
    public decimal VacationPremiumPercentage { get; set; }
    public int BonusDays { get; set; }
    public decimal IntegrationFactor { get; set; }
    public DateTime EffectiveDateFrom { get; set; }
    public DateTime? EffectiveDateTo { get; set; }
    public bool IsProgressive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
