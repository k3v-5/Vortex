using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CommercialAgreementProduct : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CommercialAgreementId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string SatProductCode { get; set; } = "78101802";
    public string CargoSector { get; set; } = "GENERAL"; 
    public string TemperatureControl { get; set; } = "SECO"; 
    public decimal AgreedUnitRateMxn { get; set; }
    public string BillingUnit { get; set; } = "VIAJE"; 
    public bool RequiresCofeprisPermit { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialAgreementAddendumFolio : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CommercialAgreementId { get; set; }
    public string FolioNumber { get; set; } = string.Empty;
    public string AddendumDescription { get; set; } = string.Empty;
    public int AddendumVersion { get; set; } = 1;
    public DateTime EffectiveStartDateUtc { get; set; }
    public DateTime EffectiveEndDateUtc { get; set; }
    public decimal AdjustedFuelBasePriceMxn { get; set; }
    public decimal GeneralRateAdjustmentPercentage { get; set; }
    public string Status { get; set; } = "VIGENTE";
    public string ApprovedBy { get; set; } = string.Empty;
    public DateTime? ApprovedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialAgreementApprovalLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CommercialAgreementId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal AgreedFreightRateMxn { get; set; }
    public decimal TargetProfitMarginPercentage { get; set; }
    public string ApprovalLevelRequired { get; set; } = "GERENCIA_COMERCIAL"; 
    public string Decision { get; set; } = "PENDIENTE"; 
    public string ReviewerComments { get; set; } = string.Empty;
    public string ReviewerUserName { get; set; } = string.Empty;
    public DateTime? DecidedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerFreightDeposit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string DepositFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public string DepositType { get; set; } = "GARANTIA_OPERATIVA"; 
    public string BankAccountName { get; set; } = string.Empty;
    public string BankReferenceTrackingCode { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "TRANSFERENCIA_SPEI";
    public string Currency { get; set; } = "MXN";
    public decimal TotalDepositAmountMxn { get; set; }
    public decimal AppliedAmountMxn { get; set; }
    public decimal RefundedAmountMxn { get; set; }
    public decimal AvailableBalanceMxn { get; set; }
    public DateTime DepositDateUtc { get; set; }
    public string Status { get; set; } = "DISPONIBLE"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerFreightDepositRefund : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CustomerFreightDepositId { get; set; }
    public string RefundFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal RefundAmountMxn { get; set; }
    public string SourceBankAccountName { get; set; } = string.Empty;
    public string CustomerDestinationAccountClabe { get; set; } = string.Empty;
    public string SpeiTrackingKey { get; set; } = string.Empty;
    public string RefundReason { get; set; } = "TERMINACION_CONTRATO"; 
    public string Status { get; set; } = "DISPERSADO"; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialCreditNoteReason : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string ReasonCode { get; set; } = string.Empty;
    public string ReasonDescription { get; set; } = string.Empty;
    public string SatConceptCode { get; set; } = "84111506";
    public string Category { get; set; } = "BONIFICACION_COMERCIAL"; 
    public bool RequiresOperationalClaimReport { get; set; }
    public decimal MaxAllowedPercentageWithoutDualApproval { get; set; } = 5.0m;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialFreightCreditNote : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string CreditNoteFolio { get; set; } = string.Empty;
    public string Serie { get; set; } = "NC";
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public int ReasonId { get; set; }
    public string ReasonCode { get; set; } = string.Empty;
    public string ReasonDescription { get; set; } = string.Empty;
    public int? RelatedInvoiceId { get; set; }
    public string RelatedInvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public decimal SubtotalMxn { get; set; }
    public decimal VatAmountMxn { get; set; }
    public decimal RetentionVatAmountMxn { get; set; }
    public decimal TotalAmountMxn { get; set; }
    public decimal AppliedAmountMxn { get; set; }
    public decimal AvailableBalanceMxn { get; set; }
    public string Status { get; set; } = "EMITIDA"; 
    public bool RequiresDualApproval { get; set; }
    public string ApprovedBy { get; set; } = string.Empty;
    public DateTime? ApprovedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightInvoicePaymentApplication : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string ApplicationFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string SourceType { get; set; } = "DEPOSITO_BANCARIO"; 
    public int? SourceDepositId { get; set; }
    public int? SourceCreditNoteId { get; set; }
    public string SourceFolio { get; set; } = string.Empty;
    public decimal TotalAppliedAmountMxn { get; set; }
    public DateTime ApplicationDateUtc { get; set; }
    public string BankReferenceTrackingCode { get; set; } = string.Empty;
    public string Status { get; set; } = "APLICADO"; 
    public string Notes { get; set; } = string.Empty;

    public ICollection<FreightInvoicePaymentApplicationDetail> Details { get; set; } = new List<FreightInvoicePaymentApplicationDetail>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightInvoicePaymentApplicationDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int FreightInvoicePaymentApplicationId { get; set; }
    public FreightInvoicePaymentApplication? PaymentApplication { get; set; }
    public int FreightInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string InvoiceFiscalUuid { get; set; } = string.Empty;
    public decimal PreviousInvoiceBalanceMxn { get; set; }
    public decimal AppliedAmountMxn { get; set; }
    public decimal RemainingInvoiceBalanceMxn { get; set; }
    public int InstallmentNumber { get; set; } = 1;
    public DateTime ApplicationDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
