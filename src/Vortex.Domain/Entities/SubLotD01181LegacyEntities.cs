using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ConsolidatedOrderInvoiceDraftLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string ShippingOrderIdsCsv { get; set; } = string.Empty;
    public int PrimaryShippingOrderId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string BookingRef { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public bool RequireSeriesSelection { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal RetIvaAmount { get; set; }
    public decimal RetIsrAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal LocalTransferredTaxAmount { get; set; }
    public decimal LocalRetainedTaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string GeneratedInvoiceFolio { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ConsolidatedOrderInvoiceConceptLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int DraftId { get; set; }
    public string LineType { get; set; } = "CONCEPTO";
    public string ProductServiceKey { get; set; } = string.Empty;
    public string UnitMeasureCode { get; set; } = "E48";
    public string Description { get; set; } = string.Empty;
    public string TaxObjectCode { get; set; } = "02";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal IvaRatePct { get; set; }
    public decimal RetIvaRatePct { get; set; }
    public decimal RetIsrRatePct { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal RetIvaAmount { get; set; }
    public decimal RetIsrAmount { get; set; }
    public decimal LineTotalAmount { get; set; }
    public bool IsLocalTransferredTax { get; set; }
    public string LocalTaxName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PendingBillingB1OrderLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public bool CompanyIsLlc { get; set; }
    public int ShippingOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientType { get; set; } = "TODOS";
    public string OrderKind { get; set; } = "TODOS";
    public DateTime OrderDateUtc { get; set; }
    public string Status { get; set; } = "PENDIENTES";
    public bool AlreadyInvoicedUsa { get; set; }
    public string UsaInvoiceFolio { get; set; } = string.Empty;
    public bool UsaInvoicePdfStored { get; set; }
    public bool HasPodDocument { get; set; }
    public string PodFileName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UserBankAccountPermissionLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public int CorporateBankAccountId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public string GrantedByUser { get; set; } = "SYSTEM";
    public DateTime GrantedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SecurityGroupDirectoryLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UserGroupMembershipPermissionLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public int SecurityGroupId { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string GrantedByUser { get; set; } = "SYSTEM";
    public DateTime GrantedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DeletedUnitVinLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int LegacyUnitId { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public int ModelYear { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public DateTime DeletedOnLegacyUtc { get; set; } = DateTime.UtcNow;
    public string DeletionReason { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
