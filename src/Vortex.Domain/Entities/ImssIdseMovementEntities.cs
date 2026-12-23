using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ImssAfiliatoryMovement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerFullName { get; set; } = string.Empty;
    public string EmployerRegistrationNumber { get; set; } = string.Empty; 
    public string EmployerRegistrationCheckDigit { get; set; } = string.Empty; 
    public string SocialSecurityNumber { get; set; } = string.Empty; 
    public string NssCheckDigit { get; set; } = string.Empty; 
    public string Curp { get; set; } = string.Empty; 
    public string Rfc { get; set; } = string.Empty; 
    public string MovementType { get; set; } = "08"; 
    public decimal IntegratedDailySalary { get; set; } 
    public DateTime MovementDate { get; set; }
    public string MedicalUnitClinic { get; set; } = "001"; 
    public string SubdelegationGuide { get; set; } = "01400"; 
    public int WorkerTypeCode { get; set; } = 0; 
    public int SalaryTypeCode { get; set; } = 1; 
    public int WorkingDayTypeCode { get; set; } = 0; 
    public string Status { get; set; } = "PENDIENTE"; 
    public int? BatchHeaderId { get; set; }
    public string DispmagFormattedLine { get; set; } = string.Empty;
    public string DigitalSignatureHash { get; set; } = string.Empty; 
    public string? IdseReceiptFolio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ImssIdseBatchHeader : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty; 
    public string BatchMovementType { get; set; } = "08"; 
    public int TotalRecords { get; set; }
    public decimal TotalSdiSum { get; set; }
    public string DispmagFileName { get; set; } = string.Empty;
    public string FileSha256Checksum { get; set; } = string.Empty;
    public string RawFileContent { get; set; } = string.Empty;
    public bool TransmittedToIdse { get; set; }
    public DateTime? TransmittedAtUtc { get; set; }
    public string? IdseReceiptFolio { get; set; }
    public string Status { get; set; } = "GENERADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AppUserSecurityProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string ProfileRole { get; set; } = "OPERADOR"; 
    public bool IsActive { get; set; } = true;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime PasswordExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(90);
    public bool MustChangePassword { get; set; }
    public bool RequiresTwoFactor { get; set; }
    public DateTime? LastLoginUtc { get; set; }
    public int FailedLoginAttempts { get; set; }
    public bool IsLockedOut { get; set; }
    public string DepartmentName { get; set; } = "OPERACIONES";
    public string? LinkedWorkerId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UserAutomaticReportSchedule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string ReportKey { get; set; } = string.Empty;
    public string ReportTitle { get; set; } = string.Empty;
    public string CronExpression { get; set; } = "0 8 * * 1-5"; 
    public string CronDescription { get; set; } = "Lunes a Viernes a las 08:00 hrs";
    public string OutputFormat { get; set; } = "PDF"; 
    public string RecipientEmails { get; set; } = string.Empty;
    public DateTime? LastRunAtUtc { get; set; }
    public DateTime? NextRunAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public string EventTriggerType { get; set; } = "CRON"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UserOperationalKpiMetric : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string MetricCategory { get; set; } = "OPERACIONES";
    public int OperationsHandledCount { get; set; }
    public decimal AverageProcessingTimeMinutes { get; set; }
    public decimal SlaComplianceRatePercentage { get; set; }
    public string EvaluationPeriod { get; set; } = "2026-10";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GenericReportExecutionLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ReportKey { get; set; } = string.Empty;
    public string ReportName { get; set; } = string.Empty;
    public string ExecutedBy { get; set; } = "SYSTEM";
    public DateTime ExecutedAtUtc { get; set; } = DateTime.UtcNow;
    public string ExecutionParametersJson { get; set; } = "{}";
    public string OutputFormat { get; set; } = "PDF";
    public string DocumentSha256Hash { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public int ExecutionDurationMs { get; set; }
    public string Status { get; set; } = "COMPLETED";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
