using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Extensión 1:1 sobre TireLifecycleInspection para paridad con abcInspeccionLlantas.aspx.cs
/// (stp_Inspecciones_Llantas_Guarda_v3, stp_Asignacion_Llantas_Asignar_v4, stp_Asignacion_Llantas_Desasignar_v3).
/// </summary>
public class TireInspectionLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TireLifecycleInspectionId { get; set; }
    public TireLifecycleInspection? TireLifecycleInspection { get; set; }

    public string MovementType { get; set; } = "INSPECCION";
    public int? BranchId { get; set; }
    public int? WarehouseId { get; set; }
    public int PositionNumber { get; set; }
    public decimal DepthValue { get; set; }
    public decimal UnitOdometerKm { get; set; }
    public decimal TireOdometerKm { get; set; }
    public decimal KilometersTraveled { get; set; }
    public int? InspectorEmployeeId { get; set; }
    public int? OperatorEmployeeId { get; set; }
    public int? ProviderId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public DateTime? AssignmentDateUtc { get; set; }
    public string LegacyStatus { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de actividades por formato de inspección física/previa viaje
/// (stp_FormatoInspeccion_UnidadesPreviaViaje_List, Formato 3).
/// </summary>
public class PhysicalInspectionFormatActivity : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FormatNumber { get; set; } = 3;
    public int SequenceOrder { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string CategoryCode { get; set; } = "PREVIA_VIAJE";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Extensión 1:1 sobre PreTripInspectionRecord para paridad con abcInspeccionUnidadPreviaViaje.aspx.cs
/// (stp_Inspeccion_UnidadesPreviaViaje_Insert, _Update y cálculo statusReg 0/1/2).
/// </summary>
public class PreTripInspectionLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PreTripInspectionRecordId { get; set; }
    public PreTripInspectionRecord? PreTripInspectionRecord { get; set; }

    public int FormatNumber { get; set; } = 3;
    public int LegacyStatusReg { get; set; }
    public string SemaphoreChoice { get; set; } = "VERDE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Extensión 1:1 sobre MaintenanceTaskRequiredSupply para paridad con abcInsumos.aspx.cs
/// (stp_mtto_Tareas_Insumo_Insert y stp_Mtto_Tareas_InsumosDetalle_Cancela).
/// </summary>
public class MaintenanceTaskSupplyLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MaintenanceTaskRequiredSupplyId { get; set; }
    public MaintenanceTaskRequiredSupply? MaintenanceTaskRequiredSupply { get; set; }

    public int PartId { get; set; }
    public int MeasurementUnitId { get; set; }
    public bool IsCanceled { get; set; }
    public DateTime? CanceledAtUtc { get; set; }
    public string? CanceledBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
