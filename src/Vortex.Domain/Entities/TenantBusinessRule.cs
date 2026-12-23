using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public sealed class TenantBusinessRule : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RuleKey { get; set; } = string.Empty;
    public string? RuleValue { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public TenantBusinessRule() { }

    public TenantBusinessRule(int companyId, string ruleKey, string? ruleValue, bool isActive = true, string createdBy = "SYSTEM")
    {
        CompanyId = companyId;
        RuleKey = ruleKey ?? throw new ArgumentNullException(nameof(ruleKey));
        RuleValue = ruleValue;
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = createdBy;
        IsDeleted = false;
    }
}
