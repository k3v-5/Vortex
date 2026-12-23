using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FinancialFactoringContract : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int FactoringInstitutionId { get; set; }
    public string FactoringInstitutionName { get; set; } = string.Empty;
    public string FactoringInstitutionRfc { get; set; } = string.Empty;
    public string FactoringType { get; set; } = "SIN_RECURSO"; 
    public string ContractNumber { get; set; } = string.Empty;

    public decimal DiscountRatePercentage { get; set; }
    public decimal RetentionReservePercentage { get; set; }
    public decimal BankCommissionPercentage { get; set; }

    public decimal TotalAssignedInvoicesAmount { get; set; }
    public decimal TotalFinancedAmount { get; set; }
    public decimal TotalInterestAmount { get; set; }
    public decimal TotalBankCommissionAmount { get; set; }
    public decimal TotalReserveAmount { get; set; }

    public int OwnBankAccountId { get; set; }
    public string OwnBankAccountNumber { get; set; } = string.Empty;
    public int FactoringBankAccountId { get; set; }
    public string FactoringBankAccountNumber { get; set; } = string.Empty;

    public string ContractStatus { get; set; } = "BORRADOR"; 
    public DateTime ContractDateUtc { get; set; }
    public DateTime? SettlementDateUtc { get; set; }

    public bool IsAuthorized { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string AuditDigestSha256 { get; set; } = string.Empty;
    public string? CancellationReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<FactoringInvoiceAssignment> AssignedInvoices { get; set; } = new List<FactoringInvoiceAssignment>();
}

public class FactoringInvoiceAssignment : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FinancialFactoringContractId { get; set; }
    public virtual FinancialFactoringContract? FactoringContract { get; set; }

    public int InvoiceId { get; set; }
    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string InvoiceUuid { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;

    public decimal InvoiceTotal { get; set; }
    public decimal FinancedAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal ReserveAmount { get; set; }

    public DateTime AssignmentDateUtc { get; set; }
    public string Status { get; set; } = "CEDIDA"; 
    public int ParcialidadNumber { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ClientBankDeposit : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DepositFolio { get; set; } = string.Empty;
    public string BankMovementReference { get; set; } = string.Empty; 
    public DateTime DepositDateUtc { get; set; }

    public int BankAccountId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;

    public decimal TotalDepositAmount { get; set; }
    public decimal AvailableBalance { get; set; }
    public decimal AppliedAmount { get; set; }

    public string DepositType { get; set; } = "SPEI"; 
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public string ReconciliationStatus { get; set; } = "PENDIENTE"; 
    public string DigitalSignatureSha256 { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<ClientPaymentApplication> PaymentApplications { get; set; } = new List<ClientPaymentApplication>();
    public virtual ICollection<ClientDepositDocument> AttachedDocuments { get; set; } = new List<ClientDepositDocument>();
}

public class ClientPaymentApplication : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ClientBankDepositId { get; set; }
    public virtual ClientBankDeposit? BankDeposit { get; set; }

    public int InvoiceId { get; set; }
    public string InvoiceUuid { get; set; } = string.Empty;
    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;

    public int? PaymentReceiptComplementId { get; set; }
    public int InstallmentNumber { get; set; } = 1;

    public decimal PreviousBalanceAmount { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal OutstandingBalance { get; set; }
    public decimal CommissionDeductionAmount { get; set; }

    public string TaxTreatmentCode { get; set; } = "02"; 
    public DateTime ApplicationDateUtc { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public string Status { get; set; } = "APLICADO"; 
    public string? FiscalReceiptUuid { get; set; }
    public string AuditSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ClientDepositDocument : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ClientBankDepositId { get; set; }
    public virtual ClientBankDeposit? BankDeposit { get; set; }

    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "FICHA_DEPOSITO"; 
    public long FileSizeBytes { get; set; }
    public string FileSha256 { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FactoringAuditLog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? FinancialFactoringContractId { get; set; }
    public int? ClientBankDepositId { get; set; }
    public int? ClientPaymentApplicationId { get; set; }

    public string ActionType { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public string IntegrityHash { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "SYSTEM";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
