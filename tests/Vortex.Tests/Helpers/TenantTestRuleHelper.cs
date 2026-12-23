using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Common.Caching;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Helpers;

internal static class TenantTestRuleHelper
{
    public static void SeedStrictProfile(VortexDbContext db, params int[] companyIds)
    {
        var targets = companyIds.Length > 0 ? companyIds : new[] { 2 };
        bool added = false;
        foreach (var companyId in targets)
        {
            bool exists = db.TenantBusinessRules
                .Local
                .Any(r => r.CompanyId == companyId && r.RuleKey == "Tenant.OperationalProfile")
                || Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.IgnoreQueryFilters(db.TenantBusinessRules)
                    .Any(r => r.CompanyId == companyId && r.RuleKey == "Tenant.OperationalProfile");
            if (!exists)
            {
                db.TenantBusinessRules.Add(new TenantBusinessRule(companyId, "Tenant.OperationalProfile", "STRICT", true, "TEST"));
                added = true;
            }
        }

        if (added)
        {
            db.SaveChanges();
        }
    }

    public static IMemoryCache CreateStrictProfileCache(params int[] strictCompanyIds)
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var targets = strictCompanyIds.Length > 0 ? strictCompanyIds : new[] { 2 };
        foreach (var companyId in targets)
        {
            var cacheKey = CacheKeyBuilder.BuildTenantKey(companyId, "tenant_rules", "map");
            cache.Set(cacheKey, new Dictionary<string, TenantPolicyProvider.CachedRule>(StringComparer.OrdinalIgnoreCase)
            {
                ["Tenant.OperationalProfile"] = new("Tenant.OperationalProfile", "STRICT", true)
            });
        }

        return cache;
    }

    public static IServiceCollection AddStrictProfileCache(this IServiceCollection services, params int[] strictCompanyIds)
        => services.AddSingleton(CreateStrictProfileCache(strictCompanyIds));
}
