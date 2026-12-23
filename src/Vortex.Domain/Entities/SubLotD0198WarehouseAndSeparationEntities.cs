using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Encabezado de solicitud interna de almacén (<c>abcSolicitudAlmacen.aspx</c>, tabla <c>e_SolicitudAlmacen</c>).
/// </summary>
public class WarehouseSupplyRequestLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? WarehouseRequisitionId { get; set; }
    public int? MaintenanceOrderDetailId { get; set; }
    public int RequesterId { get; set; }
    public string DestinationType { get; set; } = "TRABAJADOR";
    public int DestinationId { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime RequiredDateUtc { get; set; } = DateTime.UtcNow;
    public string Currency { get; set; } = "MXN";
    public int? EmployeeId { get; set; }
    public int? AppointmentConfirmationId { get; set; }
    public string RequestStatus { get; set; } = "REGISTRADA";
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Partida de solicitud interna de almacén con soporte de catálogo o descripción libre (<c>SIN ARTICULO</c>, tabla <c>e_SolicitudAlmacenDetalle</c>).
/// </summary>
public class WarehouseSupplyRequestDetailLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SupplyRequestId { get; set; }
    public int? PartItemId { get; set; }
    public int? WarehouseId { get; set; }
    public int? PurchaseOrderId { get; set; }
    public int? UnitOfMeasureId { get; set; }
    public int? KitId { get; set; }
    public decimal Quantity { get; set; }
    public decimal DispatchedQuantity { get; set; }
    public string PersonalDescription { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public string CancellationComments { get; set; } = string.Empty;
    public string AuthorizationComments { get; set; } = string.Empty;
    public string DetailStatus { get; set; } = "REGISTRADA";
    public string RecoveryStatus { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Solicitud formal de baja de trabajador vinculando solicitante y empleado (<c>abcsolicitudbaja.aspx</c>, tabla <c>e_BajaTrabajadores</c>).
/// </summary>
public class EmployeeSeparationRequestLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? EmployeeTerminationRequestId { get; set; }
    public int RequesterEmployeeId { get; set; }
    public string RequesterEmployeeName { get; set; } = string.Empty;
    public int TargetEmployeeId { get; set; }
    public string TargetEmployeeName { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public string RequestStatus { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
