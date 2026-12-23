using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Asignación de amarres de carga en bitácoras/órdenes de viaje a trabajadores (dbo.r_AmarresBitacora / brwAsignacionAmarresBitacoras.aspx).
/// </summary>
public class CargoLashingAssignmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AssignmentOrderId { get; set; }
    public int WorkerId { get; set; }
    public DateTime LashingDateUtc { get; set; }
    public string LashingType { get; set; } = "FechaAmarre";
    public decimal DiurnoFactor { get; set; }
    public decimal NocturnoFactor { get; set; }
    public bool HasMealAllowance { get; set; }
    public bool IsForeignTrip { get; set; }
    public bool IsHolidayTrip { get; set; }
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
/// Asignación y conciliación de casetas de peaje por viaje/bitácora (dbo.e_BitacoraCasetas / brwAsignacionDetalleReadOnly.aspx).
/// </summary>
public class TripTollBoothAssignmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AssignmentOrderId { get; set; }
    public int? RouteLegId { get; set; }
    public string? RouteLegName { get; set; }
    public int TollBoothId { get; set; }
    public string TollBoothName { get; set; } = string.Empty;
    public string? CrossingType { get; set; }
    public decimal Amount { get; set; }
    public bool HasAgreement { get; set; }
    public bool IsReconciled { get; set; }
    public int SortOrder { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public DateTime? ValidatedAtUtc { get; set; }
    public string? ValidatedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación de unidades asignadas a grupos operativos de flota (dbo.r_GruposUnidades_Unidades / brwAsignacionUnidadesGrupo.aspx).
/// </summary>
public class FleetUnitGroupLinkRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int GroupId { get; set; }
    public int UnitId { get; set; }
    public string? UnitEconomicNumber { get; set; }
    public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;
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
/// Auditoría de rendimiento, variaciones y deducciones de combustible en liquidaciones de viaje (dbo.e_AuditoriaCombustible / brwauditoriacombustible.aspx).
/// </summary>
public class FuelTripAuditRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SettlementId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public decimal TotalKmTraveled { get; set; }
    public decimal TotalLitersLoaded { get; set; }
    public decimal ActualEfficiencyKmPerLiter { get; set; }
    public decimal TargetEfficiencyKmPerLiter { get; set; }
    public decimal EfficiencyVariancePercent { get; set; }
    public decimal FuelDeductionAmount { get; set; }
    public decimal FuelBonusAmount { get; set; }
    public string AuditStatus { get; set; } = "VERDE";
    public DateTime? AuditedAtUtc { get; set; }
    public string? AuditedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
