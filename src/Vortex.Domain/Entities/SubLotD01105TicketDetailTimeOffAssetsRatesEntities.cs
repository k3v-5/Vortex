using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ServiceDeskTiTicketScheduleDetail : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ServiceDeskTicketId { get; set; }
    public virtual ServiceDeskTicket? ServiceDeskTicket { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AssignedToUserName { get; set; } = string.Empty;
    public int EstimatedHours { get; set; }
    public string ServiceLevelCode { get; set; } = "N4";
    public DateTime? CommitmentDateUtc { get; set; }
    public DateTime? ScheduledDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TimeOffLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TimeOffRequestRecordId { get; set; }
    public virtual TimeOffRequestRecord? TimeOffRequestRecord { get; set; }

    public DateTime? HireDateUtc { get; set; }
    public string PositionTitle { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string SubType { get; set; } = "TIME-OFF";
    public int StartHour { get; set; }
    public int EndHour { get; set; }
    public int TotalHours { get; set; }
    public int? AuthorizerEmailId { get; set; }
    public string AuthorizerEmails { get; set; } = string.Empty;
    public string AuthorizerCopyEmails { get; set; } = string.Empty;
    public string NotificationMessage { get; set; } = string.Empty;
    public bool ChiefAuthorized { get; set; }
    public bool HrAuthorized { get; set; }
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

public class IncidentAuthorizationEmailRecipient : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PositionTitle { get; set; } = string.Empty;
    public string EmailsCsv { get; set; } = string.Empty;
    public bool CopyOnAutomatic { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetUnitAssetTypeCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SubType { get; set; } = "CONMOTOR";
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

public class SettlementSupportTypeCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string ConceptDescription { get; set; } = string.Empty;
    public int? ExpenseConceptId { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DailyCurrencyRateLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public DateTime RateDateUtc { get; set; }
    public decimal PesosPerDollar { get; set; }
    public decimal SaleRate { get; set; }
    public decimal PurchaseRate { get; set; }
    public decimal OperatorPayRate { get; set; }
    public decimal FixRate { get; set; }
    public decimal FlRate { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AverageExchangeRateHeaderRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public DateTime RateDateUtc { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal AverageExchangeRate { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public virtual ICollection<ExchangeHouseAverageRateItem> HouseRates { get; set; } =
        new List<ExchangeHouseAverageRateItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExchangeHouseAverageRateItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AverageExchangeRateHeaderId { get; set; }
    public virtual AverageExchangeRateHeaderRecord? AverageExchangeRateHeader { get; set; }

    public DateTime RateDateUtc { get; set; }
    public string ExchangeHouseName { get; set; } = string.Empty;
    public decimal ExchangeRate { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
