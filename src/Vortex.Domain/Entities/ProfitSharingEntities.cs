using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("ProfitSharingReceipts", Schema = "Payroll")]
public class ProfitSharingReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public string Series { get; set; } = "PTU";
    public int Folio { get; set; }
    public string FolioNumber => $"{Series}-{FiscalYear}-{Folio:D6}";

    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public bool IsActiveEmployee { get; set; } = true;

    public decimal DailyWage { get; set; }
    public decimal MonthlyWage { get; set; }
    public decimal DaysWorkedInYear { get; set; }
    public decimal SalariesEarnedInYear { get; set; }

    public decimal PtuByDaysFactor { get; set; }
    public decimal PtuBySalariesFactor { get; set; }
    public decimal PtuAmountByDays { get; set; }
    public decimal PtuAmountBySalaries { get; set; }
    public decimal RawPtuAmount => PtuAmountByDays + PtuAmountBySalaries;

    public decimal ThreeMonthsSalaryCap { get; set; }
    public decimal ThreeYearsAveragePtuCap { get; set; }
    public decimal AppliedPtuCap { get; set; }
    public bool WasCapApplied { get; set; }
    public decimal GrossPtuPayable { get; set; }

    public decimal UmaValueApplied { get; set; }
    public decimal ExemptAmount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal WithheldIncomeTax { get; set; } 
    public decimal OtherDeductions { get; set; }

    public decimal NetPtuToPay { get; set; }
    public decimal FiscalPaymentAmount { get; set; }
    public decimal NonFiscalPaymentAmount { get; set; }

    public string Status { get; set; } = "CALCULATED"; 
    public string SubStatus { get; set; } = "PENDIENTE_AUTORIZACION";

    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizationTokenHmac { get; set; }

    public string? BankLayoutFolio { get; set; }
    public DateTime? DispersedAtUtc { get; set; }
    public string? BankDispersalReference { get; set; }
    public string? BankAccountMasked { get; set; }

    public string? MarbeteFolio { get; set; }
    public DateTime? MarbeteSignedAtUtc { get; set; }
    public bool HasSignedPhysicalReceipt { get; set; }

    public bool RequiresFiscalStamp { get; set; } = true;
    public string? FiscalUuid { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public string? SatCertificateNumber { get; set; }
    public string? SatSign { get; set; }
    public string? SatStatus { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<ProfitSharingReceiptItem> Items { get; set; } = new List<ProfitSharingReceiptItem>();
}

[Table("ProfitSharingReceiptItems", Schema = "Payroll")]
public class ProfitSharingReceiptItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int ReceiptId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptDescription { get; set; } = string.Empty;
    public string ItemType { get; set; } = "PERCEPTION"; 
    public decimal Amount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal ExemptAmount { get; set; }
    public string SatConceptCode { get; set; } = string.Empty;
    public bool IsManualAdjustment { get; set; }
    public string? AdjustmentReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ProfitSharingReceipt? Receipt { get; set; }
}

[Table("ProfitSharingMarbetes", Schema = "Payroll")]
public class ProfitSharingMarbeteRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public string MarbeteFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public decimal AmountPaid { get; set; }
    public string PaymentMethod { get; set; } = "TRANSFER_SPEI"; 
    public string PhysicalReceiptBatchCode { get; set; } = string.Empty;
    public string BoxArchiveLocation { get; set; } = string.Empty;
    public bool IsSigned { get; set; }
    public DateTime? SignedAtUtc { get; set; }
    public string? SignedByWitness { get; set; }
    public string? DigitalFingerprintSha256 { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("PayrollProvisions", Schema = "Payroll")]
public class PayrollProvision : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ProvisionCode { get; set; } = string.Empty;
    public string ProvisionName { get; set; } = string.Empty; 
    public string Category { get; set; } = "LABOR_LIABILITY";
    public string CalculationFormula { get; set; } = string.Empty;
    public decimal PercentageRate { get; set; }
    public decimal FixedMonthlyAmount { get; set; }
    public string PaymentPeriodicity { get; set; } = "MONTHLY"; 
    public bool IsActive { get; set; } = true;
    public string DebitAccountingAccount { get; set; } = string.Empty;
    public string CreditAccountingAccount { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("PayrollProvisionEntries", Schema = "Payroll")]
public class PayrollProvisionEntry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int Month { get; set; }
    public string EntryFolio { get; set; } = string.Empty;
    public int ProvisionId { get; set; }
    public string ProvisionCode { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public decimal BasePayrollAmount { get; set; }
    public decimal ProvisionRateApplied { get; set; }
    public decimal ProvisionAmountCalculated { get; set; }
    public decimal AccumulatedYearToDateAmount { get; set; }
    public string Status { get; set; } = "DRAFT"; 
    public int? AccountingVoucherId { get; set; }
    public string? PostedBy { get; set; }
    public DateTime? PostedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("PayrollEmployerLiabilities", Schema = "Payroll")]
public class PayrollEmployerLiability : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string LiabilityCode { get; set; } = string.Empty; 
    public string ConceptName { get; set; } = string.Empty;
    public string LiabilityType { get; set; } = "SOCIAL_SECURITY"; 
    public decimal RatePercentage { get; set; }
    public bool IsFiscal { get; set; } = true;
    public string DebitAccount { get; set; } = string.Empty;
    public string CreditAccount { get; set; } = string.Empty;
    public string SatCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("PayrollProvisionAccountMappings", Schema = "Payroll")]
public class PayrollProvisionAccountMapping : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ProvisionOrLiabilityCode { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public string ExpenseAccountCode { get; set; } = string.Empty; 
    public string LiabilityAccountCode { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public bool IncludeInAutomaticJournalEntry { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
