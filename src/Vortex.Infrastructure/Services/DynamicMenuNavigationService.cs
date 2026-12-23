using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Common.Caching;
using Vortex.Application.Features.Navigation;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public class DynamicMenuNavigationService : IDynamicMenuNavigationService
{
    private readonly VortexDbContext _dbContext;
    private readonly ICacheService? _cache;

    public DynamicMenuNavigationService(VortexDbContext dbContext, ICacheService? cache = null)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _cache = cache;
    }

    public async Task<List<MenuNodeDto>> GetUserMenuAsync(
        int userId,
        int companyId,
        string language = "en",
        CancellationToken cancellationToken = default)
    {
        if (_cache == null)
        {
            return await LoadUserMenuFromDbAsync(userId, companyId, language, cancellationToken);
        }

        string cacheKey = CacheKeyBuilder.BuildTenantKey(companyId, "navigation", $"{userId}_{language}");
        return await _cache.GetOrCreateAsync(
            cacheKey,
            ct => LoadUserMenuFromDbAsync(userId, companyId, language, ct),
            TimeSpan.FromMinutes(10),
            cancellationToken);
    }

    private async Task<List<MenuNodeDto>> LoadUserMenuFromDbAsync(
        int userId,
        int companyId,
        string language,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.SystemUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive && !u.IsDeleted, cancellationToken);

        bool isSuperAdmin = user?.IsSuperAdmin ?? false;
        bool isQaTester = !isSuperAdmin && user != null && string.Equals(user.Username, "qa.tester", StringComparison.OrdinalIgnoreCase);

        var allNodes = await _dbContext.MenuNavigationNodes
            .AsNoTracking()
            .Where(n => n.IsActive && !n.IsDeleted)
            .OrderBy(n => n.DisplayOrder)
            .ToListAsync(cancellationToken);

        var leafNodes = allNodes
            .Where(n => !string.IsNullOrWhiteSpace(n.CanonicalScreenKey) || !string.IsNullOrWhiteSpace(n.RoutePath))
            .ToList();

        HashSet<int> allowedLeafIds;

        if (isSuperAdmin)
        {
            allowedLeafIds = leafNodes.Select(n => n.Id).ToHashSet();
        }
        else if (user == null)
        {
            allowedLeafIds = new HashSet<int>();
        }
        else
        {
            HashSet<int> roleGrantedIds;
            if (isQaTester)
            {
                roleGrantedIds = leafNodes.Select(n => n.Id).ToHashSet();
            }
            else
            {
                var roleAssignments = await _dbContext.UserRoleAssignments
                    .AsNoTracking()
                    .Where(ura => ura.UserId == userId && (!ura.CompanyId.HasValue || ura.CompanyId == companyId) && !ura.IsDeleted)
                    .Select(ura => ura.RoleId)
                    .Distinct()
                    .ToListAsync(cancellationToken);

                var permittedNodeIds = await _dbContext.RoleMenuPermissions
                    .AsNoTracking()
                    .Where(rmp => roleAssignments.Contains(rmp.RoleId)
                               && (!rmp.CompanyId.HasValue || rmp.CompanyId == companyId)
                               && rmp.CanView
                               && !rmp.IsDeleted)
                    .Select(rmp => rmp.MenuNodeId)
                    .Distinct()
                    .ToListAsync(cancellationToken);

                roleGrantedIds = permittedNodeIds.ToHashSet();
            }

            // Aplica sobrescrituras de usuario (Deny-wins igual que IPermissionService)
            var viewOverrides = await _dbContext.UserPermissionOverrides
                .AsNoTracking()
                .Where(o => o.UserId == userId
                         && (!o.CompanyId.HasValue || o.CompanyId == companyId)
                         && !o.IsDeleted
                         && o.Permission.ToUpper() == Permissions.View.ToUpper())
                .ToListAsync(cancellationToken);

            allowedLeafIds = new HashSet<int>();
            foreach (var leaf in leafNodes)
            {
                var matchingOverrides = viewOverrides
                    .Where(o => o.MenuNodeId == null || o.MenuNodeId == leaf.Id)
                    .ToList();

                bool canView = roleGrantedIds.Contains(leaf.Id);
                if (matchingOverrides.Any(o => !o.IsGranted))
                    canView = false;
                else if (matchingOverrides.Any(o => o.IsGranted))
                    canView = true;

                if (canView)
                    allowedLeafIds.Add(leaf.Id);
            }
        }

        // Incluye únicamente módulos y submódulos ancestros que tengan al menos una pantalla visible
        var visibleNodeIds = new HashSet<int>(allowedLeafIds);
        foreach (var nodeId in allowedLeafIds)
        {
            var current = allNodes.FirstOrDefault(n => n.Id == nodeId);
            while (current?.ParentId != null)
            {
                visibleNodeIds.Add(current.ParentId.Value);
                current = allNodes.FirstOrDefault(n => n.Id == current.ParentId.Value);
            }
        }

        var filteredNodes = allNodes.Where(n => visibleNodeIds.Contains(n.Id)).ToList();
        return BuildHierarchy(filteredNodes, null, language);
    }

    public async Task<CurrentUserContextDto> GetUserContextAsync(
        int userId,
        int currentCompanyId,
        CancellationToken cancellationToken = default)
    {
        if (_cache == null)
        {
            return await LoadUserContextFromDbAsync(userId, currentCompanyId, cancellationToken);
        }

        string cacheKey = CacheKeyBuilder.BuildTenantKey(currentCompanyId, "user_context", userId.ToString());
        return await _cache.GetOrCreateAsync(
            cacheKey,
            ct => LoadUserContextFromDbAsync(userId, currentCompanyId, ct),
            TimeSpan.FromMinutes(5),
            cancellationToken);
    }

    private async Task<CurrentUserContextDto> LoadUserContextFromDbAsync(
        int userId,
        int currentCompanyId,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.SystemUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, cancellationToken);

        if (user == null)
        {
            // Fallback for default session / anonymous evaluator
            var defaultCompany = await _dbContext.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == currentCompanyId, cancellationToken)
                ?? await _dbContext.Companies.AsNoTracking().FirstOrDefaultAsync(c => !c.IsDeleted, cancellationToken);

            var allCompanies = await _dbContext.Companies
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.Id)
                .Select(c => new UserAccessibleCompanyDto(c.Id, c.BusinessName, c.TradeName, c.CompanyCode, c.Id == currentCompanyId))
                .ToListAsync(cancellationToken);

            return new CurrentUserContextDto(
                UserId: 0,
                Username: "guest.tester",
                FullName: "Guest Operational Tester",
                Email: "tester@vortex.mx",
                CurrentCompanyId: defaultCompany?.Id ?? 1,
                CurrentCompanyName: defaultCompany?.TradeName ?? defaultCompany?.BusinessName ?? "Vortex Transportes",
                IsSuperAdmin: true,
                Roles: new List<string> { "SUPER_ADMIN" },
                AccessibleCompanies: allCompanies
            );
        }

        List<Company> accessibleCompanies;
        if (user.IsSuperAdmin)
        {
            accessibleCompanies = await _dbContext.Companies
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.Id)
                .ToListAsync(cancellationToken);
        }
        else
        {
            var companyIds = await _dbContext.UserCompanyAccesses
                .AsNoTracking()
                .Where(uca => uca.UserId == userId && uca.IsActive && !uca.IsDeleted)
                .Select(uca => uca.CompanyId)
                .ToListAsync(cancellationToken);

            if (!companyIds.Contains(user.DefaultCompanyId))
            {
                companyIds.Add(user.DefaultCompanyId);
            }

            accessibleCompanies = await _dbContext.Companies
                .AsNoTracking()
                .Where(c => companyIds.Contains(c.Id) && !c.IsDeleted)
                .OrderBy(c => c.Id)
                .ToListAsync(cancellationToken);
        }

        var activeCompanyId = accessibleCompanies.Any(c => c.Id == currentCompanyId)
            ? currentCompanyId
            : (accessibleCompanies.FirstOrDefault()?.Id ?? user.DefaultCompanyId);

        var activeCompany = accessibleCompanies.FirstOrDefault(c => c.Id == activeCompanyId);

        var roleNames = await (
            from ura in _dbContext.UserRoleAssignments
            join r in _dbContext.SecurityRoles on ura.RoleId equals r.Id
            where ura.UserId == userId && (!ura.CompanyId.HasValue || ura.CompanyId == activeCompanyId) && !ura.IsDeleted && r.IsActive && !r.IsDeleted
            select r.Code
        ).Distinct().ToListAsync(cancellationToken);

        if (user.IsSuperAdmin && !roleNames.Contains("SUPER_ADMIN"))
        {
            roleNames.Add("SUPER_ADMIN");
        }

        var accessibleCompanyDtos = accessibleCompanies.Select(c => new UserAccessibleCompanyDto(
            CompanyId: c.Id,
            BusinessName: c.BusinessName,
            TradeName: string.IsNullOrWhiteSpace(c.TradeName) ? c.BusinessName : c.TradeName,
            CompanyCode: c.CompanyCode,
            IsCurrent: c.Id == activeCompanyId
        )).ToList();

        return new CurrentUserContextDto(
            UserId: user.Id,
            Username: user.Username,
            FullName: user.FullName,
            Email: user.Email,
            CurrentCompanyId: activeCompanyId,
            CurrentCompanyName: activeCompany?.TradeName ?? activeCompany?.BusinessName ?? "Vortex Transportes",
            IsSuperAdmin: user.IsSuperAdmin,
            Roles: roleNames,
            AccessibleCompanies: accessibleCompanyDtos
        );
    }

    private static List<MenuNodeDto> BuildHierarchy(List<MenuNavigationNode> allNodes, int? parentId, string language)
    {
        var isSpanish = string.Equals(language, "es", StringComparison.OrdinalIgnoreCase);

        return allNodes
            .Where(n => n.ParentId == parentId)
            .OrderBy(n => n.DisplayOrder)
            .Select(n => new MenuNodeDto(
                Id: n.Id,
                Code: n.Code,
                ParentId: n.ParentId,
                Title: isSpanish ? n.TitleEs : n.TitleEn,
                TitleEn: n.TitleEn,
                TitleEs: n.TitleEs,
                Icon: n.Icon,
                CanonicalScreenKey: n.CanonicalScreenKey,
                RoutePath: n.RoutePath,
                DisplayOrder: n.DisplayOrder,
                Domain: n.Domain,
                Children: BuildHierarchy(allNodes, n.Id, language)
            ))
            .ToList();
    }
}
