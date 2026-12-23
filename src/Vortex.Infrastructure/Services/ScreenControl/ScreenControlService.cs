using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Vortex.Application.Common.Caching;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Caching;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.ScreenControl;

public partial class ScreenControlService : IScreenControlService
{
    private const string FlagsCacheTag = "screen_control_flags";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    private readonly VortexDbContext _db;
    private readonly IPermissionService _permissionService;
    private readonly ICacheService _cache;

    public ScreenControlService(
        VortexDbContext db,
        IPermissionService permissionService,
        ICacheService cache,
        IMemoryCache? memoryCache = null)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
    }

    public ScreenControlService(
        VortexDbContext db,
        IPermissionService permissionService,
        IMemoryCache cache)
        : this(
            db,
            permissionService,
            new MemoryCacheAdapter(cache ?? throw new ArgumentNullException(nameof(cache))),
            cache)
    {
    }

    public async Task<Result<EffectiveScreenManifestDto>> GetEffectiveManifestForUserAsync(
        int userId,
        int companyId,
        string screenKey,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(screenKey))
            return Result<EffectiveScreenManifestDto>.Failure("ScreenKey es obligatorio.", "VALIDATION_ERROR");

        var manifest = await LoadManifestWithChildrenAsync(screenKey, ct);

        PermissionMatrixDto? permMatrix = null;
        if (!isSuperAdmin)
        {
            var viewPerm = await _permissionService.HasPermissionAsync(userId, companyId, screenKey, "view", ct);
            var permMatrixRes = await _permissionService.GetUserPermissionsAsync(userId, companyId, ct);
            permMatrix = (permMatrixRes != null && permMatrixRes.IsSuccess) ? permMatrixRes.Value : null;

            bool hasDirectView = (viewPerm != null && viewPerm.IsSuccess && viewPerm.Value)
                || (permMatrix?.HasPermission(screenKey, "view") ?? false);
            bool hasNodeView = manifest?.MenuNodeId is int nodeId
                && (permMatrix?.HasNodePermission(nodeId, "view") ?? false);

            if (!hasDirectView && !hasNodeView)
            {
                return Result<EffectiveScreenManifestDto>.Failure(
                    $"Acceso denegado al manifiesto de la pantalla '{screenKey}'.",
                    "AUTH-403");
            }
        }

        if (manifest == null || !manifest.IsActive)
        {
            return Result<EffectiveScreenManifestDto>.Failure(
                $"No existe un manifiesto de control activo para '{screenKey}'.",
                "NOT_FOUND");
        }

        bool canUpdate = isSuperAdmin || HasScreenOrNodePermission(permMatrix, screenKey, manifest.MenuNodeId, "update");
        bool canExecute = isSuperAdmin || HasScreenOrNodePermission(permMatrix, screenKey, manifest.MenuNodeId, "execute");

        string callerSensitivity = ScreenSensitivityResolver.ResolveMaxSensitivity(
            isSuperAdmin, roles, canExecute, canUpdate);
        int callerRank = ScreenSensitivityLevels.GetRank(callerSensitivity);
        int manifestFloorRank = ScreenSensitivityLevels.GetRank(manifest.MinSensitivityLevel);

        if (!isSuperAdmin && callerRank < manifestFloorRank)
        {
            return Result<EffectiveScreenManifestDto>.Failure(
                $"Nivel de sensibilidad insuficiente ({callerSensitivity}) para '{screenKey}' (requiere {manifest.MinSensitivityLevel}).",
                "SENSITIVITY_DENIED");
        }

        var orderedFields = manifest.Fields
            .Where(f => !f.IsDeleted)
            .OrderBy(f => f.DisplayOrder)
            .ThenBy(f => f.Id)
            .ToList();

        var allowedFields = orderedFields
            .Where(f => ScreenSensitivityLevels.GetRank(f.SensitivityLevel) <= callerRank)
            .Select(f => new ScreenFieldSpecDto(
                f.Id, f.FieldKey, f.DomTargetId, f.LabelEs, f.LabelEn,
                f.DataType, f.IsRequired, f.ValidationRuleExpr, f.HelpTextEs, f.HelpTextEn,
                ScreenSensitivityLevels.Normalize(f.SensitivityLevel), f.DisplayOrder))
            .ToList();

        int filteredOutCount = orderedFields.Count - allowedFields.Count;

        var effectiveActions = manifest.Actions
            .Where(a => !a.IsDeleted)
            .OrderBy(a => a.DisplayOrder)
            .ThenBy(a => a.Id)
            .Select(a =>
            {
                bool permitted = isSuperAdmin || HasScreenOrNodePermission(permMatrix, screenKey, manifest.MenuNodeId, a.RequiredRbacAction);
                return new ScreenActionSpecDto(
                    a.Id, a.ActionKey, a.DomTargetId, a.LabelEs, a.LabelEn,
                    a.RequiredRbacAction, a.PreconditionsJson, a.DisplayOrder, permitted);
            })
            .Where(a => a.IsPermitted)
            .ToList();

        var mergedRules = MergeRulesForCompany(manifest.BusinessRuleBindings, companyId);
        var flagsResult = await GetEffectiveFlagsAsync(companyId, ct);

        return Result<EffectiveScreenManifestDto>.Success(new EffectiveScreenManifestDto(
            manifest.ScreenKey,
            manifest.MenuNodeId,
            manifest.ModuleCode,
            manifest.RoutePath,
            manifest.TitleEs,
            manifest.TitleEn,
            manifest.PurposeEs,
            manifest.PurposeEn,
            manifest.RequiredPermission,
            ScreenSensitivityLevels.Normalize(manifest.MinSensitivityLevel),
            callerSensitivity,
            filteredOutCount,
            manifest.Version,
            allowedFields,
            effectiveActions,
            mergedRules,
            flagsResult.Value));
    }

    public async Task<Result<EffectiveFeatureFlagsDto>> GetEffectiveFlagsAsync(int companyId, CancellationToken ct = default)
    {
        string cacheKey = BuildFlagsCacheKey(companyId);
        var cached = await _cache.GetAsync<EffectiveFeatureFlagsDto>(cacheKey, ct);
        if (cached != null)
        {
            return Result<EffectiveFeatureFlagsDto>.Success(cached);
        }

        var rawFlags = await _db.TenantFeatureFlags
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(f => !f.IsDeleted && (f.CompanyId == 0 || f.CompanyId == companyId))
            .ToListAsync(ct);

        var resolved = rawFlags
            .GroupBy(f => f.FlagKey, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var tenantRow = g.FirstOrDefault(x => x.CompanyId == companyId);
                var globalRow = g.FirstOrDefault(x => x.CompanyId == 0);
                var winner = tenantRow ?? globalRow!;
                bool isTenantOverride = tenantRow != null && companyId > 0;
                return new EffectiveFeatureFlagEntryDto(
                    winner.FlagKey,
                    winner.IsEnabled,
                    winner.FlagValue,
                    winner.Category,
                    isTenantOverride ? "TENANT_OVERRIDE" : "GLOBAL",
                    winner.CompanyId,
                    !string.IsNullOrWhiteSpace(winner.DescriptionEs) ? winner.DescriptionEs : (globalRow?.DescriptionEs ?? string.Empty),
                    !string.IsNullOrWhiteSpace(winner.DescriptionEn) ? winner.DescriptionEn : (globalRow?.DescriptionEn ?? string.Empty));
            })
            .OrderBy(x => x.Category)
            .ThenBy(x => x.FlagKey)
            .ToList();

        var dto = new EffectiveFeatureFlagsDto(
            companyId,
            GetFlagString(resolved, "Copilot.LlmMode", "LOCAL_LLM"),
            GetFlagBool(resolved, "Copilot.RagEnabled", true),
            GetFlagBool(resolved, "Copilot.UiFocusEnabled", true),
            GetFlagBool(resolved, "Copilot.VisualGuidesEnabled", true),
            GetFlagBool(resolved, "Copilot.AllowRecordLevelLookup", true),
            GetFlagBool(resolved, "Copilot.PiiMaskingRequired", true),
            resolved);

        await _cache.SetAsync(cacheKey, dto, CacheEntryOptions.WithTags(CacheDuration, FlagsCacheTag), ct);
        return Result<EffectiveFeatureFlagsDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ScreenManifestSummaryDto>>> GetAllManifestSummariesAsync(int companyId, CancellationToken ct = default)
    {
        var manifests = await _db.ScreenManifests
            .AsNoTracking()
            .Include(m => m.Fields)
            .Include(m => m.Actions)
            .Include(m => m.BusinessRuleBindings)
            .Where(m => !m.IsDeleted)
            .OrderBy(m => m.MenuNodeId ?? int.MaxValue)
            .ThenBy(m => m.ScreenKey)
            .ToListAsync(ct);

        var summaries = manifests.Select(m =>
        {
            var activeFields = m.Fields.Where(f => !f.IsDeleted).ToList();
            var mergedRules = MergeRulesForCompany(m.BusinessRuleBindings, companyId);
            int sensitiveCount = activeFields.Count(f => ScreenSensitivityLevels.GetRank(f.SensitivityLevel) >= 2);
            return new ScreenManifestSummaryDto(
                m.Id, m.ScreenKey, m.MenuNodeId, m.ModuleCode, m.RoutePath,
                m.TitleEs, m.TitleEn, m.PurposeEs, m.PurposeEn, m.RequiredPermission,
                ScreenSensitivityLevels.Normalize(m.MinSensitivityLevel),
                m.Version, m.IsActive,
                activeFields.Count,
                sensitiveCount,
                m.Actions.Count(a => !a.IsDeleted),
                mergedRules.Count);
        }).ToList();

        return Result<IReadOnlyList<ScreenManifestSummaryDto>>.Success(summaries);
    }

    public async Task<Result<ScreenManifestDetailDto>> GetManifestDetailForAdminAsync(int companyId, string screenKey, CancellationToken ct = default)
    {
        var manifest = await LoadManifestWithChildrenAsync(screenKey, ct);
        if (manifest == null)
        {
            return Result<ScreenManifestDetailDto>.Failure($"Manifiesto '{screenKey}' no encontrado.", "NOT_FOUND");
        }

        return Result<ScreenManifestDetailDto>.Success(MapDetailDto(manifest, companyId));
    }

    private async Task<ScreenManifest?> LoadManifestWithChildrenAsync(string screenKey, CancellationToken ct) =>
        await _db.ScreenManifests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(m => m.Fields)
            .Include(m => m.Actions)
            .Include(m => m.BusinessRuleBindings)
            .FirstOrDefaultAsync(m => !m.IsDeleted && m.ScreenKey == screenKey, ct);

    private static List<ScreenBusinessRuleBindingDto> MergeRulesForCompany(
        IEnumerable<ScreenBusinessRuleBinding> rawRules,
        int companyId)
    {
        return rawRules
            .Where(r => !r.IsDeleted && r.IsActive && (r.CompanyId == 0 || r.CompanyId == companyId))
            .GroupBy(r => r.RuleKey, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var winner = g.FirstOrDefault(x => x.CompanyId == companyId) ?? g.First(x => x.CompanyId == 0);
                return new ScreenBusinessRuleBindingDto(
                    winner.Id, winner.CompanyId, winner.RuleKey,
                    winner.FriendlyTitleEs, winner.FriendlyTitleEn,
                    winner.ExplanationEs, winner.ExplanationEn,
                    winner.ExpectedErrorMessageEs, winner.ExpectedErrorMessageEn,
                    winner.IsActive, winner.CompanyId > 0);
            })
            .OrderBy(r => r.RuleKey)
            .ToList();
    }

    private static ScreenManifestDetailDto MapDetailDto(ScreenManifest m, int companyId) =>
        new(
            m.Id, m.ScreenKey, m.MenuNodeId, m.ModuleCode, m.RoutePath,
            m.TitleEs, m.TitleEn, m.PurposeEs, m.PurposeEn,
            m.RequiredPermission, ScreenSensitivityLevels.Normalize(m.MinSensitivityLevel),
            m.Version, m.IsActive,
            m.Fields.Where(f => !f.IsDeleted).OrderBy(f => f.DisplayOrder)
                .Select(f => new ScreenFieldSpecDto(
                    f.Id, f.FieldKey, f.DomTargetId, f.LabelEs, f.LabelEn,
                    f.DataType, f.IsRequired, f.ValidationRuleExpr, f.HelpTextEs, f.HelpTextEn,
                    ScreenSensitivityLevels.Normalize(f.SensitivityLevel), f.DisplayOrder))
                .ToList(),
            m.Actions.Where(a => !a.IsDeleted).OrderBy(a => a.DisplayOrder)
                .Select(a => new ScreenActionSpecDto(
                    a.Id, a.ActionKey, a.DomTargetId, a.LabelEs, a.LabelEn,
                    a.RequiredRbacAction, a.PreconditionsJson, a.DisplayOrder))
                .ToList(),
            MergeRulesForCompany(m.BusinessRuleBindings, companyId));

    private static string GetFlagString(IEnumerable<EffectiveFeatureFlagEntryDto> flags, string key, string fallback) =>
        flags.FirstOrDefault(f => f.FlagKey.Equals(key, StringComparison.OrdinalIgnoreCase) && f.IsEnabled)?.FlagValue ?? fallback;

    private static bool GetFlagBool(IEnumerable<EffectiveFeatureFlagEntryDto> flags, string key, bool fallback)
    {
        var entry = flags.FirstOrDefault(f => f.FlagKey.Equals(key, StringComparison.OrdinalIgnoreCase));
        if (entry == null) return fallback;
        if (!entry.IsEnabled) return false;
        return bool.TryParse(entry.FlagValue, out bool parsed) ? parsed : true;
    }

    private static bool HasScreenOrNodePermission(
        Vortex.Application.Features.Identity.DTOs.PermissionMatrixDto? matrix,
        string screenKey,
        int? menuNodeId,
        string permission) =>
        (matrix?.HasPermission(screenKey, permission) ?? false)
        || (menuNodeId.HasValue && (matrix?.HasNodePermission(menuNodeId.Value, permission) ?? false));

    private static string BuildFlagsCacheKey(int companyId)
        => CacheKeyBuilder.BuildTenantKey(companyId, FlagsCacheTag, "effective");
}
