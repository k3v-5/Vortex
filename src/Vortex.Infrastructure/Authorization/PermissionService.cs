using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Caching;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Caching;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Authorization;

/// <summary>
/// Authoritative implementation of IPermissionService managing multi-level permission evaluation,
/// role aggregation, user overrides (deny-wins), company isolation, and 5-minute ICacheService caching.
/// </summary>
public partial class PermissionService : IPermissionService
{
    private static readonly TimeSpan DefaultCacheExpiration = TimeSpan.FromMinutes(5);

    private readonly VortexDbContext _dbContext;
    private readonly ICacheService _cache;
    private readonly ILogger<PermissionService> _logger;

    public PermissionService(
        VortexDbContext dbContext,
        ICacheService cache,
        ILogger<PermissionService> logger,
        IMemoryCache? memoryCache = null)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public PermissionService(
        VortexDbContext dbContext,
        IMemoryCache memoryCache,
        ILogger<PermissionService> logger)
        : this(
            dbContext,
            new MemoryCacheAdapter(memoryCache ?? throw new ArgumentNullException(nameof(memoryCache))),
            logger,
            memoryCache)
    {
    }

    public async Task<Result<PermissionMatrixDto>> GetUserPermissionsAsync(
        int userId,
        int companyId,
        CancellationToken ct = default)
    {
        string cacheKey = GetCacheKey(userId, companyId);
        var cachedMatrix = await _cache.GetAsync<PermissionMatrixDto>(cacheKey, ct);
        if (cachedMatrix != null)
        {
            return Result<PermissionMatrixDto>.Success(cachedMatrix);
        }

        var user = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, ct);

        if (user == null || !user.IsActive)
        {
            return Result<PermissionMatrixDto>.Failure("User was not found or is inactive.", "AUTH_USER_NOT_FOUND");
        }

        // Validate company access for non-superadmins
        if (!user.IsSuperAdmin)
        {
            bool hasAccess = await _dbContext.UserCompanyAccesses
                .IgnoreQueryFilters()
                .AsNoTracking()
                .AnyAsync(a => a.UserId == userId && a.CompanyId == companyId && a.IsActive && !a.IsDeleted, ct);

            if (!hasAccess)
            {
                return Result<PermissionMatrixDto>.Failure("User does not have access to the specified company.", "AUTH_COMPANY_ACCESS_DENIED");
            }
        }

        // Load all active menu navigation nodes
        var allNodes = await _dbContext.MenuNavigationNodes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(n => n.IsActive && !n.IsDeleted)
            .ToListAsync(ct);

        PermissionMatrixDto matrix;

        // 1. SuperAdmin: All permissions granted across all nodes
        if (user.IsSuperAdmin)
        {
            matrix = BuildSuperAdminMatrix(userId, companyId, allNodes);
            await CacheMatrixAsync(cacheKey, userId, matrix, ct);
            return Result<PermissionMatrixDto>.Success(matrix);
        }

        // 2. Standard role and override evaluation (including qa.tester via seeded Role 11 QA_EVALUATOR + Deny Delete override)
        var roleAssignments = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ura => ura.UserId == userId && (ura.CompanyId == null || ura.CompanyId == companyId) && !ura.IsDeleted)
            .Select(ura => ura.RoleId)
            .Distinct()
            .ToListAsync(ct);

        var rolePermissions = await _dbContext.RoleMenuPermissions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(rmp => roleAssignments.Contains(rmp.RoleId) && (rmp.CompanyId == null || rmp.CompanyId == companyId) && !rmp.IsDeleted)
            .ToListAsync(ct);

        var overrides = await _dbContext.UserPermissionOverrides
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(upo => upo.UserId == userId && (upo.CompanyId == null || upo.CompanyId == companyId) && !upo.IsDeleted)
            .ToListAsync(ct);

        matrix = BuildStandardMatrix(userId, companyId, allNodes, rolePermissions, overrides);
        await CacheMatrixAsync(cacheKey, userId, matrix, ct);
        return Result<PermissionMatrixDto>.Success(matrix);
    }

    public async Task<Result<bool>> HasPermissionAsync(
        int userId,
        int companyId,
        string screenKey,
        string permission,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(screenKey) || string.IsNullOrWhiteSpace(permission))
        {
            return Result<bool>.Success(false);
        }

        var matrixResult = await GetUserPermissionsAsync(userId, companyId, ct);
        if (matrixResult.IsFailure)
        {
            return Result<bool>.Failure(matrixResult.Error, matrixResult.ErrorCode);
        }

        var matrix = matrixResult.Value;
        bool hasPerm = matrix.HasPermission(screenKey, permission);
        return Result<bool>.Success(hasPerm);
    }

    public async Task<Result<bool>> HasNodePermissionAsync(
        int userId,
        int companyId,
        int menuNodeId,
        string permission,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(permission))
        {
            return Result<bool>.Success(false);
        }

        var matrixResult = await GetUserPermissionsAsync(userId, companyId, ct);
        if (matrixResult.IsFailure)
        {
            return Result<bool>.Failure(matrixResult.Error, matrixResult.ErrorCode);
        }

        var matrix = matrixResult.Value;
        bool hasPerm = matrix.HasNodePermission(menuNodeId, permission);
        return Result<bool>.Success(hasPerm);
    }

    public async Task InvalidateUserCacheAsync(int userId, int? companyId = null, CancellationToken ct = default)
    {
        if (companyId.HasValue)
        {
            string key = GetCacheKey(userId, companyId.Value);
            await _cache.RemoveAsync(key, ct);
        }
        else
        {
            await _cache.RemoveByPrefixAsync(GetUserTag(userId), ct);
        }
    }

    private static string GetCacheKey(int userId, int companyId) =>
        CacheKeyBuilder.BuildTenantKey(companyId, "permissions", userId.ToString());

    private static string GetUserTag(int userId) => $"user_permissions:{userId}";

    private async Task CacheMatrixAsync(string key, int userId, PermissionMatrixDto matrix, CancellationToken ct)
    {
        var options = CacheEntryOptions.L2Only(DefaultCacheExpiration, new[] { GetUserTag(userId) });
        await _cache.SetAsync(key, matrix, options, ct);
    }
}
