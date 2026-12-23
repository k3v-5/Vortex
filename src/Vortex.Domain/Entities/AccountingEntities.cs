using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ChartOfAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty; 
    public string AccountName { get; set; } = string.Empty; 
    public string SatGroupingCode { get; set; } = string.Empty; 
    public int AccountLevel { get; set; } = 1; 
    public string Nature { get; set; } = "DEUDORA"; 
    public string? ParentAccountNumber { get; set; } 
    public bool IsAffectable { get; set; } = true; 
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<AccountingVoucherEntry> VoucherEntries { get; set; } = new List<AccountingVoucherEntry>();
}

public class TrialBalance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; } 
    public string BalanceType { get; set; } = "NORMAL"; 
    public DateTime DeliveryDateUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalInitialDebit { get; set; }
    public decimal TotalInitialCredit { get; set; }
    public decimal TotalPeriodDebit { get; set; }
    public decimal TotalPeriodCredit { get; set; }
    public decimal TotalEndingDebit { get; set; }
    public decimal TotalEndingCredit { get; set; }
    public string Status { get; set; } = "GENERADA"; 
    public string? SatXmlContent { get; set; }
    public string? ValidationRemarks { get; set; }
    public string? GeneratedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<TrialBalanceItem> Items { get; set; } = new List<TrialBalanceItem>();
}

public class TrialBalanceItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TrialBalanceId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string SatGroupingCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal InitialDebit { get; set; }
    public decimal InitialCredit { get; set; }
    public decimal PeriodDebit { get; set; }
    public decimal PeriodCredit { get; set; }
    public decimal EndingDebit { get; set; }
    public decimal EndingCredit { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual TrialBalance? TrialBalance { get; set; }
}

public class AccountingVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public string VoucherType { get; set; } = "DIARIO"; 
    public DateTime AccountingDateUtc { get; set; }
    public string Concept { get; set; } = string.Empty;
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public bool IsBalanced => Math.Abs(TotalDebit - TotalCredit) <= 0.001m;
    public string Status { get; set; } = "REGISTRADA"; 
    public int? AccountingFiscalPeriodId { get; set; }
    public string? ReferenceOrigin { get; set; } 
    public int? ReferenceId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<AccountingVoucherEntry> Entries { get; set; } = new List<AccountingVoucherEntry>();
}

public class AccountingVoucherEntry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AccountingVoucherId { get; set; }
    public int ChartOfAccountId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public int EntryOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual AccountingVoucher? AccountingVoucher { get; set; }
    public virtual ChartOfAccount? ChartOfAccount { get; set; }
    public virtual ICollection<VoucherFiscalSupport> FiscalSupports { get; set; } = new List<VoucherFiscalSupport>();
}

public class VoucherFiscalSupport : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AccountingVoucherEntryId { get; set; }
    public string SupportType { get; set; } = "CFDI_NACIONAL"; 
    public string? Uuid { get; set; } 
    public string? Rfc { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public string? SourceBank { get; set; }
    public string? SourceAccount { get; set; }
    public string? TargetBank { get; set; }
    public string? TargetAccount { get; set; }
    public string? BeneficiaryName { get; set; }
    public DateTime? PaymentDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual AccountingVoucherEntry? AccountingVoucherEntry { get; set; }
}

public class AccountingFiscalPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string PeriodStatus { get; set; } = "ABIERTO"; 
    public DateTime? ClosedAtUtc { get; set; }
    public string? ClosedBy { get; set; }
    public string? ReopenedBy { get; set; }
    public DateTime? ReopenedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
