using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PettyCashFund : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string FundCode { get; set; } = string.Empty;
    public string FundName { get; set; } = string.Empty;
    public int CustodianEmployeeId { get; set; }
    public int? ResponsibleBeneficiaryId { get; set; }
    public string CustodianFullName { get; set; } = string.Empty;
    public decimal AssignedLimitAmount { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal PendingReplenishmentAmount { get; set; }
    public string Status { get; set; } = "ACTIVA"; 
    public string GeneralLedgerAccount { get; set; } = "1105-001-001";
    public int? BankAccountId { get; set; }
    public bool IsDebtorAccount { get; set; }
    public string? OperatingYardCode { get; set; }
    public string? Notes { get; set; }

    public ICollection<PettyCashTransaction> Transactions { get; set; } = new List<PettyCashTransaction>();
    public ICollection<PettyCashReplenishment> Replenishments { get; set; } = new List<PettyCashReplenishment>();
    public ICollection<PettyCashAuditCount> AuditCounts { get; set; } = new List<PettyCashAuditCount>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashTransaction : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PettyCashFundId { get; set; }
    public PettyCashFund? PettyCashFund { get; set; }

    public string TransactionFolio { get; set; } = string.Empty;
    public DateTime TransactionDateUtc { get; set; } = DateTime.UtcNow;
    public string TransactionType { get; set; } = "GASTO_COMPROBADO"; 
    public int? ExpenseCategoryId { get; set; }
    public PettyCashExpenseCategory? ExpenseCategory { get; set; }

    public int? BeneficiaryEmployeeId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public string? SupplierRfc { get; set; }
    public string? SupplierName { get; set; }
    public string ConceptDescription { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal RetainedTaxAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = "COMPROBADO"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public string? ProofTicketFolio { get; set; }
    public string? CfdiUuid { get; set; }
    public int? ReplenishmentId { get; set; }
    public PettyCashReplenishment? Replenishment { get; set; }

    public bool RequiresWorkOrder { get; set; }
    public int? WorkOrderId { get; set; }
    public string? UnitEconomicNumber { get; set; }
    public string? Notes { get; set; }

    public ICollection<PettyCashTransactionItem> Items { get; set; } = new List<PettyCashTransactionItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashTransactionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PettyCashTransactionId { get; set; }
    public PettyCashTransaction? PettyCashTransaction { get; set; }

    public int ItemNumber { get; set; }
    public string ConceptDescription { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatAmount { get; set; }
    public decimal RetainedVatAmount { get; set; }
    public decimal RetainedIsrAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string? CfdiUuid { get; set; }
    public string FiscalExpenseAccount { get; set; } = "6100-001-001";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashReplenishment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PettyCashFundId { get; set; }
    public PettyCashFund? PettyCashFund { get; set; }

    public string ReplenishmentFolio { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public string RequestedBy { get; set; } = string.Empty;
    public int TotalExpensesCount { get; set; }
    public decimal TotalReplenishmentAmount { get; set; }
    public string Status { get; set; } = "SOLICITADA"; 

    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public DateTime? DisbursementDateUtc { get; set; }
    public string? BankDisbursementReference { get; set; }
    public string? BankLayoutToken { get; set; }
    public string? AccountingVoucherNumber { get; set; }
    public string? Notes { get; set; }

    public ICollection<PettyCashTransaction> IncludedTransactions { get; set; } = new List<PettyCashTransaction>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashExpenseCategory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string GeneralLedgerAccount { get; set; } = "6100-001-001";
    public bool RequiresCfdiProof { get; set; } = true;
    public bool RequiresManagerAuthorization { get; set; }
    public decimal MaximumAmountAllowed { get; set; } = 2000m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashAuditCount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PettyCashFundId { get; set; }
    public PettyCashFund? PettyCashFund { get; set; }

    public string AuditFolio { get; set; } = string.Empty;
    public DateTime AuditDateUtc { get; set; } = DateTime.UtcNow;
    public string AuditorName { get; set; } = string.Empty;

    public decimal CashCountedAmount { get; set; }
    public decimal PendingVouchersAmount { get; set; }
    public decimal PendingInvoicesAmount { get; set; }
    public decimal TotalPhysicalBalance { get; set; }
    public decimal BookBalance { get; set; }
    public decimal DifferenceAmount { get; set; }

    public string AuditResult { get; set; } = "CUADRADA"; 
    public string? CustodianSignatureToken { get; set; }
    public string? AuditorSignatureToken { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashEvidenceAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PettyCashTransactionId { get; set; }
    public PettyCashTransaction? PettyCashTransaction { get; set; }

    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty; 
    public string FilePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string? DocumentFolio { get; set; }
    public string? SystemComments { get; set; }
    public string? UserComments { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashAuditLog : Entity<int>
{
    public int CompanyId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public string? DetailsJson { get; set; }
    public string SecurityHashHmacSha256 { get; set; } = string.Empty;
}
