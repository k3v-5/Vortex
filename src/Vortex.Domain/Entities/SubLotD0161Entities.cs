using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Extensión 1:1 sobre MaintenanceTaskRequiredSupply para paridad con abcInsumosTarea.aspx.cs
/// (stp_mtto_TareasAccionesDetalle_Select, stp_mtto_Tareas_InsumosDetalle_Insert, stp_Mtto_Tareas_InsumosDetalle_Cancela).
/// </summary>
public class MaintenanceTaskActionSupplyLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MaintenanceTaskRequiredSupplyId { get; set; }
    public MaintenanceTaskRequiredSupply? MaintenanceTaskRequiredSupply { get; set; }

    public int ActionTaskId { get; set; }
    public string TaskGroupName { get; set; } = string.Empty;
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

/// <summary>
/// Catálogo dinámico de tamaños, tipos de viaje y subestatus de contenedor
/// (stp_Select_TamanoContenedor, stp_Select_TipoViaje, stp_Select_subestatus_contenedor).
/// </summary>
public class ContainerLegacyCatalogEntry : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CatalogType { get; set; } = string.Empty; // SIZE, TRIP_TYPE, SUB_STATUS
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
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
/// Extensión 1:1 sobre YardContainerInventory para paridad con abcInventarioContenedores.aspx.cs
/// (stp_insert_inventariocontenedor_V2, stp_consulta_inventariocontenedores_2, stp_inventariocontenedores_updatefecha).
/// </summary>
public class ContainerInventoryLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardContainerInventoryId { get; set; }
    public YardContainerInventory? YardContainerInventory { get; set; }

    public int? UnitReceiveId { get; set; }
    public string UnitReceiveNumber { get; set; } = string.Empty;
    public int? DeliveryUnitId { get; set; }
    public string DeliveryUnitNumber { get; set; } = string.Empty;
    public int? ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int? SubClientId { get; set; }
    public string SubClientName { get; set; } = string.Empty;
    public string CpFolio { get; set; } = string.Empty;
    public string TripType { get; set; } = string.Empty;
    public string BookingReference { get; set; } = string.Empty;
    public string SealCode { get; set; } = string.Empty;
    public string OriginLocality { get; set; } = string.Empty;
    public string SubStatus { get; set; } = string.Empty;
    public bool IsDelivery { get; set; }
    public string ContainerSize { get; set; } = string.Empty;
    public string MeasureType { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public DateTime? ArrivalDateUtc { get; set; }
    public DateTime? ManeuverRequestDateUtc { get; set; }
    public DateTime? ManeuverPerceptionDateUtc { get; set; }
    public DateTime? AppointmentTimeUtc { get; set; }
    public DateTime? DischargeDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Adjuntos de entrega/recepción de contenedor
/// (stp_InventarioContenedoresArchivosAdjuntosConsulta, stp_InventarioContenedoresArchivosAdjuntosElimina).
/// </summary>
public class ContainerInventoryAttachment : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardContainerInventoryId { get; set; }
    public YardContainerInventory? YardContainerInventory { get; set; }

    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public long SizeBytes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de tipos de trabajador aplicables a items de checklist de requisición de personal
/// (stp_ItemsTiposTrabajador_RequisicionPersonal_List).
/// </summary>
public class RequisitionChecklistWorkerTypeCatalog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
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
/// Extensión 1:1 sobre RequisitionChecklistItem para paridad con abcItemsChkListDocumentacionReqPersonal.aspx.cs.
/// </summary>
public class RequisitionChecklistItemLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RequisitionChecklistItemId { get; set; }
    public RequisitionChecklistItem? RequisitionChecklistItem { get; set; }

    public int ApplicabilityTypeId { get; set; }
    public string ApplicabilityName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo dinámico de semanas calendario para captura de kilómetros semanales
/// (stp_List_Semanas_KmsSemanales).
/// </summary>
public class WeeklyCalendarWeekCatalog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CalendarYear { get; set; }
    public int WeekNumber { get; set; }
    public string Label { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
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
/// Extensión 1:1 sobre WeeklyKilometerLog para enlace con calendario semanal de abcKilometrosSemanales.aspx.cs.
/// </summary>
public class WeeklyKilometerLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WeeklyKilometerLogId { get; set; }
    public WeeklyKilometerLog? WeeklyKilometerLog { get; set; }

    public int WeekCatalogId { get; set; }
    public string WeekLabel { get; set; } = string.Empty;
    public DateTime WeekStartDateUtc { get; set; }
    public DateTime WeekEndDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
