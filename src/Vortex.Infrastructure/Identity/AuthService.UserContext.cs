using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Identity;

public partial class AuthService
{
    public async Task<Result<CurrentUserContextDto>> GetCurrentUserContextAsync(
        int userId,
        int companyId,
        CancellationToken ct = default)
    {
        var user = await _context.SystemUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, ct);

        if (user == null)
        {
            return Result<CurrentUserContextDto>.Failure("User not found.", "AUTH_USER_NOT_FOUND");
        }

        var activeCompany = await _context.Companies
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);

        if (activeCompany == null)
        {
            return Result<CurrentUserContextDto>.Failure("Company not found.", "AUTH_COMPANY_NOT_FOUND");
        }

        // Available companies
        List<CompanyDto> availableCompanies;
        if (user.IsSuperAdmin)
        {
            availableCompanies = await _context.Companies
                .IgnoreQueryFilters()
                .Where(c => c.IsActive && !c.IsDeleted)
                .Select(c => new CompanyDto { Id = c.Id, Name = c.BusinessName, TaxId = c.Rfc, IsDemo = c.IsDemo, EnvironmentType = c.EnvironmentType })
                .ToListAsync(ct);
        }
        else
        {
            var accessibleIds = await _context.UserCompanyAccesses
                .IgnoreQueryFilters()
                .Where(uca => uca.UserId == user.Id && uca.IsActive && !uca.IsDeleted)
                .Select(uca => uca.CompanyId)
                .ToListAsync(ct);

            if (!accessibleIds.Contains(companyId))
            {
                return Result<CurrentUserContextDto>.Failure("User does not have access to the requested company.", "AUTH_COMPANY_ACCESS_DENIED");
            }

            availableCompanies = await _context.Companies
                .IgnoreQueryFilters()
                .Where(c => accessibleIds.Contains(c.Id) && c.IsActive && !c.IsDeleted)
                .Select(c => new CompanyDto { Id = c.Id, Name = c.BusinessName, TaxId = c.Rfc, IsDemo = c.IsDemo, EnvironmentType = c.EnvironmentType })
                .ToListAsync(ct);
        }

        // Active roles for company
        var roleAssignments = await _context.UserRoleAssignments
            .IgnoreQueryFilters()
            .Where(ura => ura.UserId == user.Id && (ura.CompanyId == null || ura.CompanyId == companyId) && !ura.IsDeleted)
            .ToListAsync(ct);

        var roleIds = roleAssignments.Select(ra => ra.RoleId).Distinct().ToList();
        var roles = await _context.SecurityRoles
            .IgnoreQueryFilters()
            .Where(r => roleIds.Contains(r.Id) && r.IsActive && !r.IsDeleted)
            .Select(r => r.Code)
            .ToListAsync(ct);

        if (user.IsSuperAdmin && !roles.Contains("SUPER_ADMIN", StringComparer.OrdinalIgnoreCase))
        {
            roles.Add("SUPER_ADMIN");
        }

        // Build permissions matrix for active company
        var permissionsMatrix = new Dictionary<string, PermissionMatrixDto>();
        var nodes = await _context.MenuNavigationNodes
            .IgnoreQueryFilters()
            .Where(n => n.IsActive && !n.IsDeleted && !string.IsNullOrEmpty(n.CanonicalScreenKey))
            .ToListAsync(ct);

        var rolePermissions = await _context.RoleMenuPermissions
            .IgnoreQueryFilters()
            .Where(rmp => roleIds.Contains(rmp.RoleId) && (rmp.CompanyId == null || rmp.CompanyId == companyId) && !rmp.IsDeleted)
            .ToListAsync(ct);

        var overrides = await _context.UserPermissionOverrides
            .IgnoreQueryFilters()
            .Where(upo => upo.UserId == user.Id && (upo.CompanyId == null || upo.CompanyId == companyId) && !upo.IsDeleted)
            .ToListAsync(ct);

        foreach (var node in nodes)
        {
            string key = node.CanonicalScreenKey ?? node.Code;
            if (string.IsNullOrEmpty(key) || permissionsMatrix.ContainsKey(key))
            {
                continue;
            }

            bool canView = user.IsSuperAdmin;
            bool canCreate = user.IsSuperAdmin;
            bool canUpdate = user.IsSuperAdmin;
            bool canDelete = user.IsSuperAdmin;
            bool canExport = user.IsSuperAdmin;
            bool canExecute = user.IsSuperAdmin;

            var nodePerms = rolePermissions.Where(p => p.MenuNodeId == node.Id).ToList();
            if (nodePerms.Count > 0)
            {
                canView = canView || nodePerms.Any(p => p.CanView);
                canCreate = canCreate || nodePerms.Any(p => p.CanCreate);
                canUpdate = canUpdate || nodePerms.Any(p => p.CanUpdate);
                canDelete = canDelete || nodePerms.Any(p => p.CanDelete);
                canExport = canExport || nodePerms.Any(p => p.CanExport);
                canExecute = canExecute || nodePerms.Any(p => p.CanExecute);
            }

            var nodeOverrides = overrides.Where(o => o.MenuNodeId == null || o.MenuNodeId == node.Id).ToList();
            canView = ResolveOverride(canView, Permissions.View, nodeOverrides);
            canCreate = ResolveOverride(canCreate, Permissions.Create, nodeOverrides);
            canUpdate = ResolveOverride(canUpdate, Permissions.Update, nodeOverrides);
            canDelete = ResolveOverride(canDelete, Permissions.Delete, nodeOverrides);
            canExport = ResolveOverride(canExport, Permissions.Export, nodeOverrides);
            canExecute = ResolveOverride(canExecute, Permissions.Execute, nodeOverrides);

            permissionsMatrix[key] = new PermissionMatrixDto
            {
                CanView = canView,
                CanCreate = canCreate,
                CanUpdate = canUpdate,
                CanDelete = canDelete,
                CanExport = canExport,
                CanExecute = canExecute
            };
        }

        var dto = new CurrentUserContextDto
        {
            User = new UserInfoResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                ActiveCompanyId = companyId,
                IsSuperAdmin = user.IsSuperAdmin,
                Roles = roles
            },
            ActiveCompany = new CompanyDto
            {
                Id = activeCompany.Id,
                Name = activeCompany.BusinessName,
                TaxId = activeCompany.Rfc,
                IsDemo = activeCompany.IsDemo,
                EnvironmentType = activeCompany.EnvironmentType
            },
            AvailableCompanies = availableCompanies,
            Roles = roles,
            Permissions = permissionsMatrix
        };

        return Result<CurrentUserContextDto>.Success(dto);
    }

    private static bool ResolveOverride(bool basePermission, string permissionName, List<UserPermissionOverride> overrides)
    {
        var matches = overrides
            .Where(o => string.Equals(o.Permission, permissionName, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (matches.Count == 0) return basePermission;
        if (matches.Any(o => !o.IsGranted)) return false;
        return matches.Any(o => o.IsGranted) || basePermission;
    }
}
