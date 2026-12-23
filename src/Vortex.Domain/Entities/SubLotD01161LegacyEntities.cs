using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Permisos de acceso a grupos de gráficas KPI por usuario (L848: brwGraficasPorGrupo.aspx).
/// </summary>
public class KpiChartGroupPermissionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string KpiChartCode { get; set; } = string.Empty;
    public string KpiChartTitle { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Resguardo y devolución parcial/total de herramientas asignadas a taller y operadores (L849: brwHerramienta.aspx).
/// </summary>
public class AssignedToolLoanRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public int ToolId { get; set; }
    public string ToolName { get; set; } = string.Empty;
    public string BitacoraFolio { get; set; } = string.Empty;
    public string TrailerNumber { get; set; } = string.Empty;
    public DateTime LoanDateUtc { get; set; }
    public decimal AssignedQty { get; set; }
    public decimal PendingReturnQty { get; set; }
    public int LastMovementType { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Seguimiento operativo y logístico histórico de bitácoras de viaje (L850–L851: brwHistorialBitacoras / Logistica).
/// </summary>
public class TripLogTrackingHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ChannelMode { get; set; } = "OPERATIVA";
    public string BitacoraFolio { get; set; } = string.Empty;
    public int AssignmentOrderId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public string TrailerNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string CorridorName { get; set; } = string.Empty;
    public string ContainerNumber { get; set; } = string.Empty;
    public string CartaPorteFolio { get; set; } = string.Empty;
    public string MovementType { get; set; } = "CARGADO";
    public bool IsCarrierOwned { get; set; }
    public bool IsLoading { get; set; }
    public bool IsUnloading { get; set; }
    public bool HasOrderEvidence { get; set; }
    public bool IsSettled { get; set; }
    public string Status { get; set; } = "EN_RUTA";
    public decimal OdometerKm { get; set; }
    public DateTime? RealDepartureUtc { get; set; }
    public DateTime? RealArrivalUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Historial de movimientos locales en patio e importes asociados (L852: brwHistorialMovimientosPatio.aspx).
/// </summary>
public class YardMovementHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public DateTime MovementDateUtc { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public string ContainerNumber { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string BusinessUnit { get; set; } = string.Empty;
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
/// Historial cronológico de coordenadas GPS e ignición por unidad/bitácora (L853: BrwHistorialPosiciones.aspx).
/// </summary>
public class GpsUnitPositionHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public int? BitacoraId { get; set; }
    public string? BitacoraFolio { get; set; }
    public DateTime PositionTimeUtc { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string IgnitionStatus { get; set; } = "ON";
    public decimal SpeedKmh { get; set; }
    public int HeadingDegrees { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
