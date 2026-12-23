using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class SystemModuleHierarchyItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string ModuleCode { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? NavigationPath { get; set; }
    public string? TargetFrame { get; set; } 
    public int? ParentModuleId { get; set; }
    public int? GrandparentModuleId { get; set; }
    public int DisplayOrder { get; set; } = 1;
    public string ImplementationStatus { get; set; } = "ACTIVO"; 
    public string Classification { get; set; } = "OPERACION"; 
    public int PonderationPoints { get; set; } = 5;
    public bool ReleasedForClient { get; set; } = true;
    public bool ReleasedForQa { get; set; } = true;
    public bool RequiresElevation { get; set; } = false;
    public string? IconName { get; set; }
    public string? ManualDocumentUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SecurityProfileRole : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string ProfileCode { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SecurityLevel { get; set; } = "OPERATIVO"; 
    public bool CanAuthorizeExpenses { get; set; } = false;
    public bool CanModifyAgreements { get; set; } = false;
    public bool CanCancelInvoices { get; set; } = false;
    public bool IsRestrictedToAssignedBranch { get; set; } = false;
    public int AssignedUsersCount { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ScreenPonderationWeight : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int SystemModuleId { get; set; }
    public string ScreenReference { get; set; } = string.Empty;
    public string MenuOptionName { get; set; } = string.Empty;
    public string MenuParentName { get; set; } = string.Empty;
    public string MenuGrandparentName { get; set; } = string.Empty;
    public int PonderationPoints { get; set; } = 5;
    public string OperationalRiskLevel { get; set; } = "MEDIO"; 
    public string FunctionalArea { get; set; } = "TRAFICO";
    public string ResponsiblePerson { get; set; } = string.Empty;
    public DateTime? LastRevisionDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SystemBroadcastNotice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string NoticeCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string MessageBody { get; set; } = string.Empty;
    public string Severity { get; set; } = "INFO"; 
    public DateTime ValidFromUtc { get; set; } = DateTime.UtcNow;
    public DateTime ValidToUtc { get; set; } = DateTime.UtcNow.AddDays(7);
    public bool RequiresAcknowledgment { get; set; } = false;
    public string TargetAudience { get; set; } = "TODOS"; 
    public bool IsActive { get; set; } = true;
    public int AcknowledgmentsCount { get; set; } = 0;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TechnicalModuleDocumentation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int SystemModuleId { get; set; }
    public string ModuleCode { get; set; } = string.Empty;
    public string DocumentTitle { get; set; } = string.Empty;
    public string DocumentSummary { get; set; } = string.Empty;
    public string TechnicalArchitectureNotes { get; set; } = string.Empty;
    public string PrimaryStoredProceduresList { get; set; } = string.Empty;
    public string VersionNumber { get; set; } = "1.0.0";
    public string AuthorEngineer { get; set; } = string.Empty;
    public DateTime LastUpdatedDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SystemPageVisitAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string ScreenReference { get; set; } = string.Empty;
    public string MenuOptionName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string UserIpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public DateTime AccessTimestampUtc { get; set; } = DateTime.UtcNow;
    public int DurationSeconds { get; set; } = 0;
    public string HttpMethod { get; set; } = "GET";
    public int ResponseStatusCode { get; set; } = 200;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CompanySystemConfigurationParameter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string ParameterKey { get; set; } = string.Empty;
    public string ParameterValue { get; set; } = string.Empty;
    public string ValueType { get; set; } = "STRING"; 
    public string ParameterCategory { get; set; } = "GENERAL"; 
    public string? Description { get; set; }
    public bool IsEncrypted { get; set; } = false;
    public bool RequiresSuperAdmin { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkflowActiveValidationRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string WorkflowArea { get; set; } = "DESPACHO"; 
    public string ValidationRuleCode { get; set; } = string.Empty;
    public string ValidationRuleName { get; set; } = string.Empty;
    public string ValidationBehavior { get; set; } = "BLOQUEANTE"; 
    public bool IsActiveForCompany { get; set; } = true;
    public string? ConditionExpression { get; set; }
    public string ErrorMessageText { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class StatusColorPaletteScheme : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string ContextCategory { get; set; } = "VIAJE"; 
    public string StatusCode { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string HexColorCode { get; set; } = "#3B82F6";
    public string HexBackgroundCode { get; set; } = "#EFF6FF";
    public string BadgeVariant { get; set; } = "primary"; 
    public int PriorityOrder { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UserCredentialRecoveryAudit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ResetTokenHash { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddMinutes(15);
    public bool IsUsed { get; set; } = false;
    public DateTime? UsedAtUtc { get; set; }
    public string RequestIpAddress { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TrainingCourseModuleRelation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int TrainingCourseId { get; set; }
    public int SystemModuleId { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string CorrelationToken { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
