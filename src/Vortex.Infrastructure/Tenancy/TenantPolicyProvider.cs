using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Common.Caching;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Caching;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider : ITenantPolicyProvider
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ICacheService? _cache;
    private readonly IConfiguration? _configuration;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(15);

    public TenantPolicyProvider(IServiceProvider serviceProvider)
        : this(serviceProvider, serviceProvider.GetService<IMemoryCache>(), serviceProvider.GetService<ICacheService>(), serviceProvider.GetService<IConfiguration>())
    {
    }

    public TenantPolicyProvider(IServiceProvider serviceProvider, IMemoryCache? memoryCache)
        : this(serviceProvider, memoryCache, serviceProvider.GetService<ICacheService>(), serviceProvider.GetService<IConfiguration>())
    {
    }

    public TenantPolicyProvider(IServiceProvider serviceProvider, IMemoryCache? memoryCache, ICacheService? cache)
        : this(serviceProvider, memoryCache, cache, serviceProvider.GetService<IConfiguration>())
    {
    }

    public TenantPolicyProvider(IServiceProvider serviceProvider, IMemoryCache? memoryCache, ICacheService? cache, IConfiguration? configuration)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _cache = cache ?? (memoryCache != null ? new MemoryCacheAdapter(memoryCache) : null);
        _configuration = configuration ?? serviceProvider.GetService<IConfiguration>();
    }

    public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
    {
        var p1 = ResolvePolicyPart1<TPolicy>(companyId);
        if (p1 != null) return HydrateResolvedPolicy(p1, companyId);
        var p2 = ResolvePolicyPart2<TPolicy>(companyId);
        if (p2 != null) return HydrateResolvedPolicy(p2, companyId);
        var p3 = ResolvePolicyPart3<TPolicy>(companyId);
        if (p3 != null) return HydrateResolvedPolicy(p3, companyId);
        var p4 = ResolvePolicyPart4<TPolicy>(companyId);
        if (p4 != null) return HydrateResolvedPolicy(p4, companyId);
        var p5 = ResolvePolicyPart5<TPolicy>(companyId);
        if (p5 != null) return HydrateResolvedPolicy(p5, companyId);
        var p6 = ResolvePolicyPart6<TPolicy>(companyId);
        if (p6 != null) return HydrateResolvedPolicy(p6, companyId);
        var p7 = ResolvePolicyPart7<TPolicy>(companyId);
        if (p7 != null) return HydrateResolvedPolicy(p7, companyId);

        throw new NotSupportedException($"No existe un registro de política tenant para el contrato {typeof(TPolicy).Name}.");
    }

    private static TPolicy AssignTenantCompanyId<TPolicy>(TPolicy policy, int companyId) where TPolicy : class
    {
        foreach (var propName in new[] { "CompanyId", "TenantId" })
        {
            var prop = policy.GetType().GetProperty(propName);
            if (prop != null && prop.CanWrite)
            {
                if (prop.PropertyType == typeof(int))
                    prop.SetValue(policy, companyId);
                else if (prop.PropertyType == typeof(long))
                    prop.SetValue(policy, (long)companyId);
            }
        }
        return policy;
    }

    private TPolicy ResolvePolicy<TPolicy, TStrictProfile, TDefault>(int companyId)
        where TPolicy : class
        where TStrictProfile : class
        where TDefault : class
    {
        if (IsStrictProfilePolicy<TPolicy>(companyId))
        {
            var strict = _serviceProvider.GetService<TStrictProfile>();
            if (strict != null) return (TPolicy)(object)strict;
        }

        return (TPolicy)(object)_serviceProvider.GetRequiredService<TDefault>();
    }

    private bool IsStrictProfilePolicy<TPolicy>(int companyId)
    {
        var strictRuleKey = $"Policy.Strict.{typeof(TPolicy).Name}";
        var legacyRuleKey = $"Policy.Specialized.{typeof(TPolicy).Name}";
        const string globalProfileKey = "Tenant.OperationalProfile";

        if (_cache != null)
        {
            var cacheKey = CacheKeyBuilder.BuildTenantKey(companyId, "tenant_rules", "map");
            var map = _cache.GetAsync<Dictionary<string, CachedRule>>(cacheKey).GetAwaiter().GetResult();
            if (map != null)
            {
                if (map.Comparer != StringComparer.OrdinalIgnoreCase)
                {
                    map = new Dictionary<string, CachedRule>(map, StringComparer.OrdinalIgnoreCase);
                }

                if (map.TryGetValue(strictRuleKey, out var cachedStrict) || map.TryGetValue(legacyRuleKey, out cachedStrict))
                    return cachedStrict.IsActive && (cachedStrict.RuleValue == "true" || cachedStrict.RuleValue == "1");
                if (map.TryGetValue(globalProfileKey, out var profileRule) && profileRule.IsActive)
                    return string.Equals(profileRule.RuleValue, "STRICT", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(profileRule.RuleValue, "SPECIALIZED", StringComparison.OrdinalIgnoreCase);
            }
        }

        var scopeFactory = _serviceProvider.GetService<IServiceScopeFactory>();
        Data.VortexDbContext? directDb = null;
        IServiceScope? scope = null;
        try
        {
            if (scopeFactory != null)
            {
                scope = scopeFactory.CreateScope();
                directDb = scope.ServiceProvider.GetService<Data.VortexDbContext>();
            }
            else
            {
                directDb = _serviceProvider.GetService<Data.VortexDbContext>();
            }

            if (directDb != null)
            {
                var rules = Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.IgnoreQueryFilters(directDb.TenantBusinessRules)
                    .Where(r => r.CompanyId == companyId && (r.RuleKey == strictRuleKey || r.RuleKey == legacyRuleKey || r.RuleKey == globalProfileKey) && !r.IsDeleted)
                    .ToList();
                var specific = rules.FirstOrDefault(r => r.RuleKey == strictRuleKey) ?? rules.FirstOrDefault(r => r.RuleKey == legacyRuleKey);
                if (specific != null)
                    return specific.IsActive && (specific.RuleValue == "true" || specific.RuleValue == "1");
                var globalProfile = rules.FirstOrDefault(r => r.RuleKey == globalProfileKey);
                if (globalProfile != null && globalProfile.IsActive)
                    return string.Equals(globalProfile.RuleValue, "STRICT", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(globalProfile.RuleValue, "SPECIALIZED", StringComparison.OrdinalIgnoreCase);
            }
        }
        finally
        {
            scope?.Dispose();
        }

        return false;
    }
}
