using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Common.Caching;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    public async Task<string?> GetRuleValueAsync(int companyId, string ruleKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ruleKey))
            return null;

        var rules = await GetCompanyRulesMapAsync(companyId, cancellationToken);
        if (rules.TryGetValue(ruleKey.Trim(), out var rule) && rule.IsActive)
        {
            return rule.RuleValue;
        }

        return null;
    }

    public async Task<T?> GetRuleValueAsync<T>(int companyId, string ruleKey, T? defaultValue = default, CancellationToken cancellationToken = default)
    {
        var rawValue = await GetRuleValueAsync(companyId, ruleKey, cancellationToken);
        if (rawValue == null)
            return defaultValue;

        return TryConvertRuleValue(rawValue, typeof(T), out var converted) && converted is T typed
            ? typed
            : defaultValue;
    }

    internal static bool TryConvertRuleValue(string rawValue, Type targetType, out object? converted)
    {
        converted = null;
        try
        {
            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (underlyingType == typeof(string))
            {
                converted = rawValue;
                return true;
            }

            if (underlyingType == typeof(bool))
            {
                if (bool.TryParse(rawValue, out var boolVal))
                {
                    converted = boolVal;
                    return true;
                }
                if (rawValue == "1" || rawValue.Equals("true", StringComparison.OrdinalIgnoreCase))
                {
                    converted = true;
                    return true;
                }
                if (rawValue == "0" || rawValue.Equals("false", StringComparison.OrdinalIgnoreCase))
                {
                    converted = false;
                    return true;
                }
                return false;
            }

            if (underlyingType == typeof(int))
            {
                if (int.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var intVal))
                {
                    converted = intVal;
                    return true;
                }
                return false;
            }

            if (underlyingType == typeof(long))
            {
                if (long.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var longVal))
                {
                    converted = longVal;
                    return true;
                }
                return false;
            }

            if (underlyingType == typeof(decimal))
            {
                if (decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var decVal))
                {
                    converted = decVal;
                    return true;
                }
                return false;
            }

            if (underlyingType == typeof(double))
            {
                if (double.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var dblVal))
                {
                    converted = dblVal;
                    return true;
                }
                return false;
            }

            if (underlyingType.IsEnum)
            {
                if (Enum.TryParse(underlyingType, rawValue, true, out var enumVal))
                {
                    converted = enumVal;
                    return true;
                }
                return false;
            }

            converted = Convert.ChangeType(rawValue, underlyingType, CultureInfo.InvariantCulture);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
        {
            return false;
        }
    }

    public async Task<string?> GetConfigParameterValueAsync(int companyId, string parameterKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(parameterKey))
            return null;

        var normalizedKey = parameterKey.Trim();
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<VortexDbContext>();
        if (dbContext != null)
        {
            var param = await dbContext.CompanySystemConfigurationParameters
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.ParameterKey == normalizedKey && (p.CompanyId == companyId || p.CompanyId == 0))
                .OrderByDescending(p => p.CompanyId == companyId)
                .FirstOrDefaultAsync(cancellationToken);

            if (param != null)
                return param.ParameterValue;
        }

        return _configuration?[normalizedKey];
    }

    public async Task<CachedCompanyIdentity?> GetCompanyIdentityAsync(int companyId, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return null;

        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<VortexDbContext>();
        if (dbContext == null)
            return null;

        return await dbContext.Companies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => c.Id == companyId && !c.IsDeleted)
            .Select(c => new CachedCompanyIdentity(c.BusinessName, c.TradeName, c.Rfc, c.CompanyCode))
            .FirstOrDefaultAsync(cancellationToken);
    }

    internal static bool ResolveIsStrictFromDb<TPolicy>(VortexDbContext dbContext, long companyId)
    {
        var strictRuleKey = $"Policy.Strict.{typeof(TPolicy).Name}";
        var legacyRuleKey = $"Policy.Specialized.{typeof(TPolicy).Name}";
        const string globalProfileKey = "Tenant.OperationalProfile";

        var rules = dbContext.TenantBusinessRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId &&
                        !r.IsDeleted &&
                        (r.RuleKey == strictRuleKey || r.RuleKey == legacyRuleKey || r.RuleKey == globalProfileKey))
            .ToList();

        var specific = rules.FirstOrDefault(r => r.RuleKey == strictRuleKey)
                       ?? rules.FirstOrDefault(r => r.RuleKey == legacyRuleKey);
        if (specific != null)
            return specific.IsActive && (specific.RuleValue == "true" || specific.RuleValue == "1");

        var globalProfile = rules.FirstOrDefault(r => r.RuleKey == globalProfileKey);
        if (globalProfile != null && globalProfile.IsActive)
            return string.Equals(globalProfile.RuleValue, "STRICT", StringComparison.OrdinalIgnoreCase)
                || string.Equals(globalProfile.RuleValue, "SPECIALIZED", StringComparison.OrdinalIgnoreCase);

        return false;
    }

    public async Task<bool> IsRuleActiveAsync(int companyId, string ruleKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ruleKey))
            return false;

        var rules = await GetCompanyRulesMapAsync(companyId, cancellationToken);
        return rules.TryGetValue(ruleKey.Trim(), out var rule) && rule.IsActive;
    }

    public async Task<IReadOnlyDictionary<string, string>> GetRulesForCompanyAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var rules = await GetCompanyRulesMapAsync(companyId, cancellationToken);
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var kvp in rules)
        {
            if (kvp.Value.IsActive && kvp.Value.RuleValue != null)
            {
                dict[kvp.Key] = kvp.Value.RuleValue;
            }
        }
        return dict;
    }

    private async Task<IReadOnlyDictionary<string, CachedRule>> GetCompanyRulesMapAsync(int companyId, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeyBuilder.BuildTenantKey(companyId, "tenant_rules", "map");
        if (_cache != null)
        {
            var cached = await _cache.GetAsync<Dictionary<string, CachedRule>>(cacheKey, cancellationToken);
            if (cached != null)
            {
                if (cached.Comparer != StringComparer.OrdinalIgnoreCase)
                {
                    cached = new Dictionary<string, CachedRule>(cached, StringComparer.OrdinalIgnoreCase);
                }
                return cached;
            }
        }

        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<VortexDbContext>();
        if (dbContext == null)
        {
            return new Dictionary<string, CachedRule>(StringComparer.OrdinalIgnoreCase);
        }

        var dbRules = await dbContext.TenantBusinessRules
            .IgnoreQueryFilters()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var map = new Dictionary<string, CachedRule>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in dbRules)
        {
            map[r.RuleKey] = new CachedRule(r.RuleKey, r.RuleValue, r.IsActive);
        }

        if (_cache != null)
        {
            await _cache.SetAsync(cacheKey, map, CacheTtl, cancellationToken);
        }

        return map;
    }

    public sealed record CachedRule(string RuleKey, string? RuleValue, bool IsActive);
    public sealed record CachedCompanyIdentity(string BusinessName, string TradeName, string Rfc, string CompanyCode);
}
