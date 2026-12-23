using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("EquipmentToolHandovers", Schema = "EquipmentChecklist")]
public class EquipmentToolHandover : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int InspectionFormatId { get; set; } = 1;
    public int UnitId { get; set; }

    [Required]
    [MaxLength(50)]
    public string UnitEconomicNumber { get; set; } = string.Empty;

    [MaxLength(30)]
    public string FrontPlateNumber { get; set; } = string.Empty;

    public int? Trailer1Id { get; set; }

    [MaxLength(50)]
    public string? Trailer1Number { get; set; }

    public int? Trailer2Id { get; set; }

    [MaxLength(50)]
    public string? Trailer2Number { get; set; }

    public int OperatorId { get; set; }

    [Required]
    [MaxLength(150)]
    public string OperatorName { get; set; } = string.Empty;

    public int OperatorType { get; set; } = 1;
    public int OperatingBaseId { get; set; }

    [MaxLength(120)]
    public string OperatingBaseName { get; set; } = string.Empty;

    public int AdministratorId { get; set; }

    [MaxLength(150)]
    public string AdministratorName { get; set; } = string.Empty;

    public DateTime HandoverDateUtc { get; set; } = DateTime.UtcNow;
    public decimal OdometerKm { get; set; }
    public decimal FuelLevelPercentage { get; set; }

    [MaxLength(1000)]
    public string ExteriorObservations { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string InteriorObservations { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string EngineToolObservations { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public ICollection<EquipmentToolHandoverDetail> Details { get; set; } = new List<EquipmentToolHandoverDetail>();
    public ICollection<EquipmentToolHandoverTire> Tires { get; set; } = new List<EquipmentToolHandoverTire>();
    public ICollection<EquipmentToolHandoverAttachment> Attachments { get; set; } = new List<EquipmentToolHandoverAttachment>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("EquipmentToolHandoverDetails", Schema = "EquipmentChecklist")]
public class EquipmentToolHandoverDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EquipmentToolHandoverId { get; set; }
    public EquipmentToolHandover? Handover { get; set; }

    public int InspectionFormatId { get; set; } = 1;
    public int ToolItemId { get; set; }

    [Required]
    [MaxLength(200)]
    public string ToolName { get; set; } = string.Empty;

    public int SectionNumber { get; set; } = 1;
    public bool IsGoodCondition { get; set; }
    public bool IsBadCondition { get; set; }

    [MaxLength(500)]
    public string Observations { get; set; } = string.Empty;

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

[Table("EquipmentToolHandoverTires", Schema = "EquipmentChecklist")]
public class EquipmentToolHandoverTire : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EquipmentToolHandoverId { get; set; }
    public EquipmentToolHandover? Handover { get; set; }

    public int UnitId { get; set; }
    public int UnitRole { get; set; } = 1;
    public int Position { get; set; }

    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(60)]
    public string EconomicCode { get; set; } = string.Empty;

    [MaxLength(40)]
    public string OriginalDepth { get; set; } = string.Empty;

    [MaxLength(40)]
    public string RetreadedDepth { get; set; } = string.Empty;

    [MaxLength(40)]
    public string LifeCode { get; set; } = string.Empty;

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

[Table("EquipmentToolHandoverAttachments", Schema = "EquipmentChecklist")]
public class EquipmentToolHandoverAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int EquipmentToolHandoverId { get; set; }
    public EquipmentToolHandover? Handover { get; set; }

    public int InspectionItemId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ContentType { get; set; } = "image/jpeg";

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    [Required]
    [MaxLength(128)]
    public string ContentHashSha256 { get; set; } = string.Empty;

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
