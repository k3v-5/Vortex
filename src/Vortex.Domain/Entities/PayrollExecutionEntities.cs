using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PayrollPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string PeriodType { get; set; } = "SEMANAL"; 
    public int FiscalYear { get; set; } = 2026;
    public int PeriodNumber { get; set; } = 1;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime PaymentDate { get; set; }
    public string Status { get; set; } = "ABIERTO"; 
    public int TotalEmployees { get; set; }
    public decimal TotalGrossPay { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalNetPay { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<PayrollReceipt> Receipts { get; set; } = new List<PayrollReceipt>();
}

public class PayrollReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int PayrollPeriodId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;

    public string Series { get; set; } = "NOM";
    public string Folio { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; } = DateTime.UtcNow;
    public decimal DaysWorked { get; set; } = 7.0m;
    public decimal DailySalary { get; set; }
    public decimal IntegratedDailySalary { get; set; } 

    public decimal TotalPerceptions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPay { get; set; }

    public string Status { get; set; } = "CALCULADO"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? PaymentReference { get; set; }
    public DateTime? PaidAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual PayrollPeriod? PayrollPeriod { get; set; }
    public virtual ICollection<PayrollReceiptItem> Items { get; set; } = new List<PayrollReceiptItem>();
    public virtual PayrollReceiptStamp? Stamp { get; set; }
}

public class PayrollReceiptItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int PayrollReceiptId { get; set; }
    public string ItemType { get; set; } = "PERCEPCION"; 
    public string ConceptCode { get; set; } = string.Empty; 
    public string SatCode { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal TaxedAmount { get; set; } 
    public decimal ExemptAmount { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual PayrollReceipt? PayrollReceipt { get; set; }
}

public class PayrollReceiptStamp : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int PayrollReceiptId { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public DateTime StampedAtUtc { get; set; } = DateTime.UtcNow;
    public string PacRfc { get; set; } = "PAC090219SAT";
    public string EmisorRfc { get; set; } = string.Empty;
    public string ReceptorRfc { get; set; } = string.Empty;
    public string DigitalSealSat { get; set; } = string.Empty;
    public string DigitalSealEmisor { get; set; } = string.Empty;
    public string OriginalChain { get; set; } = string.Empty;
    public string SatCertificateNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "VIGENTE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual PayrollReceipt? PayrollReceipt { get; set; }
}

public class EmployeeLoan : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string LoanType { get; set; } = "PERSONAL"; 
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public decimal PrincipalAmount { get; set; }
    public decimal InterestRate { get; set; } 
    public int TotalInstallments { get; set; } 
    public decimal InstallmentAmount { get; set; } 
    public decimal TotalRepaid { get; set; }
    public decimal RemainingBalance { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
