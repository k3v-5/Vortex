using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Bitácora y ajuste manual de existencias físicas por almacén.
/// Paridad 1:1 con legacy abcExistenciaAlmacen.aspx y stp_Productos_Existencia_Insert_v3.
/// </summary>
public class WarehouseStockAdjustmentRecord : Entity<long>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public long WarehouseStoreId { get; set; }
    public long ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal AdjustedStockQuantity { get; set; }
    public int UnitOfMeasureId { get; set; }
    public string UnitOfMeasureCode { get; set; } = "PZA";
    public decimal UnitPrice { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal MaximumStock { get; set; }
    public bool RequiresReorder { get; set; }
    public string AdjustmentReason { get; set; } = string.Empty;
    public int? AuthorizedByEmployeeId { get; set; }
    public DateTime AdjustmentDateUtc { get; set; } = DateTime.UtcNow;
    public string CurrencyCode { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public string Status { get; set; } = "APLICADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
