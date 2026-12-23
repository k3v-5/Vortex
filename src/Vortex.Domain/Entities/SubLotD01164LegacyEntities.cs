using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.164 Entities (PARITY_MATRIX L866-L871)
// =================================================================================================

/// <summary>L866: Inspecciones físico-mecánicas de frenos de aire (brwinspeccionesfrenosaire.aspx).</summary>
public class TrailerAirBrakeInspectionLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string TrailerNumber { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string InspectorName { get; set; } = string.Empty;
    public decimal StrokeMeasurementMmAxle1 { get; set; }
    public decimal StrokeMeasurementMmAxle2 { get; set; }
    public decimal LiningThicknessMmAxle1 { get; set; }
    public decimal LiningThicknessMmAxle2 { get; set; }
    public decimal AirPressureLeakPsiPerMin { get; set; }
    public bool Nom068Compliant { get; set; } = true;
    public string Verdict { get; set; } = "APROBADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L867: Inspección checklist físico-mecánica de unidades (brwinspeccionfisicomecanica.aspx).</summary>
public class ChecklistInspectionSummaryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InspectionFolio { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public int PassedItemsCount { get; set; }
    public int FailedItemsCount { get; set; }
    public string OverallVerdict { get; set; } = "APROBADO";
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L868: Seguimiento de inspección previa al viaje y generación de orden mixta en taller (brwInspeccionUnidadPreviaViaje.aspx).</summary>
public class PreTripInspectionFollowUpOrderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int InspectionId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public int OperatorId { get; set; }
    public int WorkshopId { get; set; } = 15;
    public string OrderType { get; set; } = "MIXTA";
    public string SelectedConceptHeaders { get; set; } = string.Empty;
    public string GeneratedMaintenanceOrderFolio { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = "PENDIENTE";
    public int TaskDisablingStatus { get; set; } = 1;
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L869: Inventario de termógrafos y equipos refrigerados (brwinventariotermografos.aspx).</summary>
public class ReeferThermographInventoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EquipmentCode { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Brand { get; set; } = "THERMO_KING";
    public string Model { get; set; } = string.Empty;
    public string AssignedTrailerEconomicNumber { get; set; } = string.Empty;
    public int SupportedZonesCount { get; set; } = 1;
    public decimal EngineHoursAccumulated { get; set; }
    public decimal AuxiliaryTankCapacityLiters { get; set; }
    public string OperationalStatus { get; set; } = "OPERATIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L870: Inventario y puntos de reorden de uniformes en patio (brwinventariouniformespatio.aspx).</summary>
public class YardUniformInventoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "EPP";
    public string StandardNorm { get; set; } = "STPS";
    public string YardLocation { get; set; } = string.Empty;
    public decimal StockQuantity { get; set; }
    public decimal ReorderPoint { get; set; }
    public decimal UnitCost { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L871: Kardex de movimientos por producto y almacén (BrwKardexProducto.aspx).</summary>
public class WarehouseProductKardexRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string MovementType { get; set; } = "ENTRADA";
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public decimal StockBefore { get; set; }
    public decimal QuantityDelta { get; set; }
    public decimal StockAfter { get; set; }
    public decimal UnitCost { get; set; }
    public string ReferenceFolio { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
