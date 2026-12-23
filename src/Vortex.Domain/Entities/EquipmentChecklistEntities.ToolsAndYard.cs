using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("WorkshopToolItems", Schema = "EquipmentChecklist")]
public class WorkshopToolItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string ToolCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string SerialNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Model { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string ToolType { get; set; } = "PNEUMATIC"; 

    public decimal AcquisitionCostMxn { get; set; } = 0m;
    public bool RequiresCalibration { get; set; } = false;
    public DateTime? LastCalibrationUtc { get; set; }
    public DateTime? NextCalibrationDueUtc { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "AVAILABLE"; 

    [MaxLength(100)]
    public string CurrentLocationOrBay { get; set; } = "Almacén Central de Herramientas";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("ToolAssignmentRecords", Schema = "EquipmentChecklist")]
public class ToolAssignmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    public int ToolId { get; set; }

    [Required]
    [MaxLength(100)]
    public string AssignedToTechnician { get; set; } = string.Empty;

    public DateTime HandoverDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpectedReturnDateUtc { get; set; } = DateTime.UtcNow.AddDays(1);
    public DateTime? ActualReturnDateUtc { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "ACTIVE"; 

    [MaxLength(500)]
    public string HandoverCondition { get; set; } = "Óptimas condiciones operativas";

    [MaxLength(500)]
    public string ReturnCondition { get; set; } = string.Empty;

    [MaxLength(100)]
    public string SupervisedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("YardContainerInventories", Schema = "EquipmentChecklist")]
public class YardContainerInventory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(20)]
    public string ContainerNumber { get; set; } = string.Empty; 

    [Required]
    [MaxLength(50)]
    public string ContainerType { get; set; } = "DRY_40"; 

    [MaxLength(100)]
    public string ShippingLineOwner { get; set; } = string.Empty; 

    public DateTime EntryDateUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(50)]
    public string EntryCondition { get; set; } = "GOOD"; 

    public bool HasStructuralDamage { get; set; } = false;

    [MaxLength(500)]
    public string DamageDescription { get; set; } = string.Empty;

    [MaxLength(100)]
    public string YardBayLocation { get; set; } = "PATIO-ZONA-A1";

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "AVAILABLE"; 

    [MaxLength(100)]
    public string InspectedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("ServiceRequestTickets", Schema = "EquipmentChecklist")]
public class ServiceRequestTicket : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Folio { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string EquipmentEconomicNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ServiceCategory { get; set; } = "MECHANICAL_BREAKDOWN"; 

    [Required]
    [MaxLength(1000)]
    public string FailureDescription { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ReportedBy { get; set; } = string.Empty;

    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(50)]
    public string Priority { get; set; } = "HIGH"; 

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "PENDING"; 

    [MaxLength(150)]
    public string CurrentLocationOrKm { get; set; } = string.Empty;

    public int? LinkedWorkOrderId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("AssemblyPreparationBundles", Schema = "EquipmentChecklist")]
public class AssemblyPreparationBundle : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string BundleCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ComponentType { get; set; } = "TRANSMISSION"; 

    public decimal TotalCostMxn { get; set; } = 0m;
    public int PiecesCount { get; set; } = 1;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "READY_FOR_INSTALL"; 

    [MaxLength(100)]
    public string PreparedByTechnician { get; set; } = string.Empty;

    public DateTime PreparedDateUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(1000)]
    public string TechnicalSpecifications { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
