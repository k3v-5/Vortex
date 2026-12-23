using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Authorization.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Authorization;

/// <summary>
/// Domain contract for central enterprise administration of Users, Multitenant Company Access,
/// Roles, and Dynamic 6-Action Screen Permission Matrices.
/// </summary>
public interface IRbacAdministrationService
{
    Task<Result<IReadOnlyList<SystemUserSummaryDto>>> GetUsersAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<SystemUserDetailDto>> GetUserByIdAsync(int id, CancellationToken ct = default);
    Task<Result<SystemUserDetailDto>> CreateUserAsync(CreateSystemUserCommand command, CancellationToken ct = default);
    Task<Result<SystemUserDetailDto>> UpdateUserAsync(int id, UpdateSystemUserCommand command, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LegacyUserPermissionLookupDto>>> GetLegacyPermissionUsersAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyUserPermissionSummaryDto>> GetLegacyUserPermissionSummaryAsync(int companyId, int userId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LegacyUserMenuPermissionRowDto>>> SearchLegacyUserMenuPermissionsAsync(Vortex.Application.Dtos.LegacyUserPermissionSearchRequest request, CancellationToken ct = default);
    Task<Result<string>> SaveLegacyUserPermissionsAsync(Vortex.Application.Dtos.SaveLegacyUserPermissionsRequest request, CancellationToken ct = default);
    Task<Result<string>> CloneLegacyUserPermissionsAsync(Vortex.Application.Dtos.CloneLegacyUserPermissionsRequest request, CancellationToken ct = default);
    Task<Result<string>> StripAllLegacyUserPermissionsAsync(int companyId, int targetUserId, string user = "SYSTEM", CancellationToken ct = default);
    Task<Result<bool>> DeleteUserAsync(int id, CancellationToken ct = default);
    Task<Result<bool>> ResetUserPasswordAsync(int id, AdminResetUserPasswordCommand command, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserCompanyAccessItemDto>>> GetUserCompaniesAsync(int userId, CancellationToken ct = default);
    Task<Result<bool>> AssignUserCompaniesAsync(int userId, AssignUserCompaniesCommand command, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UserRoleAssignmentDto>>> GetUserRolesAsync(int userId, int? companyId = null, CancellationToken ct = default);
    Task<Result<bool>> AssignUserRolesAsync(int userId, AssignUserRolesCommand command, CancellationToken ct = default);

    Task<Result<IReadOnlyList<SecurityRoleDto>>> GetRolesAsync(CancellationToken ct = default);
    Task<Result<SecurityRoleDto>> CreateRoleAsync(CreateSecurityRoleCommand command, CancellationToken ct = default);

    Task<Result<IReadOnlyList<RolePermissionDto>>> GetRolePermissionsAsync(int roleId, int? companyId = null, CancellationToken ct = default);
    Task<Result<bool>> UpdateRolePermissionsAsync(int roleId, UpdateRolePermissionsCommand command, CancellationToken ct = default);

    Task<Result<IReadOnlyList<NavigationNodeHierarchyDto>>> GetNavigationNodesAsync(CancellationToken ct = default);
}
