using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TrainingCourseLegacyProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TrainingCourseId { get; set; }
    public TrainingCourse? TrainingCourse { get; set; }
    public DateTime? ValidityStartDateUtc { get; set; }
    public DateTime? ValidityEndDateUtc { get; set; }
    public decimal HoursPerSession { get; set; }
    public decimal EstimatedDurationHours { get; set; }
    public string TrainerAgentType { get; set; } = string.Empty;
    public string CoursePlace { get; set; } = string.Empty;
    public int? SiteBaseId { get; set; }
    public string SiteBaseName { get; set; } = string.Empty;
    public string LegacyStatusText { get; set; } = "Programado";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TrainingCourseFrequencySchedule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TrainingCourseId { get; set; }
    public TrainingCourse? TrainingCourse { get; set; }
    public int DayOfWeekNumber { get; set; }
    public string DayName { get; set; } = string.Empty;
    public string StartTimeText { get; set; } = string.Empty;
    public decimal DurationHours { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireDamageCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? DamageClassificationId { get; set; }
    public TireDamageType? DamageClassification { get; set; }
    public int? TreadPatternTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TrailerInterchangeDamageCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DamageName { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
