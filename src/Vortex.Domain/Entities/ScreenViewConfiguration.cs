using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ScreenViewConfiguration : Entity<int>, IAuditableEntity, ITenantScoped
{
    public int CompanyId { get; private set; }
    public string ScreenKey { get; private set; } = string.Empty;
    public string ViewName { get; private set; } = string.Empty;
    public string LayoutJson { get; private set; } = "{}";
    public bool IsDefault { get; private set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    private ScreenViewConfiguration() { }

    public ScreenViewConfiguration(int id, int companyId, string screenKey, string viewName, string layoutJson, bool isDefault = true)
    {
        Id = id;
        CompanyId = companyId;
        ScreenKey = screenKey;
        ViewName = viewName;
        LayoutJson = layoutJson;
        IsDefault = isDefault;
    }

    public ScreenViewConfiguration(int companyId, string screenKey, string viewName, string layoutJson, bool isDefault = true)
        : this(0, companyId, screenKey, viewName, layoutJson, isDefault)
    {
    }

    public void UpdateLayout(string newLayoutJson, string user)
    {
        LayoutJson = newLayoutJson;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = user;
    }
}
