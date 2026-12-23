using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure.Policies;

internal static class TenantPolicyConfigReader
{
    public static Dictionary<string, string> LoadConfigMap(IServiceProvider? serviceProvider, int companyId)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (serviceProvider == null) return map;

        WithDbContext(serviceProvider, db =>
        {
            var rules = db.TenantBusinessRules
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(r => !r.IsDeleted && r.IsActive && (r.CompanyId == companyId || r.CompanyId == 0))
                .OrderBy(r => r.CompanyId == companyId ? 1 : 0)
                .ToList();

            foreach (var r in rules)
            {
                if (r.RuleValue != null)
                    map[r.RuleKey] = r.RuleValue;
            }

            var parameters = db.CompanySystemConfigurationParameters
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(p => !p.IsDeleted && (p.CompanyId == companyId || p.CompanyId == 0))
                .OrderBy(p => p.CompanyId == companyId ? 1 : 0)
                .ToList();

            foreach (var p in parameters)
            {
                if (!string.IsNullOrWhiteSpace(p.ParameterValue) && !map.ContainsKey(p.ParameterKey))
                    map[p.ParameterKey] = p.ParameterValue;
            }
        });

        return map;
    }

    public static decimal GetDecimal(IReadOnlyDictionary<string, string> map, decimal fallback, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (map.TryGetValue(k, out var raw) &&
                decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
            {
                return parsed;
            }
        }
        return fallback;
    }

    public static decimal GetRate(IReadOnlyDictionary<string, string> map, decimal fallback, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (map.TryGetValue(k, out var raw) &&
                decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed) &&
                parsed >= 0m)
            {
                return parsed > 1m ? parsed / 100m : parsed;
            }
        }
        return fallback;
    }

    public static int GetInt(IReadOnlyDictionary<string, string> map, int fallback, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (map.TryGetValue(k, out var raw) &&
                int.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
            {
                return parsed;
            }
        }
        return fallback;
    }

    public static bool GetBool(IReadOnlyDictionary<string, string> map, bool fallback, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (!map.TryGetValue(k, out var raw)) continue;
            if (bool.TryParse(raw, out var b)) return b;
            if (raw == "1") return true;
            if (raw == "0") return false;
        }
        return fallback;
    }

    public static string[] GetCsv(IReadOnlyDictionary<string, string> map, string[] fallback, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (map.TryGetValue(k, out var raw) && !string.IsNullOrWhiteSpace(raw))
            {
                var items = raw.Split([',', ';', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (items.Length > 0) return items;
            }
        }
        return fallback;
    }

    public static TResult? QueryDb<TResult>(IServiceProvider? serviceProvider, Func<VortexDbContext, TResult> query)
    {
        if (serviceProvider == null) return default;
        TResult? result = default;
        WithDbContext(serviceProvider, db => result = query(db));
        return result;
    }

    public static decimal ResolveUmaDaily(IServiceProvider? serviceProvider, int companyId, decimal fallback)
    {
        if (serviceProvider == null) return fallback;
        decimal uma = 0m;
        WithDbContext(serviceProvider, db =>
        {
            uma = StatutoryReferenceResolver.ResolveUmaDailyAsync(db, companyId).GetAwaiter().GetResult();
        });
        return uma > 0m ? uma : fallback;
    }

    public static void WithDbContext(IServiceProvider serviceProvider, Action<VortexDbContext> action)
    {
        var scopeFactory = serviceProvider.GetService<IServiceScopeFactory>();
        if (scopeFactory != null)
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetService<VortexDbContext>();
            if (db != null) action(db);
            return;
        }

        var directDb = serviceProvider.GetService<VortexDbContext>();
        if (directDb != null) action(directDb);
    }
}
