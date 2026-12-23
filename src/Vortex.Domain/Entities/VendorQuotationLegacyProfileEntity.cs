using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class VendorQuotationLegacyProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VendorQuotationId { get; set; }
    public VendorQuotation? VendorQuotation { get; set; }

    public int LegacyFolioNumber { get; set; }
    public string Observations { get; set; } = string.Empty;
    public string LegacyStatus { get; set; } = "ACTIVO";
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? RejectedBy { get; set; }
    public DateTime? RejectedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorQuotationItemLegacyProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VendorQuotationItemId { get; set; }
    public VendorQuotationItem? VendorQuotationItem { get; set; }

    public int? RequisitionDetailId { get; set; }
    public int? WarehouseId { get; set; }
    public int? ItemId { get; set; }
    public int? MeasureUnitId { get; set; }
    public string Observation { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
