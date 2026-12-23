using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AccountingAnnualBudget : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public decimal JanuaryBudget { get; set; }
    public decimal FebruaryBudget { get; set; }
    public decimal MarchBudget { get; set; }
    public decimal AprilBudget { get; set; }
    public decimal MayBudget { get; set; }
    public decimal JuneBudget { get; set; }
    public decimal JulyBudget { get; set; }
    public decimal AugustBudget { get; set; }
    public decimal SeptemberBudget { get; set; }
    public decimal OctoberBudget { get; set; }
    public decimal NovemberBudget { get; set; }
    public decimal DecemberBudget { get; set; }
    public decimal TotalAnnualBudget { get; set; }
    public decimal ExecutedAmountYtd { get; set; }
    public decimal RemainingBudgetAmount { get; set; }
    public decimal ExecutionPercentage { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccountingPeriodBalanceRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public int AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string SatGroupCode { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public decimal TotalDebits { get; set; }
    public decimal TotalCredits { get; set; }
    public decimal ClosingBalance { get; set; }
    public bool IsFiscalReconciled { get; set; } = true;
    public string PeriodLockStatus { get; set; } = "ABIERTO"; 
    public string LockedModulesList { get; set; } = string.Empty; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CompanyAccountingParameterRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ParameterGroup { get; set; } = string.Empty; 
    public string ParameterKey { get; set; } = string.Empty;
    public string ParameterValue { get; set; } = string.Empty;
    public string? PossibleValues { get; set; }
    public bool RequiresAccountingAccount { get; set; } = true;
    public int? LinkedAccountId { get; set; }
    public string? LinkedAccountCode { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool AllowManualOverride { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployerContributionAccountMapping : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PayrollConceptCode { get; set; } = string.Empty;
    public string ContributionName { get; set; } = string.Empty;
    public string DebitAccountCode { get; set; } = string.Empty;
    public string CreditAccountCode { get; set; } = string.Empty;
    public int? DebitAccountId { get; set; }
    public int? CreditAccountId { get; set; }
    public decimal ContributionRatePercentage { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SatElectronicAccountingXmlSubmission : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string SubmissionFolio { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string DocumentType { get; set; } = "BALANZA_COMPROBACION"; 
    public string SendType { get; set; } = "N"; 
    public string RequestType { get; set; } = "NA"; 
    public string? OrderNumber { get; set; }
    public string? ProcedureNumber { get; set; }
    public string SchemaVersion { get; set; } = "1.3";
    public int TotalAccountsOrPolicies { get; set; }
    public string XmlPayloadHashSha256 { get; set; } = string.Empty;
    public string XmlContentPreview { get; set; } = string.Empty;
    public string SatDigitalSeal { get; set; } = string.Empty;
    public string Status { get; set; } = "GENERADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class JournalPolicyRegenerationBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public string OperationType { get; set; } = "REGENERACION_AUTOMATICA"; 
    public string SourceModule { get; set; } = "FACTURACION"; 
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public int TotalPoliciesProcessed { get; set; }
    public decimal TotalDebitsAmount { get; set; }
    public decimal TotalCreditsAmount { get; set; }
    public bool IsBalanced => Math.Abs(TotalDebitsAmount - TotalCreditsAmount) < 0.01m;
    public int ValidationErrorsCount { get; set; }
    public string ExecutionLog { get; set; } = string.Empty;
    public string IntegritySignatureSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "COMPLETADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccountingBudgetAndLedgerAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;
    public string Details { get; set; } = string.Empty;
    public string DigitalSignatureHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
