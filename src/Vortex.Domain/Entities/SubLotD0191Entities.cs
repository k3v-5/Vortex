using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TirePositionSchemeLegacyOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PositionSchemeId { get; set; }
    public int OrderIndex { get; set; }

    public TirePositionScheme? PositionScheme { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PurchasePreOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int BaseId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1m;
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = "BORRADOR";
    public bool IsAuthorized { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public int WarehouseEntryCount { get; set; }
    public int AuthorizedDetailCount { get; set; }
    public int? ConvertedPurchaseOrderId { get; set; }
    public string? ConvertedPurchaseOrderFolio { get; set; }

    public ICollection<PurchasePreOrderItem> Items { get; set; } = new List<PurchasePreOrderItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PurchasePreOrderItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PurchasePreOrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PurchaseUnitId { get; set; }
    public string PurchaseUnitName { get; set; } = "PZA";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TaxPercentage { get; set; } = 16m;
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public DateTime? QuotationValidUntilUtc { get; set; }
    public bool HasValidityDaysCaptured { get; set; } = true;
    public bool IsAuthorized { get; set; }
    public bool IsCancelled { get; set; }
    public decimal WarehouseEntryQuantity { get; set; }

    public PurchasePreOrder? PurchasePreOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightPreOrderImportItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string UploadToken { get; set; } = string.Empty;
    public string OperationCode { get; set; } = string.Empty;
    public string AgreementCode { get; set; } = string.Empty;
    public string OracleCode { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public int PalletsCount { get; set; }
    public int BoxesCount { get; set; }
    public DateTime LoadDateTimeUtc { get; set; }
    public DateTime DeliveryDateTimeUtc { get; set; }
    public string DeliveryFolio { get; set; } = string.Empty;
    public string PurchaseOrderRef { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
