using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Authorization;

/// <summary>
/// Authoritative RBAC permission evaluation service with multi-level caching,
/// role aggregation, company isolation, and user overrides (deny-wins).
/// </summary>
public interface IPermissionService
{
    /// <summary>
    /// Retrieves or computes the aggregated permission matrix for the specified user and company.
    /// Results are cached in IMemoryCache with a 5-minute expiration.
    /// </summary>
    Task<Result<PermissionMatrixDto>> GetUserPermissionsAsync(int userId, int companyId, CancellationToken ct = default);

    /// <summary>
    /// Determines whether the specified user has the requested permission for the given screen key in the target company.
    /// </summary>
    Task<Result<bool>> HasPermissionAsync(int userId, int companyId, string screenKey, string permission, CancellationToken ct = default);

    /// <summary>
    /// Determines whether the specified user has the requested permission for the given menu navigation node in the target company.
    /// </summary>
    Task<Result<bool>> HasNodePermissionAsync(int userId, int companyId, int menuNodeId, string permission, CancellationToken ct = default);

    /// <summary>
    /// Evicts the cached permission matrix for the specified user (and optional company).
    /// </summary>
    Task InvalidateUserCacheAsync(int userId, int? companyId = null, CancellationToken ct = default);
}
