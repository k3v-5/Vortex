using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Tenancy;

/// <summary>
/// Scoped resolution of authenticated user identity and multi-tenant company context
/// with automatic ITenantContext synchronization.
/// </summary>
public class CurrentUserContext : ICurrentUserContext
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly List<string> _roles = new();
    private int? _companyId;

    public CurrentUserContext(
        VortexDbContext dbContext,
        ITenantContext tenantContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    public int? UserId { get; private set; }
    public string? Username { get; private set; }
    public int? CompanyId => _companyId ?? (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : (int?)null);
    public bool IsAuthenticated => UserId.HasValue;
    public bool IsSuperAdmin { get; private set; }
    public IReadOnlyList<string> Roles => _roles.AsReadOnly();

    public void SetUser(
        int? userId,
        string? username,
        int? companyId,
        bool isSuperAdmin,
        IEnumerable<string>? roles)
    {
        UserId = userId;
        Username = username;
        _companyId = companyId;
        IsSuperAdmin = isSuperAdmin;

        _roles.Clear();
        if (roles != null)
        {
            _roles.AddRange(roles.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct());
        }

        int effectiveCompany = _companyId ?? (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 0);
        string effectiveUser = username ?? "SYSTEM";
        _tenantContext.SetTenant(effectiveCompany, effectiveUser);
    }

    public async Task<bool> HasCompanyAccessAsync(int companyId, CancellationToken ct = default)
    {
        if (IsSuperAdmin)
        {
            return true;
        }

        if (!UserId.HasValue)
        {
            return false;
        }

        return await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AnyAsync(uca => uca.UserId == UserId.Value && uca.CompanyId == companyId && uca.IsActive && !uca.IsDeleted, ct);
    }
}
