using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class EmployeeMedicalHistoryTypeCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public virtual ICollection<EmployeeMedicalHistorySubTypeCatalogItem> SubTypes { get; set; }
        = new List<EmployeeMedicalHistorySubTypeCatalogItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeMedicalHistorySubTypeCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MedicalHistoryTypeId { get; set; }
    public virtual EmployeeMedicalHistoryTypeCatalogItem? MedicalHistoryType { get; set; }

    public string Name { get; set; } = string.Empty;
    public bool IsRevision { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TeleworkHomeOfficeLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TeleworkHomeOfficeRecordId { get; set; }
    public virtual TeleworkHomeOfficeRecord? TeleworkHomeOfficeRecord { get; set; }

    public string PositionTitle { get; set; } = string.Empty;
    public int StartHour { get; set; }
    public int EndHour { get; set; }
    public int TotalHours { get; set; }
    public string Activities { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ComputerAssetTag { get; set; } = string.Empty;
    public int? AuthorizerEmailId { get; set; }
    public string AuthorizerEmails { get; set; } = string.Empty;
    public string AuthorizerCopyEmails { get; set; } = string.Empty;
    public string NotificationMessage { get; set; } = string.Empty;
    public int AuthorizationSentCount { get; set; }
    public DateTime? LastNotificationSentAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OvertimeWorkLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OvertimeWorkRecordId { get; set; }
    public virtual OvertimeWorkRecord? OvertimeWorkRecord { get; set; }

    public DateTime? HireDateUtc { get; set; }
    public string PositionTitle { get; set; } = string.Empty;
    public string AbsenceTypeCode { get; set; } = string.Empty;
    public int StartHour { get; set; }
    public int EndHour { get; set; }
    public int TotalHours { get; set; }
    public int? AuthorizerEmailId { get; set; }
    public string AuthorizerEmails { get; set; } = string.Empty;
    public string AuthorizerCopyEmails { get; set; } = string.Empty;
    public string NotificationMessage { get; set; } = string.Empty;
    public int AuthorizationSentCount { get; set; }
    public DateTime? LastNotificationSentAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TaxCatalogLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TaxKey { get; set; } = string.Empty;
    public string LongName { get; set; } = string.Empty;
    public int TaxDirection { get; set; } = 1;
    public string FactorType { get; set; } = "Tasa";
    public string SatTaxCode { get; set; } = "002";
    public decimal Percentage { get; set; }
    public string RateOrFee { get; set; } = string.Empty;
    public int ScopeId { get; set; }
    public string ScopeName { get; set; } = string.Empty;
    public bool DoNotCancelOnPayment { get; set; }
    public int? PassiveAccountId { get; set; }
    public string PassiveAccountNumber { get; set; } = string.Empty;
    public int? PaymentAccountId { get; set; }
    public string PaymentAccountNumber { get; set; } = string.Empty;
    public int? ActiveAccountId { get; set; }
    public string ActiveAccountNumber { get; set; } = string.Empty;
    public int? CollectionAccountId { get; set; }
    public string CollectionAccountNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
