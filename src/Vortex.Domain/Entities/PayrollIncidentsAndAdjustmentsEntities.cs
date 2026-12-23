using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("PayrollIncidentTypes", Schema = "PayrollIncidents")]
public class PayrollIncidentTypeRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Category { get; set; } = "Absence"; 

    public bool AffectsSalary { get; set; } = true;

    public bool AffectsSeventhDay { get; set; } = true;

    public bool AffectsAguinaldo { get; set; } = true;

    public bool RequiresJustificationProof { get; set; } = false;

    public bool GeneratesReturnToDepot { get; set; } = false;

    [MaxLength(20)]
    public string Status { get; set; } = "ACTIVE";

    public bool IsActive { get; set; } = true;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("ClientOperationalIncidentTypes", Schema = "PayrollIncidents")]
public class ClientOperationalIncidentTypeRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Description { get; set; } = string.Empty;

    public int? ClientId { get; set; }

    [MaxLength(120)]
    public string ClientName { get; set; } = "General";

    [MaxLength(50)]
    public string OperationType { get; set; } = "Patio / Maniobra";

    public bool BillingImpact { get; set; } = false;

    [MaxLength(20)]
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("IncidentAuthorizationEmailRules", Schema = "PayrollIncidents")]
public class IncidentAuthorizationEmailRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    [Required]
    [MaxLength(80)]
    public string PositionOrRole { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string RecipientEmails { get; set; } = string.Empty;

    public bool AutoCcInvolvedDepartment { get; set; } = true;

    [MaxLength(300)]
    public string? AdditionalCcEmails { get; set; }

    public int ApprovalThresholdHours { get; set; } = 24;

    public bool RequiresDirectorApproval { get; set; } = false;

    [MaxLength(20)]
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("AguinaldoIncidentImpactConfigs", Schema = "PayrollIncidents")]
public class AguinaldoIncidentImpactConfig : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    public int IncidentTypeId { get; set; }

    [Required]
    [MaxLength(20)]
    public string IncidentTypeCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string IncidentTypeName { get; set; } = string.Empty;

    public bool DeductsFromAguinaldoDays { get; set; } = true;

    public bool DeductsFromPtuDays { get; set; } = true;

    public int MaxForgivableAbsencesPerYear { get; set; } = 0;

    [MaxLength(20)]
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("IndividualScheduledBonusDeductions", Schema = "PayrollIncidents")]
public class IndividualScheduledBonusDeduction : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    public int EmployeeId { get; set; }

    [Required]
    [MaxLength(30)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string EmployeeFullName { get; set; } = string.Empty;

    public int ConceptId { get; set; }

    [Required]
    [MaxLength(80)]
    public string ConceptName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string ConceptType { get; set; } = "LoanDeduction"; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalOriginalAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentBalance { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal InstallmentAmount { get; set; }

    public int InstallmentsTotal { get; set; } = 1;

    public int InstallmentsApplied { get; set; } = 0;

    [MaxLength(20)]
    public string Frequency { get; set; } = "Weekly"; 

    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    public DateTime? EndDate { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Active"; 

    [MaxLength(500)]
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("IndividualBonusDeductionAdjustments", Schema = "PayrollIncidents")]
public class IndividualBonusDeductionAdjustmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;

    public int ScheduledBonusDeductionId { get; set; }

    public int EmployeeId { get; set; }

    [Required]
    [MaxLength(30)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string EmployeeFullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string AdjustmentType { get; set; } = "Credit"; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal AdjustmentAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PreviousBalance { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal NewBalance { get; set; }

    public int? PayrollPeriodId { get; set; }

    [MaxLength(40)]
    public string PeriodCode { get; set; } = "PER-ACTUAL";

    [Required]
    [MaxLength(250)]
    public string Reason { get; set; } = string.Empty;

    [MaxLength(100)]
    public string AuthorizedBy { get; set; } = "Admin";

    public DateTime AuthorizedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(20)]
    public string Status { get; set; } = "APPLIED";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
