using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum VendorInvoiceStatus
{
    PendingValidation = 0,
    Valid = 1,
    Authorized = 2,
    PartiallyPaid = 3,
    Paid = 4,
    Neteada = 5,
    Cancelled = 6,
    Rejected = 7
}

public enum SatValidationStatus
{
    Unverified = 0,
    ValidActive = 1,
    CancelledInSat = 2,
    ListedInEfosArt69B = 3
}

public enum NeteoStatus
{
    Draft = 0,
    Applied = 1,
    Cancelled = 2
}

public enum VendorAdvanceStatus
{
    Requested = 0,
    Authorized = 1,
    Dispersed = 2,
    Amortized = 3,
    Cancelled = 4
}

public class VendorFiscalInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public DateTime DueDateUtc { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal VatRetentionAmount { get; set; }
    public decimal IsrRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PendingBalance { get; set; }
    public VendorInvoiceStatus Status { get; set; } = VendorInvoiceStatus.PendingValidation;
    public SatValidationStatus SatStatus { get; set; } = SatValidationStatus.ValidActive;
    public string ExpenseCategory { get; set; } = "Operativo";
    public string PaymentMethodSat { get; set; } = "PPD";
    public string PaymentFormSat { get; set; } = "03";
    public bool RequiresDualApproval { get; set; }
    public bool IsPaymentAuthorized { get; set; }
    public string? AuthorizedByUser { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizationNotes { get; set; }
    public string SecurityHashSha256 { get; set; } = string.Empty;

    public ICollection<VendorFiscalInvoiceItem> Items { get; set; } = new List<VendorFiscalInvoiceItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorFiscalInvoiceItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int VendorInvoiceId { get; set; }
    public VendorFiscalInvoice? VendorInvoice { get; set; }
    public string SatProductCode { get; set; } = "78101802";
    public string SatUnitCode { get; set; } = "E48";
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public int? RelatedTripAssignmentId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerVendorNeteo : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public int CustomerFreightInvoiceId { get; set; }
    public string CustomerInvoiceFolio { get; set; } = string.Empty;
    public int VendorInvoiceId { get; set; }
    public string VendorInvoiceFolio { get; set; } = string.Empty;
    public decimal AmountNeteado { get; set; }
    public decimal CustomerInvoicePreviousBalance { get; set; }
    public decimal CustomerInvoiceRemainingBalance { get; set; }
    public decimal VendorInvoicePreviousBalance { get; set; }
    public decimal VendorInvoiceRemainingBalance { get; set; }
    public NeteoStatus Status { get; set; } = NeteoStatus.Applied;
    public string AgreementReference { get; set; } = string.Empty;
    public string AppliedByUser { get; set; } = string.Empty;
    public DateTime AppliedAtUtc { get; set; }
    public string AuditTokenSha256 { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorAdvancePayment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountOrClabe { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public decimal AmortizedAmount { get; set; }
    public decimal RemainingBalance { get; set; }
    public VendorAdvanceStatus Status { get; set; } = VendorAdvanceStatus.Requested;
    public string Reason { get; set; } = string.Empty;
    public string RequestedByUser { get; set; } = string.Empty;
    public string? AuthorizedByUser { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? DisbursementReference { get; set; }
    public DateTime? DispersedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
