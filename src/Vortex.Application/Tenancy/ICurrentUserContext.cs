using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Vortex.Application.Tenancy;

/// <summary>
/// Scoped contract providing authenticated user identity, active tenant company context,
/// and access authorization verification.
/// </summary>
public interface ICurrentUserContext
{
    int? UserId { get; }
    string? Username { get; }
    int? CompanyId { get; }
    bool IsAuthenticated { get; }
    bool IsSuperAdmin { get; }
    IReadOnlyList<string> Roles { get; }
    Task<bool> HasCompanyAccessAsync(int companyId, CancellationToken ct = default);
    void SetUser(int? userId, string? username, int? companyId, bool isSuperAdmin, IEnumerable<string>? roles);
}
