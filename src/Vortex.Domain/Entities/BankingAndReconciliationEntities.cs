using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BankingInstitution : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BankCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty; 
    public string BusinessName { get; set; } = string.Empty; 
    public string Rfc { get; set; } = string.Empty; 
    public string TaxName { get; set; } = string.Empty;
    public string FiscalCodeXml { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public bool ShowInCatalogList { get; set; } = true;
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CompanyBankAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BankId { get; set; }
    public BankingInstitution? Bank { get; set; }

    public string AccountNumber { get; set; } = string.Empty; 
    public string Clabe { get; set; } = string.Empty; 
    public string Currency { get; set; } = "MXN"; 
    public string Alias { get; set; } = string.Empty; 
    public string AccountType { get; set; } = "CHEQUES"; 
    public string AccountingAccount { get; set; } = string.Empty; 
    public string ComplementaryAccountingAccount { get; set; } = string.Empty; 

    public decimal InitialBalance { get; set; }
    public DateTime? InitialBalanceDate { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal LedgerBalance { get; set; }

    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string AffinityGroup { get; set; } = string.Empty;
    public int CheckFormatId { get; set; }
    public string Status { get; set; } = "ACTIVA"; 

    public bool VisibleInMobile { get; set; } = true;
    public bool VisibleInPayrollFiscal { get; set; } = true;
    public bool VisibleInPayrollNonFiscal { get; set; }
    public bool VisibleInPayables { get; set; } = true;
    public bool VisibleInCashExpenses { get; set; } = true;
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BeneficiaryBankAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BeneficiaryType { get; set; } = "PROVEEDOR"; 
    public int BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public int BankId { get; set; }
    public BankingInstitution? Bank { get; set; }

    public string AccountNumber { get; set; } = string.Empty;
    public string Clabe { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public string Branch { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVA"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TreasuryMovementRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BankAccountId { get; set; }
    public CompanyBankAccount? BankAccount { get; set; }

    public string Folio { get; set; } = string.Empty; 
    public DateTime MovementDate { get; set; }
    public DateTime OperationDate { get; set; }
    public string MovementType { get; set; } = "EGRESO"; 
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0000m;
    public decimal AmountInPesos { get; set; }

    public string Reference { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public int? CheckNumber { get; set; }
    public string BeneficiaryRfc { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;

    public bool IsReconciled { get; set; }
    public DateTime? ReconciledAtUtc { get; set; }
    public string? ReconciledBy { get; set; }
    public string ReconciliationNotes { get; set; } = string.Empty;
    public string Status { get; set; } = "APLICADO"; 

    public int? PolicyId { get; set; }
    public string PolicyToken { get; set; } = string.Empty;
    public string UuidCfdi { get; set; } = string.Empty;
    public string SatStatus { get; set; } = string.Empty;
    public string SystemComments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InterbankTransferRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TransferFolio { get; set; } = string.Empty; 
    public DateTime TransferDate { get; set; }

    public int SourceBankAccountId { get; set; }
    public CompanyBankAccount? SourceBankAccount { get; set; }
    public int TargetBankAccountId { get; set; }
    public CompanyBankAccount? TargetBankAccount { get; set; }

    public decimal SourceAmount { get; set; }
    public string SourceCurrency { get; set; } = "MXN";
    public decimal TargetAmount { get; set; }
    public string TargetCurrency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0000m;

    public decimal BankFee { get; set; }
    public decimal BankFeeVat { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public string Status { get; set; } = "CONFIRMADO"; 

    public string ConfirmedBy { get; set; } = string.Empty;
    public DateTime? ConfirmedAtUtc { get; set; }
    public int? SourceMovementId { get; set; }
    public int? TargetMovementId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankReconciliationPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BankAccountId { get; set; }
    public CompanyBankAccount? BankAccount { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }
    public DateTime PeriodStartDate { get; set; }
    public DateTime PeriodEndDate { get; set; }

    public decimal StatementOpeningBalance { get; set; } 
    public decimal StatementClosingBalance { get; set; } 
    public decimal LedgerOpeningBalance { get; set; } 
    public decimal LedgerClosingBalance { get; set; } 

    public decimal TotalDepositsInTransit { get; set; } 
    public decimal TotalOutstandingChecks { get; set; } 
    public decimal TotalBankFees { get; set; } 
    public decimal ReconciliationDiscrepancy { get; set; } 

    public string ReconciliationType { get; set; } = "AUTOMATICA"; 
    public string Status { get; set; } = "ABIERTA"; 

    public string ClosedBy { get; set; } = string.Empty;
    public DateTime? ClosedAtUtc { get; set; }
    public string ReopenedBy { get; set; } = string.Empty;
    public DateTime? ReopenedAtUtc { get; set; }
    public string SupervisorApprovalToken { get; set; } = string.Empty; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankStatementImportItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ReconciliationPeriodId { get; set; }
    public BankReconciliationPeriod? ReconciliationPeriod { get; set; }
    public int BankAccountId { get; set; }

    public DateTime OperationDate { get; set; }
    public DateTime? ValueDate { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string TransactionCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public decimal DebitAmount { get; set; } 
    public decimal CreditAmount { get; set; } 
    public decimal Balance { get; set; }
    public string MovementType { get; set; } = "CARGO"; 

    public bool IsReconciled { get; set; }
    public int? MatchedMovementId { get; set; } 
    public decimal MatchScorePercent { get; set; } 
    public string MatchToken { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankingAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EventType { get; set; } = string.Empty; 
    public string EntityName { get; set; } = string.Empty;
    public int RecordId { get; set; }
    public string ActionDescription { get; set; } = string.Empty;
    public string PreviousState { get; set; } = string.Empty;
    public string NewState { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;
    public string IpAddress { get; set; } = string.Empty;
    public string SecurityHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
