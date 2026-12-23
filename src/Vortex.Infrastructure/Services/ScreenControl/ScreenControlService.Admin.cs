using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.ScreenControl.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.ScreenControl;

public partial class ScreenControlService
{
    public async Task<Result<ScreenManifestDetailDto>> UpsertManifestAsync(
        int companyId,
        string screenKey,
        UpsertScreenManifestRequest request,
        string actorUsername,
        CancellationToken ct = default)
    {
        var manifest = await _db.ScreenManifests
            .Include(m => m.Fields)
            .Include(m => m.Actions)
            .Include(m => m.BusinessRuleBindings)
            .FirstOrDefaultAsync(m => m.ScreenKey == screenKey, ct);

        if (manifest == null)
        {
            manifest = new ScreenManifest
            {
                ScreenKey = screenKey.Trim(),
                CreatedBy = actorUsername
            };
            await _db.ScreenManifests.AddAsync(manifest, ct);
        }

        manifest.MenuNodeId = request.MenuNodeId;
        manifest.ModuleCode = request.ModuleCode.Trim().ToUpperInvariant();
        manifest.RoutePath = request.RoutePath.Trim();
        manifest.TitleEs = request.TitleEs.Trim();
        manifest.TitleEn = request.TitleEn.Trim();
        manifest.PurposeEs = request.PurposeEs.Trim();
        manifest.PurposeEn = request.PurposeEn.Trim();
        manifest.RequiredPermission = request.RequiredPermission.Trim();
        manifest.MinSensitivityLevel = ScreenSensitivityLevels.Normalize(request.MinSensitivityLevel);
        manifest.Version = request.Version.Trim();
        manifest.IsActive = request.IsActive;
        manifest.UpdatedBy = actorUsername;

        if (request.Fields != null)
            SyncFields(manifest, request.Fields, actorUsername);
        if (request.Actions != null)
            SyncActions(manifest, request.Actions, actorUsername);
        if (request.BusinessRules != null)
            SyncCompanyRules(manifest, companyId, request.BusinessRules, actorUsername);

        await _db.SaveChangesAsync(ct);
        return Result<ScreenManifestDetailDto>.Success(MapDetailDto(manifest, companyId));
    }

    public async Task<Result<IReadOnlyList<TenantFeatureFlagDto>>> GetFlagsForAdminAsync(int companyId, CancellationToken ct = default)
    {
        var raw = await _db.TenantFeatureFlags
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(f => !f.IsDeleted && (f.CompanyId == 0 || f.CompanyId == companyId))
            .ToListAsync(ct);

        var items = raw
            .GroupBy(f => f.FlagKey, StringComparer.OrdinalIgnoreCase)
            .Select(g => MapAdminFlagDto(g, companyId))
            .OrderBy(x => x.Category)
            .ThenBy(x => x.FlagKey)
            .ToList();

        return Result<IReadOnlyList<TenantFeatureFlagDto>>.Success(items);
    }

    public async Task<Result<TenantFeatureFlagDto>> UpsertFlagAsync(
        int targetCompanyId,
        string flagKey,
        UpsertTenantFeatureFlagRequest request,
        string actorUsername,
        CancellationToken ct = default)
    {
        if (flagKey.Equals("Copilot.LlmMode", StringComparison.OrdinalIgnoreCase) &&
            !ScreenControlAllowedValues.LlmModes.Contains(request.FlagValue.Trim()))
        {
            return Result<TenantFeatureFlagDto>.Failure(
                "Copilot.LlmMode debe ser LOCAL_RULE_ONLY, LOCAL_LLM o CLOUD_HYBRID.",
                "VALIDATION_ERROR");
        }

        int scopeCompanyId = request.Scope?.Equals("GLOBAL", StringComparison.OrdinalIgnoreCase) == true ? 0 : targetCompanyId;

        var existing = await _db.TenantFeatureFlags
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(f => f.CompanyId == scopeCompanyId && f.FlagKey == flagKey, ct);

        if (existing == null)
        {
            var globalRef = await _db.TenantFeatureFlags
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.CompanyId == 0 && f.FlagKey == flagKey && !f.IsDeleted, ct);

            existing = new TenantFeatureFlag
            {
                CompanyId = scopeCompanyId,
                FlagKey = flagKey.Trim(),
                Category = request.Category?.Trim().ToUpperInvariant() ?? globalRef?.Category ?? "COPILOT",
                DescriptionEs = request.DescriptionEs?.Trim() ?? globalRef?.DescriptionEs ?? string.Empty,
                DescriptionEn = request.DescriptionEn?.Trim() ?? globalRef?.DescriptionEn ?? string.Empty,
                RolloutMode = scopeCompanyId == 0 ? "GLOBAL" : "TENANT_OVERRIDE",
                CreatedBy = actorUsername
            };
            await _db.TenantFeatureFlags.AddAsync(existing, ct);
        }
        else
        {
            existing.IsDeleted = false;
            existing.DeletedAtUtc = null;
            existing.DeletedBy = null;
            existing.RolloutMode = scopeCompanyId == 0 ? "GLOBAL" : "TENANT_OVERRIDE";
            if (!string.IsNullOrWhiteSpace(request.Category)) existing.Category = request.Category.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(request.DescriptionEs)) existing.DescriptionEs = request.DescriptionEs.Trim();
            if (!string.IsNullOrWhiteSpace(request.DescriptionEn)) existing.DescriptionEn = request.DescriptionEn.Trim();
            existing.UpdatedBy = actorUsername;
        }

        existing.IsEnabled = request.IsEnabled;
        existing.FlagValue = request.FlagValue.Trim();

        await _db.SaveChangesAsync(ct);
        await InvalidateFlagCachesAsync(scopeCompanyId, ct);

        int viewCompanyId = scopeCompanyId == 0 ? (targetCompanyId > 0 ? targetCompanyId : 1) : scopeCompanyId;
        var all = await GetFlagsForAdminAsync(viewCompanyId, ct);
        var updated = all.Value.First(x => x.FlagKey.Equals(flagKey, StringComparison.OrdinalIgnoreCase));
        return Result<TenantFeatureFlagDto>.Success(updated);
    }

    public async Task<Result<bool>> DeleteTenantFlagOverrideAsync(int companyId, string flagKey, string actorUsername, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<bool>.Failure("CompanyId inválido para eliminar override.", "VALIDATION_ERROR");

        var entity = await _db.TenantFeatureFlags
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.FlagKey == flagKey && !f.IsDeleted, ct);

        if (entity == null)
            return Result<bool>.Failure($"No existe override para '{flagKey}' en empresa {companyId}.", "NOT_FOUND");

        entity.DeletedBy = actorUsername;
        _db.TenantFeatureFlags.Remove(entity);
        await _db.SaveChangesAsync(ct);
        await InvalidateFlagCachesAsync(companyId, ct);
        return Result<bool>.Success(true);
    }

    private static void SyncFields(ScreenManifest manifest, IReadOnlyList<UpsertScreenFieldSpecItem> items, string actor)
    {
        var incomingKeys = items.Select(i => i.FieldKey.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var existing in manifest.Fields.Where(f => !f.IsDeleted && !incomingKeys.Contains(f.FieldKey)))
        {
            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = actor;
        }
        foreach (var item in items)
        {
            var existing = manifest.Fields.FirstOrDefault(f => f.FieldKey.Equals(item.FieldKey.Trim(), StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                existing = new ScreenFieldSpec { FieldKey = item.FieldKey.Trim(), CreatedBy = actor };
                manifest.Fields.Add(existing);
            }
            existing.IsDeleted = false;
            existing.DomTargetId = item.DomTargetId.Trim();
            existing.LabelEs = item.LabelEs.Trim();
            existing.LabelEn = string.IsNullOrWhiteSpace(item.LabelEn) ? item.LabelEs.Trim() : item.LabelEn.Trim();
            existing.DataType = item.DataType.Trim();
            existing.IsRequired = item.IsRequired;
            existing.ValidationRuleExpr = item.ValidationRuleExpr;
            existing.HelpTextEs = item.HelpTextEs;
            existing.HelpTextEn = item.HelpTextEn;
            existing.SensitivityLevel = ScreenSensitivityLevels.Normalize(item.SensitivityLevel);
            existing.DisplayOrder = item.DisplayOrder;
            existing.UpdatedBy = actor;
        }
    }

    private static void SyncActions(ScreenManifest manifest, IReadOnlyList<UpsertScreenActionSpecItem> items, string actor)
    {
        var incomingKeys = items.Select(i => i.ActionKey.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var existing in manifest.Actions.Where(a => !a.IsDeleted && !incomingKeys.Contains(a.ActionKey)))
        {
            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = actor;
        }
        foreach (var item in items)
        {
            var existing = manifest.Actions.FirstOrDefault(a => a.ActionKey.Equals(item.ActionKey.Trim(), StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                existing = new ScreenActionSpec { ActionKey = item.ActionKey.Trim(), CreatedBy = actor };
                manifest.Actions.Add(existing);
            }
            existing.IsDeleted = false;
            existing.DomTargetId = item.DomTargetId.Trim();
            existing.LabelEs = item.LabelEs.Trim();
            existing.LabelEn = string.IsNullOrWhiteSpace(item.LabelEn) ? item.LabelEs.Trim() : item.LabelEn.Trim();
            existing.RequiredRbacAction = item.RequiredRbacAction.Trim().ToUpperInvariant();
            existing.PreconditionsJson = item.PreconditionsJson;
            existing.DisplayOrder = item.DisplayOrder;
            existing.UpdatedBy = actor;
        }
    }

    private static void SyncCompanyRules(ScreenManifest manifest, int companyId, IReadOnlyList<UpsertScreenRuleBindingItem> items, string actor)
    {
        foreach (var item in items)
        {
            var existing = manifest.BusinessRuleBindings.FirstOrDefault(r =>
                r.CompanyId == companyId && r.RuleKey.Equals(item.RuleKey.Trim(), StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                existing = new ScreenBusinessRuleBinding
                {
                    CompanyId = companyId,
                    RuleKey = item.RuleKey.Trim(),
                    CreatedBy = actor
                };
                manifest.BusinessRuleBindings.Add(existing);
            }
            existing.IsDeleted = false;
            existing.FriendlyTitleEs = item.FriendlyTitleEs.Trim();
            existing.FriendlyTitleEn = string.IsNullOrWhiteSpace(item.FriendlyTitleEn) ? item.FriendlyTitleEs.Trim() : item.FriendlyTitleEn.Trim();
            existing.ExplanationEs = item.ExplanationEs.Trim();
            existing.ExplanationEn = string.IsNullOrWhiteSpace(item.ExplanationEn) ? item.ExplanationEs.Trim() : item.ExplanationEn.Trim();
            existing.ExpectedErrorMessageEs = item.ExpectedErrorMessageEs;
            existing.ExpectedErrorMessageEn = item.ExpectedErrorMessageEn;
            existing.IsActive = item.IsActive;
            existing.UpdatedBy = actor;
        }
    }

    private static TenantFeatureFlagDto MapAdminFlagDto(IGrouping<string, TenantFeatureFlag> group, int companyId)
    {
        var global = group.FirstOrDefault(x => x.CompanyId == 0);
        var tenant = companyId > 0 ? group.FirstOrDefault(x => x.CompanyId == companyId) : null;
        var winner = tenant ?? global!;
        return new TenantFeatureFlagDto(
            winner.FlagKey,
            winner.Category,
            global?.DescriptionEs ?? winner.DescriptionEs,
            global?.DescriptionEn ?? winner.DescriptionEn,
            global?.IsEnabled ?? winner.IsEnabled,
            global?.FlagValue ?? winner.FlagValue,
            tenant != null,
            tenant?.IsEnabled,
            tenant?.FlagValue,
            winner.IsEnabled,
            winner.FlagValue,
            tenant != null ? "TENANT_OVERRIDE" : "GLOBAL",
            winner.UpdatedAtUtc ?? winner.CreatedAtUtc);
    }

    private async Task InvalidateFlagCachesAsync(int companyId, CancellationToken ct)
    {
        if (companyId == 0)
        {
            await _cache.RemoveByPrefixAsync(FlagsCacheTag, ct);
        }
        else
        {
            await _cache.RemoveAsync(BuildFlagsCacheKey(companyId), ct);
        }
    }
}
