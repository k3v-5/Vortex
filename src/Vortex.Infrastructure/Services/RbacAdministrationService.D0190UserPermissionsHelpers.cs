using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RbacAdministrationService
{
    private async Task<SystemUser?> FindCompanyUserAsync(int companyId, int userId, CancellationToken ct)
    {
        if (userId <= 0)
            return null;

        var user = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, ct);
        if (user == null)
            return null;

        if (user.DefaultCompanyId == companyId)
            return user;

        bool hasCompanyAccess = await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AnyAsync(uca => uca.UserId == userId && uca.CompanyId == companyId && uca.IsActive && !uca.IsDeleted, ct);

        return hasCompanyAccess ? user : null;
    }

    private async Task<Dictionary<int, (bool View, bool Update, bool Delete)>> LoadRolePermissionsByNodeAsync(
        int userId,
        int companyId,
        CancellationToken ct)
    {
        var roleIds = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ura => ura.UserId == userId && !ura.IsDeleted && (ura.CompanyId == null || ura.CompanyId == companyId))
            .Select(ura => ura.RoleId)
            .Distinct()
            .ToListAsync(ct);

        if (roleIds.Count == 0)
            return new Dictionary<int, (bool, bool, bool)>();

        var rolePerms = await _dbContext.RoleMenuPermissions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => roleIds.Contains(p.RoleId) && !p.IsDeleted && (p.CompanyId == null || p.CompanyId == companyId))
            .ToListAsync(ct);

        var dict = new Dictionary<int, (bool View, bool Update, bool Delete)>();
        foreach (var p in rolePerms)
        {
            dict.TryGetValue(p.MenuNodeId, out var current);
            dict[p.MenuNodeId] = (current.View || p.CanView, current.Update || p.CanUpdate, current.Delete || p.CanDelete);
        }
        return dict;
    }

    private void ApplyDelta(
        List<UserPermissionOverride> cache,
        int targetUserId,
        int companyId,
        IReadOnlyList<int>? grantIds,
        IReadOnlyList<int>? revokeIds,
        string permission,
        string actor)
    {
        if (grantIds != null)
        {
            foreach (int nodeId in grantIds.Where(id => id > 0).Distinct())
                UpsertOverride(cache, targetUserId, companyId, nodeId, permission, true, actor);
        }

        if (revokeIds != null)
        {
            foreach (int nodeId in revokeIds.Where(id => id > 0).Distinct())
                UpsertOverride(cache, targetUserId, companyId, nodeId, permission, false, actor);
        }
    }

    private void UpsertOverride(
        List<UserPermissionOverride> cache,
        int userId,
        int companyId,
        int menuNodeId,
        string permission,
        bool isGranted,
        string actor)
    {
        var now = DateTime.UtcNow;
        var existing = cache.FirstOrDefault(o =>
            o.UserId == userId &&
            o.CompanyId == companyId &&
            o.MenuNodeId == menuNodeId &&
            string.Equals(o.Permission, permission, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            existing.IsGranted = isGranted;
            existing.IsDeleted = false;
            existing.DeletedAtUtc = null;
            existing.DeletedBy = null;
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = actor;
            return;
        }

        var created = new UserPermissionOverride
        {
            UserId = userId,
            CompanyId = companyId,
            MenuNodeId = menuNodeId,
            Permission = permission,
            IsGranted = isGranted,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        cache.Add(created);
        _dbContext.UserPermissionOverrides.Add(created);
    }

    private static bool ResolveEffectiveFlag(bool inherited, List<UserPermissionOverride> overrides, int menuNodeId, string permission)
    {
        var matching = overrides
            .Where(o => (o.MenuNodeId == null || o.MenuNodeId == menuNodeId) && string.Equals(o.Permission, permission, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matching.Any(o => !o.IsGranted))
            return false;
        if (matching.Any(o => o.IsGranted))
            return true;
        return inherited;
    }

    private static string ResolveParentTitle(int? parentId, Dictionary<int, MenuNavigationNode> nodeById, out MenuNavigationNode? parentNode)
    {
        parentNode = null;
        if (!parentId.HasValue || !nodeById.TryGetValue(parentId.Value, out parentNode))
            return string.Empty;
        return parentNode.TitleEs;
    }

    private static bool MatchesFilter(string? value, string? filter)
    {
        if (string.IsNullOrWhiteSpace(filter))
            return true;
        return !string.IsNullOrWhiteSpace(value) && value.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
