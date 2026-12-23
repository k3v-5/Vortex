using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class SapAccountConcept : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public string SapAccountCode { get; set; } = string.Empty;
    public string AccountType { get; set; } = "ACTIVO"; 
    public string CostCenterSapCode { get; set; } = string.Empty;
    public string TaxIndicatorSap { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ErpAccountingPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int PeriodMonth { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public bool IsClosed { get; set; }
    public bool AllowAdjustmentEntries { get; set; }
    public string? ClosedBy { get; set; }
    public DateTime? ClosedDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InProcessAccountingVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;
    public string VoucherType { get; set; } = "DIARIO"; 
    public int PeriodId { get; set; }
    public DateTime VoucherDateUtc { get; set; }
    public string ConceptDescription { get; set; } = string.Empty;
    public decimal TotalDebitMxn { get; set; }
    public decimal TotalCreditMxn { get; set; }
    public bool IsBalanced { get; set; }
    public string Status { get; set; } = "EN_PROCESO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CorporateBudgetPlanning : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public decimal AllocatedBudgetMxn { get; set; }
    public decimal ExecutedBudgetMxn { get; set; }
    public decimal RemainingBudgetMxn { get; set; }
    public decimal VariancePercentage { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InterAccountFundTransfer : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TransferFolio { get; set; } = string.Empty;
    public int SourceBankAccountId { get; set; }
    public string SourceAccountNumber { get; set; } = string.Empty;
    public int DestinationBankAccountId { get; set; }
    public string DestinationAccountNumber { get; set; } = string.Empty;
    public decimal TransferAmountMxn { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public DateTime TransferDateUtc { get; set; }
    public string BankingReference { get; set; } = string.Empty;
    public string Status { get; set; } = "APLICADO"; 
    public string AuthorizationUser { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FinancialBillingCutoff : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CutoffFolio { get; set; } = string.Empty;
    public DateTime CutoffDateUtc { get; set; }
    public string CutoffType { get; set; } = "SEMANAL"; 
    public int PeriodYear { get; set; }
    public int TotalOrdersCount { get; set; }
    public decimal TotalBilledMxn { get; set; }
    public decimal TotalCollectedMxn { get; set; }
    public decimal PendingBalanceMxn { get; set; }
    public string Status { get; set; } = "CERRADO"; 
    public string ApprovedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LogisticsAgingBalanceItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int InvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public DateTime DueDateUtc { get; set; }
    public decimal TotalAmountMxn { get; set; }
    public decimal CurrentBalanceMxn { get; set; }
    public int DaysOverdue { get; set; }
    public string AgingBucket { get; set; } = "CORRIENTE"; 
    public DateTime? LastPaymentDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CorporateExpenseCard : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CardNumberMasked { get; set; } = string.Empty; 
    public string BankOrVendorName { get; set; } = "Lowe's"; 
    public string CardType { get; set; } = "COMPRAS_MANTENIMIENTO"; 
    public decimal CreditLimitMxn { get; set; }
    public decimal CurrentBalanceMxn { get; set; }
    public int? AssignedEmployeeId { get; set; }
    public string AssignedEmployeeName { get; set; } = string.Empty;
    public DateTime ExpirationDateUtc { get; set; }
    public string Status { get; set; } = "ACTIVA"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseCardAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CardId { get; set; }
    public string CardNumberMasked { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime AssignmentDateUtc { get; set; }
    public DateTime? ReleaseDateUtc { get; set; }
    public string AssignedBy { get; set; } = string.Empty;
    public decimal DailySpendingLimitMxn { get; set; }
    public bool IsPrimaryCard { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
