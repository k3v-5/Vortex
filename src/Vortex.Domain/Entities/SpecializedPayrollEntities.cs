using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class YearEndBonusCalculationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; } 
    public int EmployeeId { get; set; } 
    public string EmployeeNumber { get; set; } = string.Empty; 
    public string EmployeeFullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public decimal DailySalary { get; set; } 
    public decimal IntegratedSalarySbc { get; set; } 
    public int DaysWorkedInYear { get; set; } = 365; 
    public int StatutoryBonusDays { get; set; } = 15; 
    public decimal ProportionalBonusDays { get; set; } 
    public decimal GrossBonusAmountFiscal { get; set; } 
    public decimal ExemptAmountUmas { get; set; } 
    public decimal TaxableAmount { get; set; } 
    public decimal WithheldIsrAmount { get; set; } 
    public decimal NetFiscalBonusPayable { get; set; } 
    public decimal NonFiscalBonusAmount { get; set; } 
    public decimal TotalNetBonusPayable { get; set; } 

    public string PaymentStatus { get; set; } = "PENDIENTE"; 
    public DateTime? DisbursementDateUtc { get; set; }
    public string BankAccountOrClabe { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string TreasuryDisbursementFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty; 
    public DateTime? StampedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PtuProfitSharingCalculationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; } 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int DaysWorkedInFiscalYear { get; set; } 
    public decimal AnnualAccruedSalary { get; set; } 
    public decimal PtuPortionDaysFactor { get; set; } 
    public decimal PtuPortionSalaryFactor { get; set; } 
    public decimal RawPtuAmount { get; set; } 
    public decimal ThreeMonthsSalaryCap { get; set; } 
    public decimal ThreeYearsPtuAverageCap { get; set; } 
    public decimal FinalCappedPtuAmount { get; set; } 
    public decimal ExemptAmountUmas { get; set; } 
    public decimal TaxableAmount { get; set; } 
    public decimal WithheldIsrAmount { get; set; } 
    public decimal NetPtuPayable { get; set; } 

    public string PaymentStatus { get; set; } = "PENDIENTE"; 
    public DateTime? DisbursementDateUtc { get; set; }
    public string BankAccountOrClabe { get; set; } = string.Empty;
    public string TreasuryDisbursementFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public DateTime? StampedAtUtc { get; set; }
    public string Remarks { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeCourtOrderedAlimonyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; } 
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string CourtOrderNumber { get; set; } = string.Empty; 
    public string FamilyCourtName { get; set; } = string.Empty; 
    public string BeneficiaryName { get; set; } = string.Empty; 
    public string DiscountType { get; set; } = "PORCENTAJE"; 
    public decimal DiscountPercentage { get; set; } 
    public decimal FixedDiscountAmount { get; set; } 
    public bool ApplyToOrdinaries { get; set; } = true; 
    public bool ApplyToBonusAndPtu { get; set; } = true; 
    public bool PayInCash { get; set; } 
    public string BeneficiaryBankName { get; set; } = string.Empty; 
    public string BeneficiaryAccountNumber { get; set; } = string.Empty; 
    public string BeneficiaryClabe { get; set; } = string.Empty; 
    public string Status { get; set; } = "ACTIVO"; 
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeFonacotCreditRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string CreditNumber { get; set; } = string.Empty; 
    public decimal MonthlyRetentionAmount { get; set; } 
    public decimal PeriodRetentionAmount { get; set; } 
    public decimal TotalCreditAmount { get; set; } 
    public decimal OutstandingBalance { get; set; } 
    public int TotalTermsMonths { get; set; } 
    public int MonthsPaid { get; set; } 
    public string Status { get; set; } = "VIGENTE"; 
    public string Remarks { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FonacotLayoutBatchImportRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty; 
    public int Year { get; set; }
    public int Month { get; set; }
    public int TotalCreditsCount { get; set; }
    public decimal TotalBilledByFonacot { get; set; }
    public decimal TotalWithheldByPayroll { get; set; }
    public decimal DiscrepancyAmount { get; set; }
    public string DiscrepancyStatus { get; set; } = "CUADRADO"; 
    public string FileName { get; set; } = string.Empty;
    public string Status { get; set; } = "PROCESADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollLaborLiabilityProvisionRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ProvisionCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MonthlyAccrualPercentage { get; set; } 
    public int? DebitAccountingAccountId { get; set; } 
    public int? CreditAccountingAccountId { get; set; } 
    public string AccountingAccountCode { get; set; } = string.Empty; 
    public string LiabilityAccountCode { get; set; } = string.Empty; 
    public string DepartmentScope { get; set; } = "TODOS"; 
    public bool AutoGenerateMonthlyLedgerPolicy { get; set; } = true;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class StatePayrollTaxRateConfiguration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string StateCode { get; set; } = string.Empty; 
    public string StateName { get; set; } = string.Empty; 
    public decimal TaxRatePercentage { get; set; } 
    public bool AppliesToBonuses { get; set; } = true;
    public bool AppliesToOvertime { get; set; } = true;
    public bool AppliesToFoodVouchersExempt { get; set; } = false;
    public decimal MonthlyEstimatedBase { get; set; }
    public decimal MonthlyTaxPayable { get; set; }
    public int? AccountingAccountId { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SpecializedPayrollAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string EventCategory { get; set; } = string.Empty; 
    public string ReferenceFolio { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int AffectedEmployeesCount { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;
    public string CryptographicProof { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
