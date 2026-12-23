using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.162 Entities (PARITY_MATRIX L854-L859)
// =================================================================================================

/// <summary>L854: Trazabilidad histórica de movimientos de unidades (brwHistorialTrazabilidadUnidades.aspx).</summary>
public class UnitTraceabilityMovementRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SourceMovementId { get; set; }
    public string ActionCategory { get; set; } = "BITACORA";
    public string UnitNumber { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public string UnitCategory { get; set; } = "TRACTO";
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public bool HasFollowUpObservations { get; set; }
    public string FollowUpPickerKey { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L855: Histórico de accesorios asignados a unidades (brwHistoricoAccesorios.aspx).</summary>
public class UnitAccessoryHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TransactionFolio { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string AccessoriesSummary { get; set; } = string.Empty;
    public DateTime AssignedDateUtc { get; set; } = DateTime.UtcNow;
    public string CreatedByUser { get; set; } = "SYSTEM";
    public string QrReportKey { get; set; } = "QrAccesoriosUnidades.rpt";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L856: Histórico de comprobantes de viáticos (brwHistoricoComprobantesViaticos.aspx).</summary>
public class TravelExpenseReceiptHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VoucherFolio { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime ReceiptDateUtc { get; set; } = DateTime.UtcNow;
    public string Concept { get; set; } = string.Empty;
    public decimal ReceiptAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L857: Histórico de entradas y ajustes de almacén (brwHistoricoEntradasAlmacen.aspx).</summary>
public class WarehouseStockEntryHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal StockBefore { get; set; }
    public decimal Quantity { get; set; }
    public decimal StockAfter { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime EntryDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "PENDIENTE";
    public string AuthorizedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L858: Histórico de calibraciones y suspensiones de remolque (brwhistoricosuspensionesremolque.aspx).</summary>
public class TrailerSuspensionHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string TrailerNumber { get; set; } = string.Empty;
    public string SuspensionType { get; set; } = "NEUMATICA";
    public decimal RideHeightTargetMm { get; set; } = 381m;
    public decimal RideHeightActualMm { get; set; } = 381m;
    public string AirBagCondition { get; set; } = "BUENA";
    public string ShockAbsorberStatus { get; set; } = "OPERATIVO";
    public decimal AxleAlignmentDeviationDegrees { get; set; }
    public string CalibratedBy { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "CALIBRADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L859: Autorización de incidencias Home Office (brwHomeOfficeAutoriza.aspx).</summary>
public class HomeOfficeAuthorizationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public string StartTime { get; set; } = "09:00";
    public string EndTime { get; set; } = "18:00";
    public decimal Hours { get; set; } = 8m;
    public bool SupervisorApproved { get; set; }
    public DateTime? SupervisorApprovedAtUtc { get; set; }
    public string? SupervisorApprovedBy { get; set; }
    public bool HrApproved { get; set; }
    public DateTime? HrApprovedAtUtc { get; set; }
    public string? HrApprovedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
