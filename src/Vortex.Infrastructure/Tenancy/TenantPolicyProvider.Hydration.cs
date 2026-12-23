using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Common.Caching;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    private TPolicy HydrateResolvedPolicy<TPolicy>(TPolicy policy, int companyId) where TPolicy : class
    {
        AssignTenantCompanyId(policy, companyId);

        var scopeFactory = _serviceProvider.GetService<IServiceScopeFactory>();
        VortexDbContext? directDb = null;
        IServiceScope? scope = null;

        try
        {
            if (scopeFactory != null)
            {
                scope = scopeFactory.CreateScope();
                directDb = scope.ServiceProvider.GetService<VortexDbContext>();
            }
            else
            {
                directDb = _serviceProvider.GetService<VortexDbContext>();
            }

            CachedCompanyIdentity? company = null;
            Dictionary<string, string> ruleOverrides = new(StringComparer.OrdinalIgnoreCase);

            if (directDb != null)
            {
                if (companyId > 0)
                {
                    company = directDb.Companies
                        .IgnoreQueryFilters()
                        .AsNoTracking()
                        .Where(c => c.Id == companyId && !c.IsDeleted)
                        .Select(c => new CachedCompanyIdentity(c.BusinessName, c.TradeName, c.Rfc, c.CompanyCode))
                        .FirstOrDefault();
                }

                var dbRules = directDb.TenantBusinessRules
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .Where(r => (r.CompanyId == companyId || r.CompanyId == 0) && !r.IsDeleted && r.IsActive)
                    .OrderBy(r => r.CompanyId)
                    .ToList();

                foreach (var rule in dbRules)
                {
                    if (rule.RuleValue != null)
                    {
                        ruleOverrides[rule.RuleKey] = rule.RuleValue;
                    }
                }

                var dbParams = directDb.CompanySystemConfigurationParameters
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .Where(p => (p.CompanyId == companyId || p.CompanyId == 0) && !p.IsDeleted)
                    .OrderBy(p => p.CompanyId)
                    .ToList();

                foreach (var param in dbParams)
                {
                    if (!string.IsNullOrWhiteSpace(param.ParameterKey) && !ruleOverrides.ContainsKey(param.ParameterKey))
                    {
                        ruleOverrides[param.ParameterKey] = param.ParameterValue;
                    }
                }
            }
            else if (_cache != null)
            {
                var cacheKey = CacheKeyBuilder.BuildTenantKey(companyId, "tenant_rules", "map");
                var map = _cache.GetAsync<Dictionary<string, CachedRule>>(cacheKey).GetAwaiter().GetResult();
                if (map != null)
                {
                    foreach (var kvp in map)
                    {
                        if (kvp.Value.IsActive && kvp.Value.RuleValue != null)
                        {
                            ruleOverrides[kvp.Key] = kvp.Value.RuleValue;
                        }
                    }
                }
            }

            ApplyIdentityAndSecrets(policy, company, ruleOverrides);
            ApplyDynamicPropertyOverrides<TPolicy>(policy, ruleOverrides);
        }
        finally
        {
            scope?.Dispose();
        }

        return policy;
    }

    private void ApplyIdentityAndSecrets<TPolicy>(
        TPolicy policy,
        CachedCompanyIdentity? company,
        IReadOnlyDictionary<string, string> ruleOverrides) where TPolicy : class
    {
        var type = policy.GetType();

        if (company != null)
        {
            var displayName = !string.IsNullOrWhiteSpace(company.BusinessName) ? company.BusinessName : company.TradeName;
            SetStringPropertyIfPresent(policy, type, "TenantName", displayName);
            SetStringPropertyIfPresent(policy, type, "CompanyName", displayName);
            SetStringPropertyIfPresent(policy, type, "DefaultCompanyName", displayName);
            SetStringPropertyIfPresent(policy, type, "TenantCode", company.CompanyCode);
            SetStringPropertyIfPresent(policy, type, "CompanyCode", company.CompanyCode);
            SetStringPropertyIfPresent(policy, type, "TenantRfc", company.Rfc);
            SetStringPropertyIfPresent(policy, type, "TaxpayerRfc", company.Rfc);
        }

        var auditSalt = ResolveSetting(ruleOverrides, "Security.AuditDigestSalt", "Security:AuditDigestSalt");
        SetStringPropertyIfPresent(policy, type, "DigestSalt", auditSalt);

        var bankingSalt = ResolveSetting(ruleOverrides, "Security.BankingApprovalSalt", "Security:BankingApprovalSalt", "Security.AuditDigestSalt", "Security:AuditDigestSalt");
        if (typeof(TPolicy).Name.Contains("Banking", StringComparison.OrdinalIgnoreCase))
        {
            SetStringPropertyIfPresent(policy, type, "ApprovalSalt", bankingSalt);
        }

        var assetSalt = ResolveSetting(ruleOverrides, "Security.FixedAssetsApprovalSalt", "Security:FixedAssetsApprovalSalt", "Security.AuditDigestSalt", "Security:AuditDigestSalt");
        if (typeof(TPolicy).Name.Contains("FixedAsset", StringComparison.OrdinalIgnoreCase))
        {
            SetStringPropertyIfPresent(policy, type, "ApprovalSalt", assetSalt);
        }

        var fuelSecret = ResolveSetting(ruleOverrides, "Security.FuelSecurityKey", "Security:FuelSecurityKey", "Security.AuditDigestSalt", "Security:AuditDigestSalt");
        SetStringPropertyIfPresent(policy, type, "SecuritySecret", fuelSecret);

        var bulkFuelSalt = ResolveSetting(ruleOverrides, "Security.BulkFuelSealSalt", "Security:BulkFuelSealSalt", "Security.AuditDigestSalt", "Security:AuditDigestSalt");
        SetStringPropertyIfPresent(policy, type, "ReceptionSealSalt", bulkFuelSalt);
        SetStringPropertyIfPresent(policy, type, "ReconciliationSealSalt", bulkFuelSalt);
    }

    private static void ApplyDynamicPropertyOverrides<TPolicy>(
        TPolicy policy,
        IReadOnlyDictionary<string, string> ruleOverrides) where TPolicy : class
    {
        if (ruleOverrides.Count == 0)
            return;

        var policyInterfaceName = typeof(TPolicy).Name;
        var props = policy.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in props)
        {
            if (!prop.CanWrite)
                continue;

            var prefixedKey = $"Policy.{policyInterfaceName}.{prop.Name}";
            var shortKey = $"{policyInterfaceName}.{prop.Name}";

            string? raw = null;
            if (ruleOverrides.TryGetValue(prefixedKey, out var v1))
                raw = v1;
            else if (ruleOverrides.TryGetValue(shortKey, out var v2))
                raw = v2;

            if (raw != null && TryConvertRuleValue(raw, prop.PropertyType, out var converted))
            {
                prop.SetValue(policy, converted);
            }
        }
    }

    private string? ResolveSetting(IReadOnlyDictionary<string, string> ruleOverrides, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (ruleOverrides.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val))
                return val;

            var cfgVal = _configuration?[key];
            if (!string.IsNullOrWhiteSpace(cfgVal))
                return cfgVal;
        }

        return null;
    }

    private static void SetStringPropertyIfPresent(object target, Type targetType, string propertyName, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        var prop = targetType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (prop != null && prop.CanWrite && prop.PropertyType == typeof(string))
        {
            prop.SetValue(target, value);
        }
    }
}
