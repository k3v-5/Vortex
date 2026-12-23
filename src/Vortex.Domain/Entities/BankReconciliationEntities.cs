using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BankStatementItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int BankAccountId { get; set; }
    public string BankAccountAlias { get; set; } = string.Empty;

    public DateTime OperationDateUtc { get; set; }
    public DateTime ValueDateUtc { get; set; }
    public string BankReference { get; set; } = string.Empty; 
    public string SpeiTrackingKey { get; set; } = string.Empty; 
    public string CheckNumber { get; set; } = string.Empty;

    public string TransactionCode { get; set; } = string.Empty; 
    public string MovementType { get; set; } = "ABONO"; 
    public string Concept { get; set; } = string.Empty;
    public string DetailedDescription { get; set; } = string.Empty;
    public string CounterpartyName { get; set; } = string.Empty; 
    public string CounterpartyRfc { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public decimal RunningBalance { get; set; } 
    public string Currency { get; set; } = "MXN";

    public string Status { get; set; } = "PENDIENTE"; 
    public int? BankReconciliationRecordId { get; set; }
    public int? MatchedBankMovementId { get; set; } 
    public DateTime? MatchedAtUtc { get; set; }
    public string MatchedBy { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankReconciliationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int BankAccountId { get; set; }
    public string BankAccountAlias { get; set; } = string.Empty;

    public int PeriodYear { get; set; }
    public int PeriodMonth { get; set; }
    public DateTime PeriodStartDateUtc { get; set; }
    public DateTime PeriodEndDateUtc { get; set; }

    public decimal InitialBookBalance { get; set; } 
    public decimal FinalBookBalance { get; set; } 
    public decimal InitialStatementBalance { get; set; } 
    public decimal FinalStatementBalance { get; set; } 

    public int TotalStatementItemsCount { get; set; }
    public int ReconciledItemsCount { get; set; }
    public int PendingItemsCount { get; set; }

    public decimal ReconciledDebitsAmount { get; set; } 
    public decimal ReconciledCreditsAmount { get; set; } 
    public decimal OutstandingDepositsInTransit { get; set; } 
    public decimal OutstandingChecksInTransit { get; set; } 
    public decimal UnreconciledBankCharges { get; set; } 
    public decimal DifferenceAmount { get; set; } 

    public string Status { get; set; } = "BORRADOR"; 
    public DateTime? ClosedAtUtc { get; set; }
    public string ClosedBy { get; set; } = string.Empty;
    public string AuditNotes { get; set; } = string.Empty;

    public List<BankReconciliationMatch> Matches { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankReconciliationMatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int BankReconciliationRecordId { get; set; }
    public int BankStatementItemId { get; set; }
    public int BankMovementId { get; set; } 

    public decimal StatementAmount { get; set; }
    public decimal BookAmount { get; set; }
    public decimal VarianceAmount { get; set; } 

    public string MatchType { get; set; } = "AUTOMATICO_EXACTO_REFERENCIA"; 
    public string Status { get; set; } = "CONCILIADO"; 
    public string MatchReason { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CashFlowForecastItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int BankAccountId { get; set; }
    public string BankAccountAlias { get; set; } = string.Empty;

    public DateTime ForecastDateUtc { get; set; } 
    public int ForecastWeekNumber { get; set; }
    public int ForecastYear { get; set; }

    public string FlowType { get; set; } = "INGRESO"; 
    public string Category { get; set; } = "COBRANZA_CLIENTES_FLETES"; 

    public string Concept { get; set; } = string.Empty;
    public decimal ProjectedAmountMxn { get; set; }
    public decimal ActualExecutedAmountMxn { get; set; }
    public decimal VarianceMxn => ActualExecutedAmountMxn - ProjectedAmountMxn;

    public string CertaintyLevel { get; set; } = "ALTO"; 
    public string Status { get; set; } = "PROYECTADO"; 

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
