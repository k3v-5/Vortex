using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Extensión operativa 1:1 para tramos carreteros completos (<c>abcTramos.aspx</c> / <c>abcTramosCompleta.aspx</c>).
/// </summary>
[Table("RouteLegLegacyExtensions", Schema = "Fleet")]
public class RouteLegLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RouteLegId { get; set; }

    [MaxLength(80)]
    public string? GroupName { get; set; }

    [Required]
    [MaxLength(30)]
    public string RouteStrategyType { get; set; } = "practical";

    [MaxLength(50)]
    public string? VehicleAssetType { get; set; }

    [MaxLength(30)]
    public string? SctConfigurationCode { get; set; }

    public int SctAxleCount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DistanceMiles { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal TransitTimeHours { get; set; }

    [Required]
    [MaxLength(30)]
    public string MovementType { get; set; } = "CARGADO";

    public int? OperatorCostCategoryId { get; set; }

    [MaxLength(30)]
    public string DriverPayType { get; set; } = "POR_KILOMETRO";

    [Column(TypeName = "decimal(18, 4)")]
    public decimal DriverPayRateAmount { get; set; }

    [Required]
    [MaxLength(10)]
    public string DriverPayCurrency { get; set; } = "MXN";

    [Column(TypeName = "decimal(18, 4)")]
    public decimal FuelYieldParam { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal CityFuelYieldParam { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal HighwayFuelYieldParam { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal FuelCostPerLiter { get; set; }

    [Column(TypeName = "decimal(18, 6)")]
    public decimal ExchangeRate { get; set; } = 1m;

    [Column(TypeName = "decimal(9, 6)")]
    public decimal OriginLatitude { get; set; }

    [Column(TypeName = "decimal(9, 6)")]
    public decimal OriginLongitude { get; set; }

    [Column(TypeName = "decimal(9, 6)")]
    public decimal DestinationLatitude { get; set; }

    [Column(TypeName = "decimal(9, 6)")]
    public decimal DestinationLongitude { get; set; }

    [MaxLength(30)]
    public string? SatProductServiceCode { get; set; }

    public bool ContainsHazardousMaterial { get; set; }
    public bool IsReeferRequired { get; set; }
    public bool IsReturnLeg { get; set; }
    public bool IsCriticalRoute { get; set; }
    public bool IsTollFreeLeg { get; set; }
    public bool IsAuthorized { get; set; } = true;
    public bool GeneratedFromCompleteScreen { get; set; }

    [MaxLength(4000)]
    public string? EncodedPolyline { get; set; }

    [MaxLength(4000)]
    public string? WaypointsJson { get; set; }

    public int? SourceClonedLegId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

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
/// Matriz de tarifas de pago al operador por tramo (legacy <c>e_TipoPagoTramo</c>, <c>stp_PagoTramo_insert_v6</c>).
/// </summary>
[Table("RouteLegOperatorPayRates", Schema = "Fleet")]
public class RouteLegOperatorPayRate : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RouteLegId { get; set; }

    public int? SubWorkerTypeId { get; set; }

    [MaxLength(80)]
    public string SubWorkerTypeName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string OperatorLicenseType { get; set; } = string.Empty;

    [MaxLength(100)]
    public string UnitSubType { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string MovementType { get; set; } = "CARGADO";

    [Required]
    [MaxLength(50)]
    public string LegMovementType { get; set; } = "NORMAL";

    public int? MovementClassificationId { get; set; }
    public int? CustomerId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal PaymentAmount { get; set; }

    [Column(TypeName = "decimal(8, 4)")]
    public decimal PaymentPercentage { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal FreightRate { get; set; }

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
/// Casetas de peaje ordenadas por tramo carretero (<c>stp_TramoCaseta_insert_v1</c> / <c>stp_Set_CasetasTramoCompleto_v3</c>).
/// </summary>
[Table("RouteLegTollBoothLinks", Schema = "Fleet")]
public class RouteLegTollBoothLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RouteLegId { get; set; }

    public int? TollBoothCatalogId { get; set; }

    [Required]
    [MaxLength(150)]
    public string BoothName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? HighwayName { get; set; }

    [MaxLength(80)]
    public string? StateName { get; set; }

    [MaxLength(10)]
    public string CountryCode { get; set; } = "MEX";

    public int AxleCount { get; set; } = 5;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TagOrAgreedCost { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CashCost { get; set; }

    public bool UsesCashFallback { get; set; }
    public bool IsAgreed { get; set; }
    public int SequenceOrder { get; set; } = 1;

    [MaxLength(40)]
    public string RoutingProvider { get; set; } = "tollguru";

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
