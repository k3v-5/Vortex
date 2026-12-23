using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ProductSupplierQuotation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SupplierId { get; set; }
    public int ItemId { get; set; }
    public decimal UnitPrice { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Description { get; set; } = string.Empty;
    public DateTime QuotationDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpirationDateUtc { get; set; } = DateTime.UtcNow;
    public string Observations { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
