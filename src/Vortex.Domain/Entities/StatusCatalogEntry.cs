using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum CanonicalStatus
{
    Active = 1,
    Deleted = 2,
    Cancelled = 3,
    Completed = 4,
    Pending = 5,
    InProcess = 6,
    Closed = 7,
    Open = 8,
    Authorized = 9,
    Rejected = 10,
    Inactive = 11,
    Applied = 12,
    Generated = 13,
    Assigned = 14,
    Invoiced = 15,
    Paid = 16,
    Valid = 17,
    Blocked = 18,
    Error = 19,
    Available = 20,
    Recovered = 21,
    Reforwarded = 22,
    Resolved = 23,
    Downloading = 24,
    Duplicate = 25,
    Modified = 26,
    PendingDelete = 27,
    Cancelling = 28,
    ZeroBalance = 29,
    Production = 30,
    Test = 31,
    All = 99
}

public sealed class StatusCatalogEntry : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public StatusCatalogEntry() { }

    public StatusCatalogEntry(int id, string code, string entityType, string displayName, string createdBy = "SYSTEM", int companyId = 0)
    {
        Id = id;
        CompanyId = companyId;
        Code = code ?? throw new ArgumentNullException(nameof(code));
        EntityType = entityType ?? throw new ArgumentNullException(nameof(entityType));
        DisplayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = createdBy;
        IsDeleted = false;
    }
}
