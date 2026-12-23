using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Authorization;

public partial class PermissionService
{
    private static PermissionMatrixDto BuildSuperAdminMatrix(
        int userId,
        int companyId,
        List<MenuNavigationNode> allNodes)
    {
        var screens = new Dictionary<string, PermissionMatrixDto>(StringComparer.OrdinalIgnoreCase);
        var nodes = new Dictionary<int, PermissionMatrixDto>();

        var fullPerm = new PermissionMatrixDto
        {
            CanView = true,
            CanCreate = true,
            CanUpdate = true,
            CanDelete = true,
            CanExport = true,
            CanExecute = true,
            UserId = userId,
            CompanyId = companyId,
            IsSuperAdmin = true
        };

        foreach (var node in allNodes)
        {
            nodes[node.Id] = fullPerm;

            if (!string.IsNullOrWhiteSpace(node.CanonicalScreenKey))
                screens[node.CanonicalScreenKey] = fullPerm;
            if (!string.IsNullOrWhiteSpace(node.Code) && !screens.ContainsKey(node.Code))
                screens[node.Code] = fullPerm;
            if (!string.IsNullOrWhiteSpace(node.ScreenKey) && !screens.ContainsKey(node.ScreenKey))
                screens[node.ScreenKey] = fullPerm;
        }

        return new PermissionMatrixDto
        {
            CanView = true,
            CanCreate = true,
            CanUpdate = true,
            CanDelete = true,
            CanExport = true,
            CanExecute = true,
            UserId = userId,
            CompanyId = companyId,
            IsSuperAdmin = true,
            Screens = screens,
            Nodes = nodes
        };
    }

    private static PermissionMatrixDto BuildQaTesterMatrix(
        int userId,
        int companyId,
        List<MenuNavigationNode> allNodes)
    {
        var screens = new Dictionary<string, PermissionMatrixDto>(StringComparer.OrdinalIgnoreCase);
        var nodes = new Dictionary<int, PermissionMatrixDto>();

        // Decision D8: qa.tester has View, Create, Update, Export, Execute across all nodes, but CanDelete is strictly false
        var qaPerm = new PermissionMatrixDto
        {
            CanView = true,
            CanCreate = true,
            CanUpdate = true,
            CanDelete = false, // Strictly false per D8
            CanExport = true,
            CanExecute = true,
            UserId = userId,
            CompanyId = companyId,
            IsSuperAdmin = false
        };

        foreach (var node in allNodes)
        {
            nodes[node.Id] = qaPerm;

            if (!string.IsNullOrWhiteSpace(node.CanonicalScreenKey))
                screens[node.CanonicalScreenKey] = qaPerm;
            if (!string.IsNullOrWhiteSpace(node.Code) && !screens.ContainsKey(node.Code))
                screens[node.Code] = qaPerm;
            if (!string.IsNullOrWhiteSpace(node.ScreenKey) && !screens.ContainsKey(node.ScreenKey))
                screens[node.ScreenKey] = qaPerm;
        }

        return new PermissionMatrixDto
        {
            CanView = true,
            CanCreate = true,
            CanUpdate = true,
            CanDelete = false,
            CanExport = true,
            CanExecute = true,
            UserId = userId,
            CompanyId = companyId,
            IsSuperAdmin = false,
            Screens = screens,
            Nodes = nodes
        };
    }

    private static PermissionMatrixDto BuildStandardMatrix(
        int userId,
        int companyId,
        List<MenuNavigationNode> allNodes,
        List<RoleMenuPermission> rolePermissions,
        List<UserPermissionOverride> overrides)
    {
        var screens = new Dictionary<string, PermissionMatrixDto>(StringComparer.OrdinalIgnoreCase);
        var nodes = new Dictionary<int, PermissionMatrixDto>();

        var rolePermsByNode = rolePermissions.ToLookup(p => p.MenuNodeId);
        var globalOverrides = overrides.Where(o => o.MenuNodeId == null).ToList();
        var overridesByNode = overrides
            .Where(o => o.MenuNodeId.HasValue)
            .ToLookup(o => o.MenuNodeId!.Value);

        foreach (var node in allNodes)
        {
            var nodeRolePerms = rolePermsByNode[node.Id];

            // Aggregate role permissions (OR)
            bool canView = nodeRolePerms.Any(p => p.CanView);
            bool canCreate = nodeRolePerms.Any(p => p.CanCreate);
            bool canUpdate = nodeRolePerms.Any(p => p.CanUpdate);
            bool canDelete = nodeRolePerms.Any(p => p.CanDelete);
            bool canExport = nodeRolePerms.Any(p => p.CanExport);
            bool canExecute = nodeRolePerms.Any(p => p.CanExecute);

            // Apply overrides with Deny-wins rule:
            // An override can be node-specific or global (MenuNodeId == null).
            var specificOverrides = overridesByNode[node.Id];
            var nodeOverrides = globalOverrides.Count == 0
                ? specificOverrides.ToList()
                : globalOverrides.Concat(specificOverrides).ToList();

            canView = ResolvePermission(canView, Permissions.View, nodeOverrides);
            canCreate = ResolvePermission(canCreate, Permissions.Create, nodeOverrides);
            canUpdate = ResolvePermission(canUpdate, Permissions.Update, nodeOverrides);
            canDelete = ResolvePermission(canDelete, Permissions.Delete, nodeOverrides);
            canExport = ResolvePermission(canExport, Permissions.Export, nodeOverrides);
            canExecute = ResolvePermission(canExecute, Permissions.Execute, nodeOverrides);

            var nodePermDto = new PermissionMatrixDto
            {
                CanView = canView,
                CanCreate = canCreate,
                CanUpdate = canUpdate,
                CanDelete = canDelete,
                CanExport = canExport,
                CanExecute = canExecute,
                UserId = userId,
                CompanyId = companyId,
                IsSuperAdmin = false
            };

            nodes[node.Id] = nodePermDto;

            if (!string.IsNullOrWhiteSpace(node.CanonicalScreenKey))
                screens[node.CanonicalScreenKey] = nodePermDto;
            if (!string.IsNullOrWhiteSpace(node.Code) && !screens.ContainsKey(node.Code))
                screens[node.Code] = nodePermDto;
            if (!string.IsNullOrWhiteSpace(node.ScreenKey) && !screens.ContainsKey(node.ScreenKey))
                screens[node.ScreenKey] = nodePermDto;
        }

        return new PermissionMatrixDto
        {
            UserId = userId,
            CompanyId = companyId,
            IsSuperAdmin = false,
            Screens = screens,
            Nodes = nodes
        };
    }

    private static bool ResolvePermission(
        bool basePermission,
        string permissionName,
        List<UserPermissionOverride> overrides)
    {
        var matchingOverrides = overrides
            .Where(o => string.Equals(o.Permission, permissionName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matchingOverrides.Count == 0)
        {
            return basePermission;
        }

        // In conflict resolution, DENY WINS unconditionally!
        if (matchingOverrides.Any(o => !o.IsGranted))
        {
            return false;
        }

        // Grant override adds permission
        if (matchingOverrides.Any(o => o.IsGranted))
        {
            return true;
        }

        return basePermission;
    }
}
