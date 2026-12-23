using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class DirectDepositRequest : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;

    public int ApplicantUserId { get; set; }
    public string ApplicantName { get; set; } = string.Empty;

    public int BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryCategory { get; set; } = "OPERADOR"; 
    public string BeneficiaryBankName { get; set; } = string.Empty;
    public string BeneficiaryAccountNumber { get; set; } = string.Empty;
    public string BeneficiaryClabe { get; set; } = string.Empty;
    public string BeneficiaryRfc { get; set; } = string.Empty;
    public string BeneficiaryAccountingAccount { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Concept { get; set; } = string.Empty;
    public string PaymentType { get; set; } = "TRANSFERENCIA"; 

    public int? ExpenseConceptId { get; set; }
    public int? DirectPaymentConceptId { get; set; }
    public int? TripAssignmentId { get; set; }
    public string? TractorUnitCode { get; set; }
    public int? BankAgreementId { get; set; }
    public int? AccountingPolicyId { get; set; }

    public string Status { get; set; } = "SOLICITADO"; 
    public string? BankReference { get; set; }
    public DateTime? DispersalDateUtc { get; set; }
    public string? DispersedByUser { get; set; }

    public bool RequiresPriorAudit { get; set; }
    public bool IsAuthorized { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? CancellationReason { get; set; }
    public string SecurityHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteExpenseReimbursement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime ExpenseDateUtc { get; set; }
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;

    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string OperatorRfc { get; set; } = string.Empty;

    public int? TripAssignmentId { get; set; }
    public string? WaybillFolio { get; set; }
    public string? UnitCode { get; set; }

    public string ReimbursementCategory { get; set; } = "CONTINGENCIA_RUTA"; 
    public string Description { get; set; } = string.Empty;

    public decimal ClaimedAmount { get; set; }
    public decimal ApprovedAmount { get; set; }

    public bool HasFiscalInvoice { get; set; }
    public string? InvoiceFolioOrReceiptNumber { get; set; }
    public string? FiscalUuid { get; set; }
    public string? SupplierName { get; set; }
    public string? SupplierRfc { get; set; }

    public string Status { get; set; } = "SOLICITADO"; 
    public string? ReviewComments { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public int? DirectDepositRequestId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DepositReturnRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime ReturnDateUtc { get; set; } = DateTime.UtcNow;

    public int? OriginalDepositId { get; set; }
    public string EntityType { get; set; } = "CLIENTE"; 
    public int BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;

    public decimal OriginalDepositAmount { get; set; }
    public decimal ReturnedAmount { get; set; }
    public decimal RemainingBalance { get; set; }

    public string ReturnReason { get; set; } = "ANTICIPO_NO_UTILIZADO"; 
    public string ReturnMethod { get; set; } = "TRANSFERENCIA_ELECTRONICA"; 
    public string? BankReference { get; set; }
    public string? DestinationBankName { get; set; }
    public string? DestinationClabe { get; set; }

    public string Status { get; set; } = "PENDIENTE"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AdditionalViaticoDeposit : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;

    public int TripAssignmentId { get; set; }
    public string WaybillNumber { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string TractorUnitCode { get; set; } = string.Empty;

    public string ContingencyReason { get; set; } = "DESVIO_RUTA"; 
    public string Justification { get; set; } = string.Empty;

    public decimal RequestedAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }

    public string Status { get; set; } = "PENDIENTE_AUTORIZACION"; 
    public string? BankReference { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public int? DirectDepositRequestId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashTreasuryDisbursement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int PettyCashBoxId { get; set; }
    public string PettyCashBoxName { get; set; } = string.Empty;
    public int CustodianUserId { get; set; }
    public string CustodianName { get; set; } = string.Empty;

    public decimal DisbursementAmount { get; set; }
    public string PaymentMethod { get; set; } = "LAYOUT_BANCARIO"; 
    public int BankId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;

    public string BankLayoutFormat { get; set; } = "BBVA_MULTIPAGOS"; 
    public string? BankLayoutToken { get; set; }
    public string? RequestToken { get; set; }
    public DateTime? LayoutGeneratedAtUtc { get; set; }
    public string? LayoutGeneratedBy { get; set; }

    public int? AccountingPolicyId { get; set; }
    public string? ReferenceNumber { get; set; }

    public string Status { get; set; } = "SOLICITADO"; 
    public DateTime? DispersalDateUtc { get; set; }
    public string? DispersedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankDepositAgreement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AgreementCode { get; set; } = string.Empty;
    public string BankCode { get; set; } = string.Empty; 
    public string BankName { get; set; } = string.Empty;
    public string AgreementNumber { get; set; } = string.Empty;
    public string DispersalAccount { get; set; } = string.Empty;
    public string DispersalClabe { get; set; } = string.Empty;

    public decimal DailyDispersalLimit { get; set; }
    public decimal SingleTransactionLimit { get; set; }
    public bool RequiresTokenValidation { get; set; }
    public bool IsActive { get; set; } = true;
    public string SupportedServiceType { get; set; } = "DEPOSITOS_OPERADORES"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DirectDepositAuditLog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EntityType { get; set; } = string.Empty; 
    public int EntityId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty; 
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public string PerformedByUser { get; set; } = string.Empty;
    public string DetailsJson { get; set; } = "{}";
    public string SecurityVerificationDigest { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
