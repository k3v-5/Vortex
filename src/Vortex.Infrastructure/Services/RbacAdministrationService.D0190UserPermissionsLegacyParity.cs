using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RbacAdministrationService
{
    private const string RequiredCompanyError = "Empresa requerida.";
    private const string UserNotFoundError = "Usuario no encontrado.";

    public async Task<Result<IReadOnlyList<LegacyUserPermissionLookupDto>>> GetLegacyPermissionUsersAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LegacyUserPermissionLookupDto>>.Failure(RequiredCompanyError);

        var scope = await EnsureLegacyCompanyAdminAccessAsync(companyId, null, ct);
        if (scope.IsFailure)
            return Result<IReadOnlyList<LegacyUserPermissionLookupDto>>.Failure(scope.Error, scope.ErrorCode);

        var assignedIds = await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(uca => uca.CompanyId == companyId && uca.IsActive && !uca.IsDeleted)
            .Select(uca => uca.UserId)
            .ToListAsync(ct);

        var users = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => !u.IsDeleted && (u.DefaultCompanyId == companyId || assignedIds.Contains(u.Id)))
            .OrderBy(u => u.FullName)
            .ThenBy(u => u.Username)
            .Select(u => new LegacyUserPermissionLookupDto(u.Id, u.Username, u.FullName, u.Email, u.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LegacyUserPermissionLookupDto>>.Success(users);
    }

    public async Task<Result<LegacyUserPermissionSummaryDto>> GetLegacyUserPermissionSummaryAsync(
        int companyId,
        int userId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyUserPermissionSummaryDto>.Failure(RequiredCompanyError);

        var scope = await EnsureLegacyCompanyAdminAccessAsync(companyId, null, ct);
        if (scope.IsFailure)
            return Result<LegacyUserPermissionSummaryDto>.Failure(scope.Error, scope.ErrorCode);

        var user = await FindCompanyUserAsync(companyId, userId, ct);
        if (user == null)
            return Result<LegacyUserPermissionSummaryDto>.Failure(UserNotFoundError, "USER_NOT_FOUND");

        var roleIds = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ura => ura.UserId == userId && !ura.IsDeleted && (ura.CompanyId == null || ura.CompanyId == companyId))
            .Select(ura => ura.RoleId)
            .Distinct()
            .ToListAsync(ct);

        var roleNames = roleIds.Count == 0
            ? new List<string>()
            : await _dbContext.SecurityRoles
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(r => roleIds.Contains(r.Id) && r.IsActive && !r.IsDeleted)
                .OrderBy(r => r.NameEs)
                .Select(r => r.NameEs)
                .ToListAsync(ct);

        return Result<LegacyUserPermissionSummaryDto>.Success(new LegacyUserPermissionSummaryDto(
            user.Id,
            user.Username,
            user.FullName,
            user.Email,
            roleNames.Count > 0 ? string.Join(", ", roleNames) : "Sin perfil asignado",
            companyId,
            user.IsActive));
    }

    public async Task<Result<IReadOnlyList<LegacyUserMenuPermissionRowDto>>> SearchLegacyUserMenuPermissionsAsync(
        LegacyUserPermissionSearchRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<LegacyUserMenuPermissionRowDto>>.Failure(RequiredCompanyError);

        var scope = await EnsureLegacyCompanyAdminAccessAsync(request.CompanyId, null, ct);
        if (scope.IsFailure)
            return Result<IReadOnlyList<LegacyUserMenuPermissionRowDto>>.Failure(scope.Error, scope.ErrorCode);

        var user = await FindCompanyUserAsync(request.CompanyId, request.TargetUserId, ct);
        if (user == null)
            return Result<IReadOnlyList<LegacyUserMenuPermissionRowDto>>.Failure(UserNotFoundError, "USER_NOT_FOUND");

        var allNodes = await _dbContext.MenuNavigationNodes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(n => !n.IsDeleted)
            .OrderBy(n => n.DisplayOrder)
            .ThenBy(n => n.Id)
            .ToListAsync(ct);

        var nodeById = allNodes.ToDictionary(n => n.Id);
        var rolePerms = await LoadRolePermissionsByNodeAsync(request.TargetUserId, request.CompanyId, ct);
        var overrides = await _dbContext.UserPermissionOverrides
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => o.UserId == request.TargetUserId && !o.IsDeleted && (o.CompanyId == null || o.CompanyId == request.CompanyId))
            .ToListAsync(ct);

        var rows = new List<LegacyUserMenuPermissionRowDto>();
        foreach (var node in allNodes)
        {
            var parentTitle = ResolveParentTitle(node.ParentId, nodeById, out var parentNode);
            var grandparentTitle = ResolveParentTitle(parentNode?.ParentId, nodeById, out _);

            if (!MatchesFilter(grandparentTitle, request.GrandparentFilter) ||
                !MatchesFilter(parentTitle, request.ParentFilter) ||
                (!MatchesFilter(node.TitleEs, request.OptionFilter) && !MatchesFilter(node.TitleEn, request.OptionFilter) && !MatchesFilter(node.Code, request.OptionFilter)))
            {
                continue;
            }

            rolePerms.TryGetValue(node.Id, out var basePerm);
            bool canAccess = ResolveEffectiveFlag(basePerm.View, overrides, node.Id, Permissions.View);
            bool canUpdate = ResolveEffectiveFlag(basePerm.Update, overrides, node.Id, Permissions.Update);
            bool canDelete = ResolveEffectiveFlag(basePerm.Delete, overrides, node.Id, Permissions.Delete);

            rows.Add(new LegacyUserMenuPermissionRowDto(
                node.Id,
                node.Code,
                grandparentTitle,
                parentTitle,
                node.TitleEs,
                node.CanonicalScreenKey,
                node.IsActive,
                canAccess,
                canUpdate,
                canDelete));
        }

        return Result<IReadOnlyList<LegacyUserMenuPermissionRowDto>>.Success(rows);
    }

    public async Task<Result<string>> SaveLegacyUserPermissionsAsync(
        SaveLegacyUserPermissionsRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure(RequiredCompanyError);

        var scope = await EnsureLegacyCompanyAdminAccessAsync(request.CompanyId, request.TargetUserId, ct);
        if (scope.IsFailure)
            return Result<string>.Failure(scope.Error, scope.ErrorCode);

        var user = await FindCompanyUserAsync(request.CompanyId, request.TargetUserId, ct);
        if (user == null)
            return Result<string>.Failure(UserNotFoundError, "USER_NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existingOverrides = await _dbContext.UserPermissionOverrides
            .IgnoreQueryFilters()
            .Where(o => o.UserId == request.TargetUserId && o.CompanyId == request.CompanyId)
            .ToListAsync(ct);

        ApplyDelta(existingOverrides, request.TargetUserId, request.CompanyId, request.AccessGrantIds, request.AccessRevokeIds, Permissions.View, actor);
        ApplyDelta(existingOverrides, request.TargetUserId, request.CompanyId, request.UpdateGrantIds, request.UpdateRevokeIds, Permissions.Update, actor);
        ApplyDelta(existingOverrides, request.TargetUserId, request.CompanyId, request.DeleteGrantIds, request.DeleteRevokeIds, Permissions.Delete, actor);

        await _dbContext.SaveChangesAsync(ct);
        await _permissionService.InvalidateUserCacheAsync(request.TargetUserId, request.CompanyId, ct);
        return Result<string>.Success("Se actualizaron todos los permisos.");
    }

    public async Task<Result<string>> CloneLegacyUserPermissionsAsync(
        CloneLegacyUserPermissionsRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure(RequiredCompanyError);
        if (request.TargetUserId <= 0 || request.SourceUserId <= 0)
            return Result<string>.Failure("Los usuarios origen y destino son requeridos.");
        if (request.TargetUserId == request.SourceUserId)
            return Result<string>.Failure("El usuario a replicar debe ser distinto del usuario destino.");

        var scope = await EnsureLegacyCompanyAdminAccessAsync(request.CompanyId, request.TargetUserId, ct);
        if (scope.IsFailure)
            return Result<string>.Failure(scope.Error, scope.ErrorCode);

        var targetUser = await FindCompanyUserAsync(request.CompanyId, request.TargetUserId, ct);
        var sourceUser = await FindCompanyUserAsync(request.CompanyId, request.SourceUserId, ct);
        if (targetUser == null || sourceUser == null)
            return Result<string>.Failure(UserNotFoundError, "USER_NOT_FOUND");

        var sourceRowsResult = await SearchLegacyUserMenuPermissionsAsync(
            new LegacyUserPermissionSearchRequest(request.CompanyId, request.SourceUserId),
            ct);
        if (!sourceRowsResult.IsSuccess)
            return Result<string>.Failure(sourceRowsResult.Error);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var targetOverrides = await _dbContext.UserPermissionOverrides
            .IgnoreQueryFilters()
            .Where(o => o.UserId == request.TargetUserId && o.CompanyId == request.CompanyId)
            .ToListAsync(ct);

        foreach (var row in sourceRowsResult.Value)
        {
            if (row.CanAccess)
                UpsertOverride(targetOverrides, request.TargetUserId, request.CompanyId, row.MenuNodeId, Permissions.View, true, actor);
            if (row.CanUpdate)
                UpsertOverride(targetOverrides, request.TargetUserId, request.CompanyId, row.MenuNodeId, Permissions.Update, true, actor);
            if (row.CanDelete)
                UpsertOverride(targetOverrides, request.TargetUserId, request.CompanyId, row.MenuNodeId, Permissions.Delete, true, actor);
        }

        await _dbContext.SaveChangesAsync(ct);
        await _permissionService.InvalidateUserCacheAsync(request.TargetUserId, request.CompanyId, ct);
        return Result<string>.Success("Opciones Agregadas correctamente.");
    }

    public async Task<Result<string>> StripAllLegacyUserPermissionsAsync(
        int companyId,
        int targetUserId,
        string user = "SYSTEM",
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure(RequiredCompanyError);

        var scope = await EnsureLegacyCompanyAdminAccessAsync(companyId, targetUserId, ct);
        if (scope.IsFailure)
            return Result<string>.Failure(scope.Error, scope.ErrorCode);

        var targetUser = await FindCompanyUserAsync(companyId, targetUserId, ct);
        if (targetUser == null)
            return Result<string>.Failure(UserNotFoundError, "USER_NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var overrides = await _dbContext.UserPermissionOverrides
            .IgnoreQueryFilters()
            .Where(o => o.UserId == targetUserId && o.CompanyId == companyId && !o.IsDeleted)
            .ToListAsync(ct);

        foreach (var ov in overrides)
        {
            ov.IsDeleted = true;
            ov.DeletedAtUtc = now;
            ov.DeletedBy = actor;
            ov.UpdatedAtUtc = now;
            ov.UpdatedBy = actor;
        }

        var inherited = await LoadRolePermissionsByNodeAsync(targetUserId, companyId, ct);
        foreach (var kvp in inherited)
        {
            if (kvp.Value.View)
                UpsertOverride(overrides, targetUserId, companyId, kvp.Key, Permissions.View, false, actor);
            if (kvp.Value.Update)
                UpsertOverride(overrides, targetUserId, companyId, kvp.Key, Permissions.Update, false, actor);
            if (kvp.Value.Delete)
                UpsertOverride(overrides, targetUserId, companyId, kvp.Key, Permissions.Delete, false, actor);
        }

        await _dbContext.SaveChangesAsync(ct);
        await _permissionService.InvalidateUserCacheAsync(targetUserId, companyId, ct);
        return Result<string>.Success("Se quitaron todos los permisos.");
    }
}
