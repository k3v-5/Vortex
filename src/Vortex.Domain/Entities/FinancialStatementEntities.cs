using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum FinancialStatementType
{
    EstadoResultados = 1, 
    BalanceGeneral = 2    
}

public enum FinancialStatementConfigStatus
{
    Borrador = 1,
    Activo = 2,
    Inactivo = 3
}

public class FinancialStatementConfiguration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public FinancialStatementType StatementType { get; set; } = FinancialStatementType.EstadoResultados;
    public string AccountantName { get; set; } = string.Empty;
    public string ProfessionalLicense { get; set; } = string.Empty;
    public string AuthorizerName { get; set; } = string.Empty;
    public string AuthorizerPosition { get; set; } = string.Empty;
    public string? ReportLegend { get; set; }
    public bool CompareAgainstBudget { get; set; }
    public FinancialStatementConfigStatus Status { get; set; } = FinancialStatementConfigStatus.Activo;
    public string? ApprovalSealSha256 { get; set; }

    public virtual ICollection<FinancialStatementSection> Sections { get; set; } = new List<FinancialStatementSection>();
    public virtual ICollection<FinancialStatementAccountMapping> AccountMappings { get; set; } = new List<FinancialStatementAccountMapping>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FinancialStatementSection : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int ConfigurationId { get; set; }
    public virtual FinancialStatementConfiguration? Configuration { get; set; }

    public int? ParentSectionId { get; set; }
    public virtual FinancialStatementSection? ParentSection { get; set; }

    public int CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string SectionClassification { get; set; } = "INGRESOS"; 
    public decimal OrderIndex { get; set; }
    public bool IsCalculatedTotal { get; set; }
    public string? CalculationFormula { get; set; } 
    public bool ShowInSummary { get; set; } = true;

    public virtual ICollection<FinancialStatementSection> Subsections { get; set; } = new List<FinancialStatementSection>();
    public virtual ICollection<FinancialStatementAccountMapping> MappedAccounts { get; set; } = new List<FinancialStatementAccountMapping>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FinancialStatementAccountMapping : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int ConfigurationId { get; set; }
    public virtual FinancialStatementConfiguration? Configuration { get; set; }

    public int SectionId { get; set; }
    public virtual FinancialStatementSection? Section { get; set; }

    public int CompanyId { get; set; }
    public int AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public int SignMultiplier { get; set; } = 1; 
    public bool IsMajorAccount { get; set; } = true;
    public string? SatGroupingCode { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CompanyAccountingParameter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Grouping { get; set; } = "GENERAL"; 
    public string ParameterKey { get; set; } = string.Empty;
    public string? PossibleValues { get; set; }
    public bool CaptureValueAllowed { get; set; } = true;
    public bool ManualCaptureAllowed { get; set; } = true;
    public string ParameterValue { get; set; } = string.Empty;
    public bool RequiresAccountCode { get; set; }
    public int? AccountId { get; set; }
    public string? AccountCode { get; set; }
    public string? AccountName { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccountingPeriodControl : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public string Status { get; set; } = "Abierto"; 
    public DateTime? ClosedAtUtc { get; set; }
    public string? ClosedByUser { get; set; }
    public decimal TotalDebitsMxn { get; set; }
    public decimal TotalCreditsMxn { get; set; }
    public decimal NetIncomeMxn { get; set; }
    public string? ClosingHashSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccountingAuxiliaryLedgerEntry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int JournalEntryId { get; set; }
    public string JournalEntryFolio { get; set; } = string.Empty;
    public string JournalEntryType { get; set; } = "DIARIO"; 
    public DateTime EntryDateUtc { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? CostCenterCode { get; set; }
    public string? BeneficiaryName { get; set; }
    public string? Reference { get; set; }
    public string Concept { get; set; } = string.Empty;
    public decimal DebitMxn { get; set; }
    public decimal CreditMxn { get; set; }
    public decimal RunningBalanceMxn { get; set; }
    public bool IsFiscal { get; set; } = true;
    public string? CfdiUuid { get; set; }
    public string Status { get; set; } = "APLICADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GeneralBalanceAccountItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Group1 { get; set; } = string.Empty;
    public string Group2 { get; set; } = string.Empty;
    public string Group3 { get; set; } = string.Empty;
    public int SumaResta { get; set; } = 1;
    public int Order { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
