using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo de tipos de reparación para talachas y auxilios llanteros en ruta
/// (<c>e_tipoReparacion_talachas</c>, <c>stp_tipoReparacionTalachas_List</c>).
/// </summary>
public class TirePatchRepairTypeCatalogItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DefaultCost { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Extensión 1:1 para paridad legacy de órdenes de talacha sobre <see cref="TireRoadsideEmergencyService"/>
/// (<c>abcTalachas.aspx</c>, tabla <c>e_talachas</c>: proveedor, operador, posición, evidencia y flags de reembolso/pago).
/// </summary>
public class TireRoadsideLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TireRoadsideEmergencyServiceId { get; set; }
    public TireRoadsideEmergencyService? TireRoadsideEmergencyService { get; set; }
    public int? SupplierId { get; set; }
    public int? OperatorId { get; set; }
    public int PositionNumber { get; set; } = 1;
    public int? RepairTypeCatalogId { get; set; }
    public TirePatchRepairTypeCatalogItem? RepairTypeCatalogItem { get; set; }
    public decimal Cost { get; set; }
    public string EvidenceFileName { get; set; } = string.Empty;
    public string EvidenceContentBase64 { get; set; } = string.Empty;
    public bool OperatorReimbursement { get; set; }
    public bool SupplierPayment { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
