using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Resumen de pendientes por usuario para alertas de bandeja (brwnotificaciones.aspx).
/// </summary>
public class PendingTaskNotificationSummaryRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public int PendingCount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string LinkUrl { get; set; } = string.Empty;
    public string ScreenCode { get; set; } = string.Empty;
    public string PriorityLevel { get; set; } = "MEDIA";
    public int SortOrder { get; set; }
    public DateTime CapturedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Solicitud y cola de obtención de telemetría MyScania por VIN y ventana de fechas (brwObtencionInformacionMyScania.aspx).
/// </summary>
public class MyScaniaInfoFetchQueueRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ScaniaUnitId { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public DateTime? StartDateUtc { get; set; }
    public DateTime? EndDateUtc { get; set; }
    public string QueueStatus { get; set; } = "DISPONIBLE";
    public string RequestedByUser { get; set; } = string.Empty;
    public DateTime? RequestedAtUtc { get; set; }
    public string? BatchToken { get; set; }
    public string? LastSyncResult { get; set; }
    public int TotalRecordsFetched { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Monitoreo y autorización escalonada por monto de órdenes de compra (brwOrdenCompraAutorizar.aspx).
/// </summary>
public class PurchaseOrderStaggeredApprovalRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PurchaseOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string BaseCode { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string GeneratedByUser { get; set; } = string.Empty;
    public string AssignedAuthorizerUser { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime? SentAtUtc { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string Status { get; set; } = "REGISTRADA";
    public decimal UnitImportAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool RequiresAmountPreAuth { get; set; }
    public bool CanRegisterStaggeredAuth { get; set; } = true;
    public bool CanDeauthorizeStaggered { get; set; }
    public bool ShowBaseAndAuthCols { get; set; }
    public bool ShowAuthDates { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Partidas de orden de compra para autorización consolidada y por usuario (brwOrdenCompraAutorizar2.aspx / Usuario.aspx).
/// </summary>
public class PurchaseOrderPartidaMonitorLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PurchaseOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public int LineNumber { get; set; } = 1;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierEmail { get; set; } = string.Empty;
    public string? AdditionalEmail { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string AssignedUser { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string Status { get; set; } = "REGISTRADA";
    public decimal OrderedQuantity { get; set; }
    public decimal DeliveredQuantity { get; set; }
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
