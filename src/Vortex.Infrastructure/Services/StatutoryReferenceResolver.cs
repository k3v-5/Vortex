using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public static class StatutoryReferenceResolver
{
    public static async Task<int> ResolveActiveFiscalYearAsync(
        VortexDbContext dbContext,
        int companyId,
        int? preferredYear = null,
        CancellationToken ct = default)
    {
        if (preferredYear.HasValue && preferredYear.Value > 0)
        {
            var hasPreferred = await dbContext.StatutoryReferenceValues
                .IgnoreQueryFilters()
                .AsNoTracking()
                .AnyAsync(r => !r.IsDeleted && r.IsActive && (r.CompanyId == companyId || r.CompanyId == 0) && r.FiscalYear == preferredYear.Value, ct);
            if (hasPreferred)
                return preferredYear.Value;
        }

        var currentYear = DateTime.UtcNow.Year;
        var hasCurrent = await dbContext.StatutoryReferenceValues
            .IgnoreQueryFilters()
            .AsNoTracking()
            .AnyAsync(r => !r.IsDeleted && r.IsActive && (r.CompanyId == companyId || r.CompanyId == 0) && r.FiscalYear == currentYear, ct);
        if (hasCurrent)
            return currentYear;

        var latestYear = await dbContext.StatutoryReferenceValues
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.IsActive && (r.CompanyId == companyId || r.CompanyId == 0))
            .OrderByDescending(r => r.CompanyId == companyId)
            .ThenByDescending(r => r.FiscalYear)
            .Select(r => (int?)r.FiscalYear)
            .FirstOrDefaultAsync(ct);

        return latestYear ?? (preferredYear is > 0 ? preferredYear.Value : currentYear);
    }

    public static Task<decimal> ResolveUmaDailyAsync(
        VortexDbContext dbContext,
        int companyId,
        int? fiscalYear = null,
        CancellationToken ct = default)
        => ResolveStatutoryDailyRateAsync(dbContext, companyId, "UMA", fiscalYear, ct);

    public static async Task<decimal> ResolveMinimumWageGeneralAsync(
        VortexDbContext dbContext,
        int companyId,
        int? fiscalYear = null,
        CancellationToken ct = default)
    {
        var rate = await ResolveStatutoryDailyRateAsync(dbContext, companyId, "SALARIO_MINIMO_GENERAL", fiscalYear, ct);
        if (rate > 0m) return rate;

        rate = await ResolveStatutoryDailyRateAsync(dbContext, companyId, "SMG", fiscalYear, ct);
        if (rate > 0m) return rate;

        rate = await ResolveStatutoryDailyRateAsync(dbContext, companyId, "SM", fiscalYear, ct);
        if (rate > 0m) return rate;

        var tab = await dbContext.MinimumWageTabulators
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => !m.IsDeleted && (m.CompanyId == companyId || m.CompanyId == 0))
            .OrderByDescending(m => m.CompanyId == companyId)
            .ThenByDescending(m => m.EffectiveDate)
            .Select(m => (decimal?)m.GeneralMinimumWageMxn)
            .FirstOrDefaultAsync(ct);

        return tab ?? 0m;
    }

    public static async Task<decimal> ResolveStatutoryDailyRateAsync(
        VortexDbContext dbContext,
        int companyId,
        string referenceTypeCode,
        int? fiscalYear = null,
        CancellationToken ct = default)
    {
        var baseQuery = dbContext.StatutoryReferenceValues
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.IsActive && (r.CompanyId == companyId || r.CompanyId == 0) && r.ReferenceTypeCode == referenceTypeCode);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
        {
            var yearMatch = await baseQuery
                .Where(r => r.FiscalYear == fiscalYear.Value)
                .OrderByDescending(r => r.CompanyId == companyId)
                .ThenByDescending(r => r.EffectiveDateUtc)
                .Select(r => (decimal?)r.DailyAmount)
                .FirstOrDefaultAsync(ct);

            if (yearMatch.HasValue && yearMatch.Value > 0m)
                return yearMatch.Value;
        }

        var latest = await baseQuery
            .OrderByDescending(r => r.CompanyId == companyId)
            .ThenByDescending(r => r.FiscalYear)
            .ThenByDescending(r => r.EffectiveDateUtc)
            .Select(r => (decimal?)r.DailyAmount)
            .FirstOrDefaultAsync(ct);

        if (latest.HasValue && latest.Value > 0m)
            return latest.Value;

        if (string.Equals(referenceTypeCode, "UMA", StringComparison.OrdinalIgnoreCase))
        {
            var tabUma = await dbContext.MinimumWageTabulators
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(m => !m.IsDeleted && (m.CompanyId == companyId || m.CompanyId == 0))
                .OrderByDescending(m => m.CompanyId == companyId)
                .ThenByDescending(m => m.EffectiveDate)
                .Select(m => (decimal?)m.DailyUmaMxn)
                .FirstOrDefaultAsync(ct);
            if (tabUma.HasValue && tabUma.Value > 0m)
                return tabUma.Value;

            var ruleVal = await dbContext.TenantBusinessRules
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(r => !r.IsDeleted && r.IsActive && (r.CompanyId == companyId || r.CompanyId == 0) && r.RuleKey == "Payroll.DailyUma")
                .OrderByDescending(r => r.CompanyId == companyId)
                .Select(r => r.RuleValue)
                .FirstOrDefaultAsync(ct);
            if (decimal.TryParse(ruleVal, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedUma) && parsedUma > 0m)
                return parsedUma;
        }

        return 0m;
    }
}
