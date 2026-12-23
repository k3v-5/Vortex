using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Authorization.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RbacAdministrationService
{
    private const string SuperAdminRoleCode = "SUPER_ADMIN";
    private const string ForbiddenErrorCode = "AUTH-403";
    private const string UnauthorizedErrorCode = "UNAUTHORIZED";

    private bool HasActiveUserContext => _currentUserContext != null;

    private bool IsCallerAuthenticated =>
        _currentUserContext == null || (_currentUserContext.IsAuthenticated && _currentUserContext.UserId.HasValue);

    private bool IsCallerSuperAdmin =>
        _currentUserContext == null || _currentUserContext.IsSuperAdmin;

    private string CallerActorName =>
        !string.IsNullOrWhiteSpace(_currentUserContext?.Username) ? _currentUserContext.Username! : "RBAC_ADMIN";

    private async Task<HashSet<int>> GetCallerAuthorizedCompanyIdsAsync(CancellationToken ct)
    {
        if (_currentUserContext?.UserId is not int callerId || callerId <= 0)
            return new HashSet<int>();

        var ids = await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(uca => uca.UserId == callerId && uca.IsActive && !uca.IsDeleted)
            .Select(uca => uca.CompanyId)
            .Distinct()
            .ToListAsync(ct);

        if (_currentUserContext.CompanyId is int activeCompanyId && activeCompanyId > 0 && ids.Contains(activeCompanyId))
            return ids.ToHashSet();

        return ids.ToHashSet();
    }

    private async Task<Result<HashSet<int>>> EnsureAuthenticatedAndResolveCallerCompaniesAsync(CancellationToken ct)
    {
        if (!IsCallerAuthenticated)
            return Result<HashSet<int>>.Failure("Autenticación requerida para administrar RBAC.", UnauthorizedErrorCode);

        if (IsCallerSuperAdmin)
            return Result<HashSet<int>>.Success(new HashSet<int>());

        var companyIds = await GetCallerAuthorizedCompanyIdsAsync(ct);
        if (companyIds.Count == 0)
            return Result<HashSet<int>>.Failure("El usuario no cuenta con empresas autorizadas.", ForbiddenErrorCode);

        return Result<HashSet<int>>.Success(companyIds);
    }

    private async Task<Result<bool>> EnsureCanManageTargetUserAsync(
        SystemUser targetUser,
        HashSet<int> callerCompanies,
        bool requireFullScopeOwnership,
        CancellationToken ct)
    {
        if (IsCallerSuperAdmin)
            return Result<bool>.Success(true);

        if (targetUser.IsSuperAdmin)
            return Result<bool>.Failure("Solo un Super Administrador puede administrar cuentas SuperAdmin.", ForbiddenErrorCode);

        var targetCompanyIds = await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(uca => uca.UserId == targetUser.Id && uca.IsActive && !uca.IsDeleted)
            .Select(uca => uca.CompanyId)
            .Distinct()
            .ToListAsync(ct);

        bool sharesAnyCompany = targetCompanyIds.Any(callerCompanies.Contains) || callerCompanies.Contains(targetUser.DefaultCompanyId);
        if (!sharesAnyCompany)
            return Result<bool>.Failure("No tiene acceso para administrar usuarios fuera de sus empresas autorizadas.", ForbiddenErrorCode);

        if (requireFullScopeOwnership)
        {
            bool hasOutsideCompany = targetCompanyIds.Any(cid => !callerCompanies.Contains(cid)) ||
                                     !callerCompanies.Contains(targetUser.DefaultCompanyId);
            if (hasOutsideCompany)
                return Result<bool>.Failure("No puede modificar o restablecer usuarios que pertenecen a otras empresas no autorizadas.", ForbiddenErrorCode);
        }

        return Result<bool>.Success(true);
    }

    private async Task<Result<bool>> ValidateRoleAssignmentsScopeAsync(
        IReadOnlyCollection<UserRoleAssignmentInputDto>? roles,
        HashSet<int> callerCompanies,
        CancellationToken ct)
    {
        if (roles == null || roles.Count == 0)
            return Result<bool>.Success(true);

        var roleIds = roles.Select(r => r.RoleId).Distinct().ToList();
        var dbRoles = await _dbContext.SecurityRoles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => roleIds.Contains(r.Id) && !r.IsDeleted)
            .ToDictionaryAsync(r => r.Id, r => r.Code, ct);

        foreach (var assignment in roles)
        {
            if (!dbRoles.TryGetValue(assignment.RoleId, out var roleCode))
                return Result<bool>.Failure($"El rol con ID {assignment.RoleId} no existe.", "ROLE_NOT_FOUND");

            if (!IsCallerSuperAdmin)
            {
                if (string.Equals(roleCode, SuperAdminRoleCode, StringComparison.OrdinalIgnoreCase))
                    return Result<bool>.Failure("Solo un Super Administrador puede asignar el rol SUPER_ADMIN.", ForbiddenErrorCode);

                if (!assignment.CompanyId.HasValue || assignment.CompanyId.Value <= 0 || !callerCompanies.Contains(assignment.CompanyId.Value))
                    return Result<bool>.Failure("Solo puede asignar roles dentro de sus empresas autorizadas.", ForbiddenErrorCode);
            }
        }

        return Result<bool>.Success(true);
    }

    private Result<bool> ValidateCompaniesSubset(IEnumerable<int> requestedCompanyIds, HashSet<int> callerCompanies)
    {
        if (IsCallerSuperAdmin)
            return Result<bool>.Success(true);

        foreach (var companyId in requestedCompanyIds)
        {
            if (companyId <= 0 || !callerCompanies.Contains(companyId))
                return Result<bool>.Failure($"No tiene autorización para asignar acceso a la empresa {companyId}.", ForbiddenErrorCode);
        }

        return Result<bool>.Success(true);
    }

    private Result<bool> ValidateUpdateRolePermissionsScope(
        SecurityRole role,
        UpdateRolePermissionsCommand command,
        HashSet<int> callerCompanies)
    {
        if (IsCallerSuperAdmin)
            return Result<bool>.Success(true);

        if (string.Equals(role.Code, SuperAdminRoleCode, StringComparison.OrdinalIgnoreCase))
            return Result<bool>.Failure("Solo un Super Administrador puede modificar permisos del rol SUPER_ADMIN.", ForbiddenErrorCode);

        foreach (var item in command.Permissions)
        {
            if (!item.CompanyId.HasValue || item.CompanyId.Value <= 0 || !callerCompanies.Contains(item.CompanyId.Value))
                return Result<bool>.Failure("Solo puede modificar permisos de rol para sus empresas autorizadas.", ForbiddenErrorCode);
        }

        return Result<bool>.Success(true);
    }

    private async Task<Result<bool>> EnsureLegacyCompanyAdminAccessAsync(int companyId, int? targetUserId, CancellationToken ct)
    {
        var callerCheck = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerCheck.IsFailure)
            return Result<bool>.Failure(callerCheck.Error, callerCheck.ErrorCode);

        if (IsCallerSuperAdmin)
            return Result<bool>.Success(true);

        if (!callerCheck.Value.Contains(companyId))
            return Result<bool>.Failure("No tiene autorización para administrar permisos en esta empresa.", ForbiddenErrorCode);

        if (_currentUserContext != null)
        {
            if (!_currentUserContext.UserId.HasValue || _currentUserContext.UserId.Value <= 0)
                return Result<bool>.Failure("Autenticación requerida para administrar RBAC.", UnauthorizedErrorCode);

            var nodePermission = await _permissionService.HasNodePermissionAsync(
                _currentUserContext.UserId.Value,
                companyId,
                912,
                Permissions.Update,
                ct);

            if (nodePermission.IsFailure || !nodePermission.Value)
                return Result<bool>.Failure("No tiene autorización en el nodo de administración de seguridad (912) para esta empresa.", ForbiddenErrorCode);
        }

        if (targetUserId.HasValue)
        {
            var targetUser = await _dbContext.SystemUsers
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == targetUserId.Value && !u.IsDeleted, ct);
            if (targetUser != null && targetUser.IsSuperAdmin)
                return Result<bool>.Failure("Solo un Super Administrador puede modificar permisos de una cuenta SuperAdmin.", ForbiddenErrorCode);
        }

        return Result<bool>.Success(true);
    }

    private async Task<Result<(SystemUser User, HashSet<int> CallerCompanies)>> ResolveAuthorizedTargetUserAsync(
        int userId,
        bool requireFullScopeOwnership,
        CancellationToken ct)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<(SystemUser, HashSet<int>)>.Failure(callerScope.Error, callerScope.ErrorCode);

        var user = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, ct);
        if (user == null)
            return Result<(SystemUser, HashSet<int>)>.Failure("Usuario no encontrado.", "USER_NOT_FOUND");

        var accessCheck = await EnsureCanManageTargetUserAsync(user, callerScope.Value, requireFullScopeOwnership, ct);
        if (accessCheck.IsFailure)
            return Result<(SystemUser, HashSet<int>)>.Failure(accessCheck.Error, accessCheck.ErrorCode);

        return Result<(SystemUser, HashSet<int>)>.Success((user, callerScope.Value));
    }

    private async Task<Result<HashSet<int>>> EnsureCompanyScopeAsync(int? companyId, CancellationToken ct)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return callerScope;

        if (!IsCallerSuperAdmin && companyId.HasValue && companyId.Value > 0 && !callerScope.Value.Contains(companyId.Value))
            return Result<HashSet<int>>.Failure("No tiene acceso a la empresa solicitada.", ForbiddenErrorCode);

        return callerScope;
    }
}
