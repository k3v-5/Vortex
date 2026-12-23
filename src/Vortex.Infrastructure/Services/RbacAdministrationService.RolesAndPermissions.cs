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

/// <summary>
/// Implementation of RBAC & Multitenancy Administration - Roles, Permissions, Companies and Navigation.
/// </summary>
public partial class RbacAdministrationService
{
    public async Task<Result<IReadOnlyList<UserCompanyAccessItemDto>>> GetUserCompaniesAsync(int userId, CancellationToken ct = default)
    {
        var auth = await ResolveAuthorizedTargetUserAsync(userId, requireFullScopeOwnership: false, ct);
        if (auth.IsFailure)
            return Result<IReadOnlyList<UserCompanyAccessItemDto>>.Failure(auth.Error, auth.ErrorCode);

        var companies = await _dbContext.Companies.IgnoreQueryFilters().AsNoTracking().ToDictionaryAsync(c => c.Id, ct);
        var accesses = await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(uca => uca.UserId == userId && !uca.IsDeleted)
            .Select(uca => new UserCompanyAccessItemDto(
                uca.Id,
                uca.UserId,
                uca.CompanyId,
                companies.ContainsKey(uca.CompanyId) ? companies[uca.CompanyId].BusinessName : $"Empresa {uca.CompanyId}",
                companies.ContainsKey(uca.CompanyId) ? companies[uca.CompanyId].Rfc : "",
                uca.IsActive
            )).ToListAsync(ct);

        return Result<IReadOnlyList<UserCompanyAccessItemDto>>.Success(accesses);
    }

    public async Task<Result<bool>> AssignUserCompaniesAsync(int userId, AssignUserCompaniesCommand command, CancellationToken ct = default)
    {
        var auth = await ResolveAuthorizedTargetUserAsync(userId, requireFullScopeOwnership: true, ct);
        if (auth.IsFailure)
            return Result<bool>.Failure(auth.Error, auth.ErrorCode);

        var targetCompanyIds = (command.CompanyIds ?? new List<int>()).Distinct().ToList();
        var subsetCheck = ValidateCompaniesSubset(targetCompanyIds, auth.Value.CallerCompanies);
        if (subsetCheck.IsFailure)
            return subsetCheck;

        var existingAccesses = await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .Where(uca => uca.UserId == userId)
            .ToListAsync(ct);

        foreach (var existing in existingAccesses)
        {
            if (targetCompanyIds.Contains(existing.CompanyId))
            {
                existing.IsActive = true;
                existing.IsDeleted = false;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = CallerActorName;
            }
            else
            {
                existing.IsActive = false;
                existing.IsDeleted = true;
                existing.DeletedAtUtc = DateTime.UtcNow;
                existing.DeletedBy = CallerActorName;
            }
        }

        var existingCompanyIds = existingAccesses.Select(a => a.CompanyId).ToHashSet();
        foreach (var newCompId in targetCompanyIds)
        {
            if (!existingCompanyIds.Contains(newCompId))
            {
                _dbContext.UserCompanyAccesses.Add(new UserCompanyAccess(0, userId, newCompId, true));
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        await _permissionService.InvalidateUserCacheAsync(userId, null, ct);

        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<UserRoleAssignmentDto>>> GetUserRolesAsync(int userId, int? companyId = null, CancellationToken ct = default)
    {
        var auth = await ResolveAuthorizedTargetUserAsync(userId, requireFullScopeOwnership: false, ct);
        if (auth.IsFailure)
            return Result<IReadOnlyList<UserRoleAssignmentDto>>.Failure(auth.Error, auth.ErrorCode);

        if (!IsCallerSuperAdmin && companyId.HasValue && companyId.Value > 0 && !auth.Value.CallerCompanies.Contains(companyId.Value))
            return Result<IReadOnlyList<UserRoleAssignmentDto>>.Failure("No tiene acceso a la empresa solicitada.", ForbiddenErrorCode);

        var roles = await _dbContext.SecurityRoles.IgnoreQueryFilters().AsNoTracking().ToDictionaryAsync(r => r.Id, ct);
        var companies = await _dbContext.Companies.IgnoreQueryFilters().AsNoTracking().ToDictionaryAsync(c => c.Id, ct);

        var query = _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ura => ura.UserId == userId && !ura.IsDeleted);

        if (companyId.HasValue)
        {
            query = query.Where(ura => ura.CompanyId == null || ura.CompanyId == companyId.Value);
        }

        var assignments = await query.Select(ura => new UserRoleAssignmentDto(
            ura.Id,
            ura.UserId,
            ura.RoleId,
            roles.ContainsKey(ura.RoleId) ? roles[ura.RoleId].Code : "UNKNOWN",
            roles.ContainsKey(ura.RoleId) ? roles[ura.RoleId].NameEs : "Rol Desconocido",
            ura.CompanyId,
            ura.CompanyId.HasValue && companies.ContainsKey(ura.CompanyId.Value) ? companies[ura.CompanyId.Value].BusinessName : null
        )).ToListAsync(ct);

        return Result<IReadOnlyList<UserRoleAssignmentDto>>.Success(assignments);
    }

    public async Task<Result<bool>> AssignUserRolesAsync(int userId, AssignUserRolesCommand command, CancellationToken ct = default)
    {
        var auth = await ResolveAuthorizedTargetUserAsync(userId, requireFullScopeOwnership: true, ct);
        if (auth.IsFailure)
            return Result<bool>.Failure(auth.Error, auth.ErrorCode);

        var scopeCheck = await ValidateRoleAssignmentsScopeAsync(command.Roles, auth.Value.CallerCompanies, ct);
        if (scopeCheck.IsFailure)
            return scopeCheck;

        var existingAssignments = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .Where(ura => ura.UserId == userId)
            .ToListAsync(ct);

        _dbContext.UserRoleAssignments.RemoveRange(existingAssignments);

        if (command.Roles != null && command.Roles.Count > 0)
        {
            foreach (var r in command.Roles)
            {
                _dbContext.UserRoleAssignments.Add(new UserRoleAssignment(0, userId, r.RoleId, r.CompanyId));
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        await _permissionService.InvalidateUserCacheAsync(userId, null, ct);

        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<SecurityRoleDto>>> GetRolesAsync(CancellationToken ct = default)
    {
        var roles = await _dbContext.SecurityRoles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted)
            .OrderBy(r => r.Id)
            .ToListAsync(ct);

        var permCounts = await _dbContext.RoleMenuPermissions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => !p.IsDeleted)
            .GroupBy(p => p.RoleId)
            .Select(g => new { RoleId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RoleId, x => x.Count, ct);

        var userCounts = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ura => !ura.IsDeleted)
            .GroupBy(ura => ura.RoleId)
            .Select(g => new { RoleId = g.Key, Count = g.Select(x => x.UserId).Distinct().Count() })
            .ToDictionaryAsync(x => x.RoleId, x => x.Count, ct);

        var result = roles.Select(r => new SecurityRoleDto(
            r.Id,
            r.Code,
            r.NameEn,
            r.NameEs,
            r.Description,
            r.IsActive,
            permCounts.TryGetValue(r.Id, out int pc) ? pc : 0,
            userCounts.TryGetValue(r.Id, out int uc) ? uc : 0
        )).ToList();

        return Result<IReadOnlyList<SecurityRoleDto>>.Success(result);
    }

    public async Task<Result<SecurityRoleDto>> CreateRoleAsync(CreateSecurityRoleCommand command, CancellationToken ct = default)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<SecurityRoleDto>.Failure(callerScope.Error, callerScope.ErrorCode);

        if (string.IsNullOrWhiteSpace(command.Code))
            return Result<SecurityRoleDto>.Failure("El código del rol es obligatorio.", "VALIDATION_ERROR");

        string normalizedCode = command.Code.Trim().ToUpperInvariant();
        if (!IsCallerSuperAdmin && normalizedCode == SuperAdminRoleCode)
            return Result<SecurityRoleDto>.Failure("Solo un Super Administrador puede crear el rol SUPER_ADMIN.", ForbiddenErrorCode);
        bool exists = await _dbContext.SecurityRoles
            .IgnoreQueryFilters()
            .AnyAsync(r => r.Code.ToUpper() == normalizedCode && !r.IsDeleted, ct);

        if (exists)
            return Result<SecurityRoleDto>.Failure($"El rol con código '{normalizedCode}' ya existe.", "ROLE_ALREADY_EXISTS");

        var role = new SecurityRole(
            0,
            normalizedCode,
            command.NameEn.Trim(),
            command.NameEs.Trim(),
            command.Description?.Trim(),
            isActive: true
        );

        _dbContext.SecurityRoles.Add(role);
        await _dbContext.SaveChangesAsync(ct);

        return Result<SecurityRoleDto>.Success(new SecurityRoleDto(
            role.Id, role.Code, role.NameEn, role.NameEs, role.Description, role.IsActive, 0, 0
        ));
    }

    public async Task<Result<IReadOnlyList<RolePermissionDto>>> GetRolePermissionsAsync(int roleId, int? companyId = null, CancellationToken ct = default)
    {
        var scopeCheck = await EnsureCompanyScopeAsync(companyId, ct);
        if (scopeCheck.IsFailure)
            return Result<IReadOnlyList<RolePermissionDto>>.Failure(scopeCheck.Error, scopeCheck.ErrorCode);

        var role = await _dbContext.SecurityRoles.IgnoreQueryFilters().FirstOrDefaultAsync(r => r.Id == roleId && !r.IsDeleted, ct);
        if (role == null)
            return Result<IReadOnlyList<RolePermissionDto>>.Failure("Rol no encontrado.", "ROLE_NOT_FOUND");

        var nodes = await _dbContext.MenuNavigationNodes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(n => n.IsActive && !n.IsDeleted)
            .OrderBy(n => n.DisplayOrder)
            .ToListAsync(ct);

        var permsQuery = _dbContext.RoleMenuPermissions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.RoleId == roleId && !p.IsDeleted);

        if (companyId.HasValue)
        {
            permsQuery = permsQuery.Where(p => p.CompanyId == null || p.CompanyId == companyId.Value);
        }

        var perms = await permsQuery.ToListAsync(ct);
        var permDict = perms.ToDictionary(p => (p.MenuNodeId, p.CompanyId));

        var result = new List<RolePermissionDto>();
        foreach (var node in nodes)
        {
            if (permDict.TryGetValue((node.Id, companyId), out var p) || permDict.TryGetValue((node.Id, null), out p))
            {
                result.Add(new RolePermissionDto(
                    p.Id,
                    roleId,
                    node.Id,
                    node.Code,
                    node.TitleEs,
                    node.Domain,
                    node.CanonicalScreenKey,
                    p.CompanyId,
                    p.CanView,
                    p.CanCreate,
                    p.CanUpdate,
                    p.CanDelete,
                    p.CanExport,
                    p.CanExecute
                ));
            }
            else
            {
                result.Add(new RolePermissionDto(
                    0,
                    roleId,
                    node.Id,
                    node.Code,
                    node.TitleEs,
                    node.Domain,
                    node.CanonicalScreenKey,
                    companyId,
                    CanView: false,
                    CanCreate: false,
                    CanUpdate: false,
                    CanDelete: false,
                    CanExport: false,
                    CanExecute: false
                ));
            }
        }

        return Result<IReadOnlyList<RolePermissionDto>>.Success(result);
    }

    public async Task<Result<bool>> UpdateRolePermissionsAsync(int roleId, UpdateRolePermissionsCommand command, CancellationToken ct = default)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<bool>.Failure(callerScope.Error, callerScope.ErrorCode);

        var role = await _dbContext.SecurityRoles.IgnoreQueryFilters().FirstOrDefaultAsync(r => r.Id == roleId && !r.IsDeleted, ct);
        if (role == null)
            return Result<bool>.Failure("Rol no encontrado.", "ROLE_NOT_FOUND");

        var scopeCheck = ValidateUpdateRolePermissionsScope(role, command, callerScope.Value);
        if (scopeCheck.IsFailure)
            return scopeCheck;

        var existingPerms = await _dbContext.RoleMenuPermissions
            .IgnoreQueryFilters()
            .Where(p => p.RoleId == roleId)
            .ToListAsync(ct);

        var existingDict = existingPerms.ToDictionary(p => (p.MenuNodeId, p.CompanyId));

        foreach (var update in command.Permissions)
        {
            if (existingDict.TryGetValue((update.MenuNodeId, update.CompanyId), out var existing))
            {
                existing.CanView = update.CanView;
                existing.CanCreate = update.CanCreate;
                existing.CanUpdate = update.CanUpdate;
                existing.CanDelete = update.CanDelete;
                existing.CanExport = update.CanExport;
                existing.CanExecute = update.CanExecute;
                existing.IsDeleted = false;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = CallerActorName;
            }
            else
            {
                _dbContext.RoleMenuPermissions.Add(new RoleMenuPermission(
                    0,
                    roleId,
                    update.MenuNodeId,
                    update.CanView,
                    update.CanCreate,
                    update.CanUpdate,
                    update.CanDelete,
                    update.CanExport,
                    update.CanExecute,
                    update.CompanyId
                ));
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        var affectedUserIds = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ura => ura.RoleId == roleId && !ura.IsDeleted)
            .Select(ura => ura.UserId)
            .Distinct()
            .ToListAsync(ct);

        foreach (var uid in affectedUserIds)
        {
            await _permissionService.InvalidateUserCacheAsync(uid, null, ct);
        }

        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<NavigationNodeHierarchyDto>>> GetNavigationNodesAsync(CancellationToken ct = default)
    {
        var nodes = await _dbContext.MenuNavigationNodes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(n => n.IsActive && !n.IsDeleted)
            .OrderBy(n => n.DisplayOrder)
            .Select(n => new NavigationNodeHierarchyDto(
                n.Id,
                n.Code,
                n.ParentId,
                n.TitleEn,
                n.TitleEs,
                n.Icon,
                n.CanonicalScreenKey,
                n.RoutePath,
                n.DisplayOrder,
                n.Domain,
                n.IsActive
            )).ToListAsync(ct);

        return Result<IReadOnlyList<NavigationNodeHierarchyDto>>.Success(nodes);
    }
}
