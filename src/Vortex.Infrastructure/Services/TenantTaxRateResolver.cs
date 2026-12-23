using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public sealed record TenantTaxRates(
    decimal VatRate,
    decimal FreightVatRetentionRate,
    decimal ResicoIsrRetentionRate,
    decimal FuelIepsPerLiter);

public static class TenantTaxRateResolver
{
    public static async Task<TenantTaxRates> ResolveRatesAsync(
        VortexDbContext dbContext,
        int companyId,
        ITenantPolicyProvider? policyProvider = null,
        CancellationToken ct = default)
    {
        var rulesMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (policyProvider != null)
        {
            var providerRules = await policyProvider.GetRulesForCompanyAsync(companyId, ct);
            foreach (var kv in providerRules)
                rulesMap[kv.Key] = kv.Value;
        }

        var dbRules = await dbContext.TenantBusinessRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.IsActive && (r.CompanyId == companyId || r.CompanyId == 0))
            .OrderBy(r => r.CompanyId == companyId ? 1 : 0)
            .ToListAsync(ct);

        foreach (var r in dbRules)
        {
            if (r.RuleValue != null)
                rulesMap[r.RuleKey] = r.RuleValue;
        }

        var configParams = await dbContext.CompanySystemConfigurationParameters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => !p.IsDeleted && (p.CompanyId == companyId || p.CompanyId == 0))
            .OrderBy(p => p.CompanyId == companyId ? 1 : 0)
            .ToListAsync(ct);

        foreach (var p in configParams)
        {
            if (!string.IsNullOrWhiteSpace(p.ParameterValue) && !rulesMap.ContainsKey(p.ParameterKey))
                rulesMap[p.ParameterKey] = p.ParameterValue;
        }

        decimal? vatRate = TryGetRate(rulesMap, "Tax.VatRate", "Fiscal.VatRate", "AP.VatRate", "Pricing.VatRate", "IVA_RATE");
        decimal? vatRetention = TryGetRate(rulesMap, "Tax.FreightVatRetentionRate", "Fiscal.FreightVatRetentionRate", "AP.FreightVatRetentionRate", "Pricing.VatWithholdingRate", "FREIGHT_VAT_RETENTION_RATE");
        decimal? resicoIsr = TryGetRate(rulesMap, "Tax.ResicoIsrRetentionRate", "AP.ResicoIsrRetentionRate", "RESICO_ISR_RETENTION_RATE");
        decimal? fuelIeps = TryGetDecimal(rulesMap, "Fuel.IepsPerLiter", "Tax.FuelIepsPerLiter", "FUEL_IEPS_PER_LITER");

        if (!vatRate.HasValue || !vatRetention.HasValue)
        {
            var taxCatalog = await dbContext.TaxCatalogLegacyRecords
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.Status == "ACTIVO" && (t.CompanyId == companyId || t.CompanyId == 0))
                .OrderByDescending(t => t.CompanyId == companyId)
                .ToListAsync(ct);

            if (!vatRate.HasValue)
            {
                var vatEntry = taxCatalog.FirstOrDefault(t => t.SatTaxCode == "002" && t.TaxDirection == 1 && t.Percentage > 0m);
                if (vatEntry != null)
                    vatRate = NormalizeRate(vatEntry.Percentage);
            }

            if (!vatRetention.HasValue)
            {
                var retEntry = taxCatalog.FirstOrDefault(t => t.SatTaxCode == "002" && t.TaxDirection != 1 && t.Percentage > 0m);
                if (retEntry != null)
                    vatRetention = NormalizeRate(retEntry.Percentage);
            }
        }

        return new TenantTaxRates(
            VatRate: vatRate ?? 0.16m,
            FreightVatRetentionRate: vatRetention ?? 0.04m,
            ResicoIsrRetentionRate: resicoIsr ?? 0.0125m,
            FuelIepsPerLiter: fuelIeps ?? 0.65m);
    }

    public static Task<decimal> ResolveVatRateAsync(
        VortexDbContext dbContext,
        int companyId,
        ITenantPolicyProvider? policyProvider = null,
        CancellationToken ct = default)
        => ResolveRatesAsync(dbContext, companyId, policyProvider, ct).ContinueWith(t => t.Result.VatRate, ct);

    private static decimal? TryGetRate(IReadOnlyDictionary<string, string> map, params string[] keys)
    {
        var raw = TryGetDecimal(map, keys);
        return raw.HasValue ? NormalizeRate(raw.Value) : null;
    }

    private static decimal? TryGetDecimal(IReadOnlyDictionary<string, string> map, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (map.TryGetValue(k, out var val) &&
                decimal.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed) &&
                parsed >= 0m)
            {
                return parsed;
            }
        }
        return null;
    }

    private static decimal NormalizeRate(decimal raw) => raw > 1m ? raw / 100m : raw;
}
