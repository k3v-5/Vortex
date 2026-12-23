using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("EquipmentChecklistTemplates", Schema = "EquipmentChecklist")]
public class EquipmentChecklistTemplate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string EquipmentType { get; set; } = "TRACTOR"; 

    [MaxLength(100)]
    public string Category { get; set; } = "PRE_TRIP"; 

    public int VersionNumber { get; set; } = 1;

    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    public string SectionsJson { get; set; } = "[]";

    public bool IsActive { get; set; } = true;
    public bool RequiresSupervisorSign { get; set; } = true;
    public int EstimatedDurationMinutes { get; set; } = 25;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("EquipmentChecklistExecutions", Schema = "EquipmentChecklist")]
public class EquipmentChecklistExecution : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Folio { get; set; } = string.Empty;

    public int TemplateId { get; set; }

    [Required]
    [MaxLength(50)]
    public string EquipmentEconomicNumber { get; set; } = string.Empty;

    [MaxLength(50)]
    public string EquipmentType { get; set; } = "TRACTOR";

    [Required]
    [MaxLength(100)]
    public string InspectorName { get; set; } = string.Empty;

    public DateTime ExecutionDateUtc { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "IN_PROGRESS"; 

    public decimal ScorePercentage { get; set; } = 100.0m;
    public int TotalItemsChecked { get; set; }
    public int TotalDefectsFound { get; set; }

    [MaxLength(100)]
    public string LocationYardOrBase { get; set; } = string.Empty;

    public string AnswersJson { get; set; } = "{}";

    [MaxLength(256)]
    public string InspectorDigitalSignature { get; set; } = string.Empty;

    [MaxLength(256)]
    public string SupervisorDigitalSignature { get; set; } = string.Empty;

    public DateTime? ApprovedAtUtc { get; set; }

    [MaxLength(100)]
    public string ApprovedBy { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string GeneralNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("EquipmentActionPlans", Schema = "EquipmentChecklist")]
public class EquipmentActionPlan : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Folio { get; set; } = string.Empty;

    public int ExecutionId { get; set; }

    [Required]
    [MaxLength(50)]
    public string EquipmentEconomicNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Severity { get; set; } = "HIGH"; 

    [Required]
    [MaxLength(250)]
    public string RootCause { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string CorrectiveAction { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string AssignedToTechnician { get; set; } = string.Empty;

    public DateTime TargetCompletionDateUtc { get; set; } = DateTime.UtcNow.AddDays(2);
    public DateTime? ActualCompletionDateUtc { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "OPEN"; 

    [MaxLength(1000)]
    public string ResolutionNotes { get; set; } = string.Empty;

    public int? LinkedWorkOrderId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("WorkshopTaskMasters", Schema = "EquipmentChecklist")]
public class WorkshopTaskMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TaskCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string TargetEquipmentType { get; set; } = "TRACTOR"; 

    public int? TaskClassificationId { get; set; }
    public int? PreventativeClassificationId { get; set; }

    public decimal StandardHours { get; set; } = 1.5m;
    public decimal EstimatedLaborCostMxn { get; set; } = 450.0m;

    public bool RequiresCertification { get; set; } = false;
    public bool BlocksVehicleDispatch { get; set; } = false;
    public bool IsActive { get; set; } = true;

    [MaxLength(1000)]
    public string StandardOperatingProcedure { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("TaskClassifications", Schema = "EquipmentChecklist")]
public class TaskClassification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string VehicleSystem { get; set; } = "ENGINE"; 

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public int? ExternalMaintenanceAccountId { get; set; }
    public int? InternalMaintenanceAccountId { get; set; }
    public string? ExternalMaintenanceAccountName { get; set; }
    public string? InternalMaintenanceAccountName { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("PreventativeClassifications", Schema = "EquipmentChecklist")]
public class PreventativeClassification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int IntervalKilometers { get; set; } = 15000;
    public int IntervalDays { get; set; } = 90;

    [MaxLength(50)]
    public string SeverityLevel { get; set; } = "MEDIUM"; 

    [MaxLength(500)]
    public string ScopeDescription { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("ScheduledTaskAssignments", Schema = "EquipmentChecklist")]
public class ScheduledTaskAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string AssignmentFolio { get; set; } = string.Empty;

    public int TaskMasterId { get; set; }

    [Required]
    [MaxLength(50)]
    public string EquipmentEconomicNumber { get; set; } = string.Empty;

    public int? WorkOrderId { get; set; }

    [Required]
    [MaxLength(100)]
    public string AssignedTechnician { get; set; } = string.Empty;

    public DateTime ScheduledDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "SCHEDULED"; 

    public decimal ActualLaborHours { get; set; } = 0m;

    [MaxLength(1000)]
    public string TechnicianNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
