using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum ContraReceiptStatus
{
    Draft = 1,
    PendingReview = 2,
    ApprovedForPayment = 3,
    PartiallyPaid = 4,
    PaidInFull = 5,
    Cancelled = 6
}

public enum VendorTaxStatus
{
    SatValidActive = 1,
    SatCancelled = 2,
    Blacklist69BDefinitive = 3,
    Blacklist69BPresumed = 4,
    TaxDiscrepancyHeld = 5
}

public enum DiotVendorOperationType
{
    GeneralServices = 1,     
    LeaseRent = 2,           
    GoodsAcquisition = 3,    
    ForeignImports = 4,      
    Others = 5              
}

public class VendorContraReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string ContraReceiptFolio { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorBusinessName { get; set; } = string.Empty;
    public DateTime ReceptionDateUtc { get; set; }
    public DateTime ScheduledPaymentDateUtc { get; set; }
    public ContraReceiptStatus Status { get; set; } = ContraReceiptStatus.Draft;
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal SubtotalAmount { get; set; }
    public decimal VatTransferred16Amount { get; set; }
    public decimal VatTransferred8BorderAmount { get; set; }
    public decimal VatRetainedAmount { get; set; }
    public decimal IsrRetainedAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal BalanceRemainingAmount { get; set; }
    public string PaymentMethodPreferred { get; set; } = "PPD"; 
    public string PaymentTermsNotes { get; set; } = "30 días de crédito comercial";
    public string ReceptionNotes { get; set; } = string.Empty;
    public string ReceivedByEmployeeName { get; set; } = string.Empty;
    public string? ApprovedBySupervisorName { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? DraftToken { get; set; }
    public bool IsTemporalDraft { get; set; }

    public virtual ICollection<VendorContraReceiptInvoiceItem> Invoices { get; set; } = new List<VendorContraReceiptInvoiceItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorContraReceiptInvoiceItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int VendorContraReceiptId { get; set; }
    public virtual VendorContraReceipt? VendorContraReceipt { get; set; }

    public int? VendorPayableInvoiceId { get; set; }
    public int? PurchaseOrderId { get; set; }
    public string? PurchaseOrderFolio { get; set; }

    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string SatUuid { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public DateTime DueDateUtc { get; set; }

    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal VatRetainedAmount { get; set; }
    public decimal IsrRetainedAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal PendingBalance { get; set; }

    public string AccountingExpenseAccountCode { get; set; } = "601-01-001";
    public string ExpenseConceptDescription { get; set; } = string.Empty;
    public bool IsXmlValidatedAgainstSat { get; set; }
    public VendorTaxStatus TaxStatus { get; set; } = VendorTaxStatus.SatValidActive;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorTaxInvoiceValidation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string SatUuid { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public DateTime StampedDateUtc { get; set; }
    public string IssuerRfc { get; set; } = string.Empty;
    public string IssuerBusinessName { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string CfdiType { get; set; } = "I"; 
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal Subtotal { get; set; }
    public decimal VatTransferred16 { get; set; }
    public decimal VatTransferred8 { get; set; }
    public decimal VatRetained { get; set; }
    public decimal IsrRetained { get; set; }
    public decimal Total { get; set; }
    public string PaymentMethod { get; set; } = "PPD";
    public string PaymentForm { get; set; } = "99";
    public string SatStatus { get; set; } = "Vigente"; 
    public bool IsEfosBlacklisted { get; set; }
    public string EfosStatusDescription { get; set; } = "Sin observaciones en listas 69-B";
    public string RawXmlContent { get; set; } = string.Empty;
    public bool IsAssignedToContraReceipt { get; set; }
    public int? AssignedContraReceiptId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DiotTaxTransactionRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string BatchFolio { get; set; } = string.Empty;

    public DiotVendorOperationType OperationType { get; set; } = DiotVendorOperationType.GoodsAcquisition;
    public string VendorType { get; set; } = "04"; 
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorBusinessName { get; set; } = string.Empty;
    public string? ForeignTaxIdNumber { get; set; }
    public string CountryCode { get; set; } = "MEX";

    public string InvoiceSeriesAndFolio { get; set; } = string.Empty;
    public string SatUuid { get; set; } = string.Empty;
    public DateTime PaymentDisbursedDateUtc { get; set; }
    public string ElectronicPaymentFolioOrSpei { get; set; } = string.Empty;

    public decimal BaseAmount16Vat { get; set; }
    public decimal PaidVat16Amount { get; set; }
    public decimal BaseAmount8VatBorder { get; set; }
    public decimal PaidVat8BorderAmount { get; set; }
    public decimal BaseAmount0Vat { get; set; }
    public decimal ExemptAmount { get; set; }
    public decimal RetainedVatAmount { get; set; }
    public decimal RetainedIsrAmount { get; set; }
    public decimal TotalDisbursedPaymentAmount { get; set; }

    public string ExpenseAccountCode { get; set; } = string.Empty;
    public string ConceptNotes { get; set; } = string.Empty;
    public bool IsIncludedInOfficialDeclarationFile { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DisbursementPaymentBeneficiary : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string BeneficiaryCode { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string BankClabe { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public int CreditDaysDefault { get; set; } = 30;
    public decimal CreditLimitAmount { get; set; }
    public bool IsActive { get; set; } = true;
    public string DefaultAccountingAccountCode { get; set; } = "201-01-001";
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
