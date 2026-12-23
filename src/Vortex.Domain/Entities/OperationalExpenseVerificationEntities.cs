using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ExpenseToVerifyVoucher : Entity<Guid>, IAuditableEntity, ISoftDeletable
{
    public new Guid Id { get; set; } = Guid.NewGuid();
    public int CompanyId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string DriverClassificationB1 { get; set; } = "NACIONAL_TRACTO";
    public Guid? AssignmentOrderId { get; set; }
    public string? AssignmentOrderFolio { get; set; }
    public Guid? UnitId { get; set; }
    public string? UnitEcoNumber { get; set; }
    public string? SettlementReceiptFolio { get; set; }
    public string DepositReferenceFolio { get; set; } = string.Empty;
    public DateTime DisbursementDateUtc { get; set; }
    public string ExpenseCategory { get; set; } = "GASTO_CARRETERA"; 
    public bool IsHighwayExpenseB1 { get; set; }
    public bool IsYardExpense { get; set; }
    public bool IsTransferB1 { get; set; }
    public string CurrencyCodeB1 { get; set; } = "MXN";
    public string PaymentMethodB1 { get; set; } = "SPEI_OPERADOR";
    public decimal AdvancedAmount { get; set; }
    public decimal VerifiedAmount { get; set; }
    public decimal PendingBalanceAmount { get; set; }
    public bool RequiresFiscalCfdi { get; set; } = true;
    public string? EfsInvoiceNumber { get; set; }
    public bool ConvertedToAgreement { get; set; }
    public string? AgreementFrequencyB1 { get; set; }
    public int AgreementPromissoryNotesB1 { get; set; }
    public string Status { get; set; } = "PENDIENTE_COMPROBAR"; 
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VerifiedExpenseReceipt : Entity<Guid>, IAuditableEntity, ISoftDeletable
{
    public new Guid Id { get; set; } = Guid.NewGuid();
    public int CompanyId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public Guid ExpenseToVerifyVoucherId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? AssignmentOrderFolio { get; set; }
    public string? UnitEcoNumber { get; set; }
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "CFDI_FACTURA"; 
    public string DocumentFolio { get; set; } = string.Empty;
    public string? CfdiUuid { get; set; }
    public DateTime ExpenseDateUtc { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal VatRatePercent { get; set; } = 16m;
    public decimal VatAmount { get; set; }
    public decimal RetainedVatAmount { get; set; }
    public decimal IepsOrOtherTaxAmount { get; set; }
    public decimal NetVerifiedAmount { get; set; }
    public bool IsTaxExempt { get; set; }
    public bool IsFiscalDeductible { get; set; } = true;
    public string CurrencyCodeB1 { get; set; } = "MXN";
    public bool GeneratedByAutoKeyword { get; set; }
    public Guid? MatchedKeywordRuleId { get; set; }
    public string? MatchedKeywordCategory { get; set; }
    public string? TollBoothTicketNumber { get; set; }
    public bool SubmittedFromMobileApp { get; set; }
    public string? AuthorizedByUser { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizationTokenHmac { get; set; }
    public string Status { get; set; } = "CAPTURADO"; 
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CfdiAutoKeywordRule : Entity<Guid>, IAuditableEntity, ISoftDeletable
{
    public new Guid Id { get; set; } = Guid.NewGuid();
    public int CompanyId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string KeywordPattern { get; set; } = string.Empty;
    public string ExpenseTypeClassification { get; set; } = string.Empty;
    public string LedgerAccountCode { get; set; } = string.Empty;
    public string LedgerAccountName { get; set; } = string.Empty;
    public decimal DefaultVatRatePercent { get; set; } = 16m;
    public decimal MaxAutoApproveAmountMxn { get; set; }
    public bool RequiresXmlUuidMatch { get; set; } = true;
    public int MatchedReceiptsCount { get; set; }
    public bool IsActive { get; set; } = true;
    public string? SystemComments { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardMovementExpenseType : Entity<Guid>, IAuditableEntity, ISoftDeletable
{
    public new Guid Id { get; set; } = Guid.NewGuid();
    public int CompanyId { get; set; }
    public string YardExpenseCode { get; set; } = string.Empty;
    public string ExpenseName { get; set; } = string.Empty;
    public string YardLocationName { get; set; } = string.Empty;
    public decimal DefaultTariffAmount { get; set; }
    public bool IsIncomeRecovery { get; set; }
    public bool IsChargedToDriverAccount { get; set; }
    public string LedgerAccountCode { get; set; } = string.Empty;
    public string AccountTypeClassification { get; set; } = "COSTO_OPERATIVO_PATIO";
    public string Status { get; set; } = "ACTIVO"; 
    public string? SystemComments { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeExpenseBalanceAgreement : Entity<Guid>, IAuditableEntity, ISoftDeletable
{
    public new Guid Id { get; set; } = Guid.NewGuid();
    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public Guid ExpenseToVerifyVoucherId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public decimal OriginalUnverifiedBalance { get; set; }
    public decimal AgreedPrincipalAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAgreementAmount { get; set; }
    public decimal RemainingBalanceAmount { get; set; }
    public string DeductionFrequency { get; set; } = "SEMANAL"; 
    public int TotalInstallmentsCount { get; set; }
    public int PaidInstallmentsCount { get; set; }
    public decimal InstallmentAmount { get; set; }
    public DateTime StartDateUtc { get; set; }
    public bool ChargeToDriverFlag { get; set; } = true;
    public string AuthorizedByUser { get; set; } = string.Empty;
    public string? AuthorizationTokenHmac { get; set; }
    public string Status { get; set; } = "VIGENTE"; 
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseVerificationAuditLog : Entity<Guid>
{
    public new Guid Id { get; set; } = Guid.NewGuid();
    public int CompanyId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime PerformedAtUtc { get; set; }
    public string Details { get; set; } = string.Empty;
}
