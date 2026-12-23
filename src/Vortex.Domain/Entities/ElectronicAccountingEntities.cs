namespace Vortex.Domain.Entities;

public class AccountingAccount
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? ParentAccountId { get; set; }
    public string AccountNumber { get; set; } = string.Empty; 
    public string AccountName { get; set; } = string.Empty;
    public string AccountType { get; set; } = "ACTIVO"; 
    public string AccountSubtype { get; set; } = "CIRCULANTE"; 
    public int Level { get; set; } = 1; 
    public string Nature { get; set; } = "DEUDORA"; 
    public bool IsAffectable { get; set; } = true;
    public string Status { get; set; } = "ACTIVA"; 
    public int? SatGroupingCodeId { get; set; }
    public string SatGroupingCode { get; set; } = string.Empty; 
    public string Currency { get; set; } = "MXN"; 
    public decimal CurrentBalance { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public AccountingAccount? ParentAccount { get; set; }
    public ICollection<AccountingAccount> SubAccounts { get; set; } = new List<AccountingAccount>();
}

public class SatGroupingCodeEntity
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string AccountType { get; set; } = "ACTIVO";
    public string AccountSubtype { get; set; } = "CIRCULANTE";
    public int Level { get; set; } = 1;
    public bool IsMajorAccount { get; set; }
    public string Status { get; set; } = "ACTIVO";
}

public class AccountingPeriod
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; } 
    public int PeriodNumber { get; set; } 
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public string Status { get; set; } = "ABIERTO"; 
    public int JournalVoucherCount { get; set; }
    public int IncomeVoucherCount { get; set; }
    public int ExpenseVoucherCount { get; set; }
    public int ClosingVoucherCount { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    public string? ClosedBy { get; set; }
    public DateTime? ReopenedAtUtc { get; set; }
    public string? ReopenedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
}

public class JournalVoucher
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public string VoucherType { get; set; } = "DIARIO"; 
    public string Series { get; set; } = "PLZ";
    public int Folio { get; set; }
    public string Concept { get; set; } = string.Empty;
    public DateTime VoucherDateUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalDebits { get; set; } 
    public decimal TotalCredits { get; set; } 
    public bool IsBalanced { get; set; } 
    public string Status { get; set; } = "BORRADOR"; 
    public string? Beneficiary { get; set; }
    public string? BeneficiaryType { get; set; } 
    public Guid VoucherGuid { get; set; } = Guid.NewGuid();
    public string SourceModule { get; set; } = "MANUAL"; 
    public string? CancelReason { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancelledBy { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<JournalVoucherItem> Items { get; set; } = new List<JournalVoucherItem>();
}

public class JournalVoucherItem
{
    public int Id { get; set; }
    public int JournalVoucherId { get; set; }
    public int LineNumber { get; set; } 
    public int AccountId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string MovementType { get; set; } = "CARGO"; 
    public decimal DebitAmount { get; set; } 
    public decimal CreditAmount { get; set; } 
    public string Concept { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public string? FiscalUuid { get; set; } 
    public string? CostCenter { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public JournalVoucher? JournalVoucher { get; set; }
}

public class TrialBalanceEntry
{
    public int AccountId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string SatGroupingCode { get; set; } = string.Empty;
    public int Level { get; set; }
    public string Nature { get; set; } = "DEUDORA";
    public decimal InitialBalance { get; set; }
    public decimal TotalDebits { get; set; }
    public decimal TotalCredits { get; set; }
    public decimal FinalBalance { get; set; }
}

public class ElectronicAccountingXmlBatch
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public string XmlType { get; set; } = "BALANZA_COMPROBACION"; 
    public string Rfc { get; set; } = string.Empty;
    public string Version { get; set; } = "1.3";
    public string GeneratedXmlContent { get; set; } = string.Empty;
    public int TotalAccountsOrVouchers { get; set; }
    public decimal TotalDebits { get; set; }
    public decimal TotalCredits { get; set; }
    public string Status { get; set; } = "GENERADO"; 
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
    public string GeneratedBy { get; set; } = "SYSTEM";
}
