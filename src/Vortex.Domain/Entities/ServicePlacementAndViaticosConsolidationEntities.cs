using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo de subtipos de unidades disponibles para solicitudes de servicio (<c>e_SubTipoUnidades</c>).
/// </summary>
[Table("FleetUnitSubTypeCatalogItems", Schema = "Fleet")]
public class FleetUnitSubTypeCatalogItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int VehicleLoadCapacity { get; set; }
    public int? SubTypeClassId { get; set; }

    [MaxLength(100)]
    public string SubTypeClassName { get; set; } = string.Empty;

    public bool IsRefrigerated { get; set; }
    public bool ShowInServiceRequest { get; set; } = true;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de líneas de caja/remolque (<c>e_lineaCaja</c>).
/// </summary>
[Table("TrailerBoxLineCatalogItems", Schema = "Fleet")]
public class TrailerBoxLineCatalogItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Solicitud de colocación de servicio/remolque (<c>abcSolicitudesServicio.aspx</c>, <c>e_SolicitudesServicio</c>).
/// </summary>
[Table("ServicePlacementRequests", Schema = "Workshop")]
public class ServicePlacementRequest : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Folio { get; set; } = string.Empty;

    public DateTime PlacementDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PlacedAtUtc { get; set; }

    [MaxLength(100)]
    public string? PlacedBy { get; set; }

    [Required]
    [MaxLength(50)]
    public string EquipmentRequired { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string RequestedBy { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ContainerLine { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Observations { get; set; } = string.Empty;

    public int PlacementLocationId { get; set; }

    [MaxLength(150)]
    public string PlacementLocationName { get; set; } = string.Empty;

    public int? TrailerId { get; set; }

    [MaxLength(50)]
    public string TrailerEconomicNumber { get; set; } = string.Empty;

    public int? ClientId { get; set; }
    public int? DestinationId { get; set; }
    public int? ShippingOrderId { get; set; }
    public int? TrailerOriginId { get; set; }
    public int? TransferProviderId { get; set; }
    public int? ReplicatedFromRequestId { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "REGISTRADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Concepto y tabulador diario por tipo de aplicación para cálculo automático de viáticos
/// (<c>usp_Fleet_Drivertraveladvance_Update</c> / <c>stp_ActualizaSaldoSolicitadoViatico</c>).
/// </summary>
[Table("TravelAllowanceRateScheduleItems", Schema = "DriverTravelExpenses")]
public class TravelAllowanceRateScheduleItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string ConceptCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string ConceptName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string ApplicationType { get; set; } = "DIARIO";

    [Required]
    [MaxLength(10)]
    public string RateType { get; set; } = "A";

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DailyAmount { get; set; }

    public DateTime EffectiveDateUtc { get; set; } = DateTime.UtcNow.AddYears(1);
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Desglose calculado por concepto de viático asociado a una solicitud <c>DriverTravelAdvance</c>.
/// </summary>
[Table("DriverTravelAdvanceAllowanceLines", Schema = "DriverTravelExpenses")]
public class DriverTravelAdvanceAllowanceLine : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DriverTravelAdvanceId { get; set; }
    public DriverTravelAdvance? DriverTravelAdvance { get; set; }

    public int? AllowanceRateScheduleItemId { get; set; }

    [Required]
    [MaxLength(120)]
    public string ConceptName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string ApplicationType { get; set; } = "DIARIO";

    [Required]
    [MaxLength(10)]
    public string RateType { get; set; } = "A";

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitRateAmount { get; set; }

    public int MultiplierDays { get; set; } = 1;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal LineAmount { get; set; }

    public DateTime EffectiveDateUtc { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Vínculo persistido de unión entre solicitudes de viáticos pendientes de comprobación
/// (<c>abcsolicitudviaticosunir.aspx</c> / <c>stp_Solicitud_Viaticos_GuardarUnionEntresolicitudes</c>).
/// </summary>
[Table("DriverTravelConsolidationLinks", Schema = "DriverTravelExpenses")]
public class DriverTravelConsolidationLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MasterAdvanceId { get; set; }
    public DriverTravelAdvance? MasterAdvance { get; set; }

    public int JoinedAdvanceId { get; set; }
    public DriverTravelAdvance? JoinedAdvance { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal JoinedRequestedAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal JoinedAuthorizedAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal JoinedDisbursedAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal JoinedVerifiedAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal JoinedBalanceAmount { get; set; }

    [MaxLength(400)]
    public string Notes { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
