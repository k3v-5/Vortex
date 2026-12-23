using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("PhysicalInspectionTireChecks", Schema = "Fleet")]
public class PhysicalInspectionTireCheck : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int PhysicalMechanicalInspectionId { get; set; }
    public int UnitId { get; set; }
    public int UnitRole { get; set; } = 1;
    public int Position { get; set; }
    public int TreadDepthMm { get; set; }
    public int? TireDamageId { get; set; }

    [MaxLength(120)]
    public string DamageDescription { get; set; } = string.Empty;

    public int? RimTypeId { get; set; }

    [MaxLength(80)]
    public string RimTypeName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
