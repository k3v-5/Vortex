using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("PayrollConceptLayoutBatches", Schema = "PayrollIncidents")]
public class PayrollConceptLayoutBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    [Required]
    [MaxLength(40)]
    public string BatchFolio { get; set; } = string.Empty;

    public int PayrollPeriodId { get; set; }

    [Required]
    [MaxLength(40)]
    public string PeriodCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string FileName { get; set; } = string.Empty;

    [MaxLength(40)]
    public string LayoutType { get; set; } = "Ordinario"; 

    public int TotalRows { get; set; } = 0;

    public int ValidRows { get; set; } = 0;

    public int ErrorRows { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmountPerceptions { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmountDeductions { get; set; } = 0;

    [MaxLength(20)]
    public string Status { get; set; } = "Validated"; 

    [MaxLength(500)]
    public string? ValidationNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("PayrollConceptLayoutItems", Schema = "PayrollIncidents")]
public class PayrollConceptLayoutItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    public int BatchId { get; set; }

    public int RowNumber { get; set; }

    [Required]
    [MaxLength(30)]
    public string EmployeeCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string EmployeeFullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string ConceptCode { get; set; } = string.Empty;

    [MaxLength(80)]
    public string ConceptName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string ConceptType { get; set; } = "Percepcion"; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal HoursOrDays { get; set; } = 0;

    [MaxLength(100)]
    public string? Reference { get; set; }

    public bool IsValid { get; set; } = true;

    [MaxLength(300)]
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("NonFiscalPayrollTreasuryDisbursements", Schema = "PayrollIncidents")]
public class NonFiscalPayrollTreasuryDisbursement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    [Required]
    [MaxLength(40)]
    public string Folio { get; set; } = string.Empty;

    public int PayrollPeriodId { get; set; }

    [Required]
    [MaxLength(40)]
    public string PeriodCode { get; set; } = string.Empty;

    public DateTime DisbursementDate { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public int? BankAccountId { get; set; }

    [MaxLength(50)]
    public string BankAccountNumber { get; set; } = "0102030405";

    [MaxLength(30)]
    public string PaymentMethod { get; set; } = "InternalTransfer"; 

    [MaxLength(20)]
    public string DisbursementStatus { get; set; } = "Programmed"; 

    [MaxLength(100)]
    public string DisbursedBy { get; set; } = "Tesoreria";

    public DateTime? DisbursedAtUtc { get; set; }

    [MaxLength(500)]
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("NonFiscalPayrollAccountsPayable", Schema = "PayrollIncidents")]
public class NonFiscalPayrollAccountPayable : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    [Required]
    [MaxLength(40)]
    public string Folio { get; set; } = string.Empty;

    public int PayrollPeriodId { get; set; }

    [MaxLength(40)]
    public string PeriodCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string BeneficiaryName { get; set; } = string.Empty;

    public int AccountingAccountId { get; set; }

    [Required]
    [MaxLength(50)]
    public string AccountingAccountCode { get; set; } = "210-01-001";

    [Required]
    [MaxLength(200)]
    public string Concept { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(7);

    [MaxLength(20)]
    public string Status { get; set; } = "Pending"; 

    [MaxLength(64)]
    public string? HmacSignature { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("PayrollIncidentsAuditLogs", Schema = "PayrollIncidents")]
public class PayrollIncidentsAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    [Required]
    [MaxLength(50)]
    public string ActionType { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string EntityName { get; set; } = string.Empty;

    public int EntityId { get; set; }

    public string? OldValuesJson { get; set; }

    public string? NewValuesJson { get; set; }

    [MaxLength(45)]
    public string IpAddress { get; set; } = "127.0.0.1";

    public DateTime AuditTimestampUtc { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(100)]
    public string PerformedBy { get; set; } = "System";

    [MaxLength(64)]
    public string? HmacSignature { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
