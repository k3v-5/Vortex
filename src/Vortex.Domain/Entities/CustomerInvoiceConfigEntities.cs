using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CustomerDefaultInvoiceConfiguration : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string PaymentMethodCode { get; set; } = string.Empty;
    public string PaymentFormCode { get; set; } = string.Empty;
    public string CfdiUseCode { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public string TaxObjectCode { get; set; } = string.Empty;
    public string PaymentTerms { get; set; } = string.Empty;
    public bool OmitPaymentTermsInXml { get; set; }
    public int? FiscalIncomeConceptId { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InvoiceDynamicConceptConfig : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int CustomerInvoiceConfigId { get; set; }
    public int BillingConceptId { get; set; }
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

public class InvoiceDynamicObservationConfig : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int CustomerInvoiceConfigId { get; set; }
    public string ObservationsText { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
