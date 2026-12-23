using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("SpecialRouteLegacyExtensions", Schema = "SpecializedDispatch")]
public class SpecialRouteLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SpecialRouteId { get; set; }
    public SpecialRoute? SpecialRoute { get; set; }

    public bool IsDefault { get; set; }
    public int OriginLocalityId { get; set; }
    [MaxLength(150)]
    public string OriginLocalityName { get; set; } = string.Empty;
    public int DestinationLocalityId { get; set; }
    [MaxLength(150)]
    public string DestinationLocalityName { get; set; } = string.Empty;

    public decimal NormalExpense { get; set; }
    public decimal FullExpense { get; set; }
    public bool IsReturnDefault { get; set; }
    public decimal ExtraDieselKm { get; set; }
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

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

[Table("SpecialRouteSegmentLegacyLinks", Schema = "SpecializedDispatch")]
public class SpecialRouteSegmentLegacyLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SpecialRouteId { get; set; }
    public SpecialRoute? SpecialRoute { get; set; }

    public int SegmentId { get; set; }
    [MaxLength(200)]
    public string SegmentName { get; set; } = string.Empty;
    [MaxLength(30)]
    public string MovementType { get; set; } = "CARGADO";

    public decimal DistanceKm { get; set; }
    public int TollBoothCount { get; set; }
    public decimal Axles2Cost { get; set; }
    public decimal Axles3Cost { get; set; }
    public decimal Axles5Cost { get; set; }
    public decimal Axles6Cost { get; set; }
    public decimal Axles7Cost { get; set; }
    public decimal CashTollCost { get; set; }
    public decimal AgreementTollCost { get; set; }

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

[Table("MasterRouteLegacyExtensions", Schema = "Fleet")]
public class MasterRouteLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MasterRouteId { get; set; }
    public MasterRoute? MasterRoute { get; set; }

    public int BaseId { get; set; }
    [MaxLength(150)]
    public string BaseName { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public decimal NormalExpense { get; set; }
    public decimal FullExpense { get; set; }
    public bool IsReturnDefault { get; set; }
    [MaxLength(10)]
    public string RouteVersion { get; set; } = "V1";
    [MaxLength(500)]
    public string LegacyNote { get; set; } = string.Empty;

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

[Table("MasterRouteSegmentLegacyLinks", Schema = "Fleet")]
public class MasterRouteSegmentLegacyLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MasterRouteId { get; set; }
    public MasterRoute? MasterRoute { get; set; }

    public int SegmentId { get; set; }
    [MaxLength(200)]
    public string SegmentName { get; set; } = string.Empty;
    [MaxLength(30)]
    public string MovementType { get; set; } = "CARGADO";
    public int SequenceOrder { get; set; } = 1;
    public decimal DistanceKm { get; set; }
    public int TollBoothCount { get; set; }
    public decimal TollCostSingle { get; set; }
    public decimal TollCostFull { get; set; }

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
