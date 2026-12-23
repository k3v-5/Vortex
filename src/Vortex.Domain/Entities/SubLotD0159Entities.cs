using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Categorías de ingresos para proyección de flujo de efectivo.
/// Paridad 1:1 con abcIngresosFlujoEfectivo.aspx y stp_IngresosFlujoEfectivo_Select / Guarda / Elimina.
/// </summary>
public class CashFlowIncomeCategoryRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Estatus { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Extensión 1:1 sobre TrailerInterchangeRecord para paridad con abcInspeccionCaja.aspx.cs
/// (stp_Get_InspeccionCaja, stp_Set_IntercambiosCaja, stp_Delete_IntercambiosCaja).
/// </summary>
public class TrailerBoxInspectionLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TrailerInterchangeRecordId { get; set; }
    public TrailerInterchangeRecord? TrailerInterchangeRecord { get; set; }

    public string LegacyStatus { get; set; } = "ACTIVO";
    public string DirectionType { get; set; } = "ENTRADA";
    public int? BeneficiaryClientId { get; set; }
    public string BeneficiaryClientName { get; set; } = string.Empty;
    public int? TractorUnitId { get; set; }
    public int? TrailerUnitId { get; set; }
    public string TrailerBrand { get; set; } = string.Empty;
    public string TrailerSerialNumber { get; set; } = string.Empty;
    public string SealCode { get; set; } = string.Empty;
    public decimal MileageKm { get; set; }
    public decimal FuelLevel { get; set; }
    public decimal ThermoKingHours { get; set; }
    public decimal ThermoKingTemperature { get; set; }
    public DateTime InspectionDateTimeUtc { get; set; } = DateTime.UtcNow;
    public string GeneralComments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Inspección de llantas por posición (1..8) ligada a un intercambio de caja (stp_Set_InspeccionLlantas).
/// </summary>
public class TrailerBoxInspectionTireItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TrailerInterchangeRecordId { get; set; }
    public TrailerInterchangeRecord? TrailerInterchangeRecord { get; set; }

    public int PositionNumber { get; set; }
    public int? TireBrandId { get; set; }
    public string TireBrandName { get; set; } = string.Empty;
    public int? TireSizeId { get; set; }
    public string TireSizeCode { get; set; } = string.Empty;
    public decimal TreadDepthMm { get; set; }
    public decimal PressurePsi { get; set; }
    public string RimType { get; set; } = string.Empty;
    public bool HasDamage { get; set; }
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
/// Slots visuales de daños y fotografías en 5 caras x 4 posiciones de abcInspeccionCaja.aspx
/// (IZQ/DER/VDEL/VTRA/VINT posiciones 1..4 y stp_Delete_DocumentosInspeccion).
/// </summary>
public class TrailerBoxInspectionSlotMediaItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TrailerInterchangeRecordId { get; set; }
    public TrailerInterchangeRecord? TrailerInterchangeRecord { get; set; }

    public string SectionReference { get; set; } = "IZQ";
    public int PositionNumber { get; set; } = 1;
    public int? DamageTypeId { get; set; }
    public string DamageTypeName { get; set; } = string.Empty;
    public string ImageContentOrUrl { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
