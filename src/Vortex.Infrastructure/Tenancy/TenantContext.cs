using System;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Tenancy;

public class TenantContext : ITenantContext
{
    private bool _hasExplicitUser;

    public int CurrentCompanyId { get; private set; }
    public string CurrentUser { get; private set; } = "SYSTEM";

    public void SetTenant(int companyId, string user = "SYSTEM")
    {
        CurrentCompanyId = companyId;
        if (!string.IsNullOrWhiteSpace(user) &&
            (!_hasExplicitUser || !string.Equals(user, "SYSTEM", StringComparison.OrdinalIgnoreCase)))
        {
            CurrentUser = user.Trim();
            if (!string.Equals(CurrentUser, "SYSTEM", StringComparison.OrdinalIgnoreCase))
            {
                _hasExplicitUser = true;
            }
        }
    }
}
