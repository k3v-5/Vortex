using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CollectionsAndAgingService
{
    public async Task<Result<DynamicCollectionForecastResultLegacyDto>> QueryDynamicCollectionForecastLegacyAsync(
        int companyId,
        DateTime? cutoffDateUtc = null,
        int intervalDays = 7,
        int? customerId = null,
        bool showDetail = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DynamicCollectionForecastResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (intervalDays <= 0)
            return Result<DynamicCollectionForecastResultLegacyDto>.Failure("El intervalo en días debe ser mayor a 0.", "INVALID_INTERVAL");

        var cutoff = (cutoffDateUtc?.Date ?? DateTime.UtcNow.Date);
        var query = _dbContext.AccountsReceivableInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && i.OutstandingBalance > 0m);

        if (customerId.HasValue && customerId.Value > 0)
            query = query.Where(i => i.CustomerId == customerId.Value);

        var invoices = await query.OrderBy(i => i.CustomerName).ThenBy(i => i.DueDateUtc).ToListAsync(ct);

        var details = new List<DynamicCollectionForecastDetailRowLegacyDto>();
        var groups = new Dictionary<int, (string Name, decimal Past, decimal P1, decimal P2, decimal P3, decimal P4)>();

        foreach (var inv in invoices)
        {
            var daysToDue = (inv.DueDateUtc.Date - cutoff).Days;
            if (!groups.TryGetValue(inv.CustomerId, out var agg))
                agg = (inv.CustomerName, 0m, 0m, 0m, 0m, 0m);

            string label;
            if (daysToDue < 0)
            {
                agg.Past += inv.OutstandingBalance;
                label = "VENCIDO";
            }
            else if (daysToDue < intervalDays)
            {
                agg.P1 += inv.OutstandingBalance;
                label = $"0-{intervalDays - 1}d";
            }
            else if (daysToDue < intervalDays * 2)
            {
                agg.P2 += inv.OutstandingBalance;
                label = $"{intervalDays}-{intervalDays * 2 - 1}d";
            }
            else if (daysToDue < intervalDays * 3)
            {
                agg.P3 += inv.OutstandingBalance;
                label = $"{intervalDays * 2}-{intervalDays * 3 - 1}d";
            }
            else
            {
                agg.P4 += inv.OutstandingBalance;
                label = $">={intervalDays * 3}d";
            }

            groups[inv.CustomerId] = agg;
            if (showDetail)
            {
                details.Add(new DynamicCollectionForecastDetailRowLegacyDto(
                    inv.Id, inv.InvoiceFolio, inv.CustomerId, inv.CustomerName,
                    inv.IssuedAtUtc, inv.DueDateUtc, label, inv.OutstandingBalance));
            }
        }

        var summaryRows = groups.Select(g => new DynamicCollectionForecastCustomerRowLegacyDto(
            g.Key, g.Value.Name, g.Value.Past, g.Value.P1, g.Value.P2, g.Value.P3, g.Value.P4,
            g.Value.Past + g.Value.P1 + g.Value.P2 + g.Value.P3 + g.Value.P4))
            .OrderByDescending(r => r.TotalBalance).ToList();

        return Result<DynamicCollectionForecastResultLegacyDto>.Success(new DynamicCollectionForecastResultLegacyDto(
            cutoff, intervalDays,
            summaryRows.Sum(r => r.PastDueAmount),
            summaryRows.Sum(r => r.Period1Amount),
            summaryRows.Sum(r => r.Period2Amount),
            summaryRows.Sum(r => r.Period3Amount),
            summaryRows.Sum(r => r.Period4Amount),
            summaryRows.Sum(r => r.TotalBalance),
            summaryRows,
            details));
    }

    public async Task<Result<ScheduledCollectionProjectionResultLegacyDto>> QueryScheduledCollectionsProjectionLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? timeInterval = "MES",
        string? includeCustomers = null,
        string? excludeCustomers = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ScheduledCollectionProjectionResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var start = (startDateUtc?.Date ?? DateTime.UtcNow.Date.AddDays(-30));
        var end = (endDateUtc?.Date ?? DateTime.UtcNow.Date.AddDays(60));
        if (start > end)
            return Result<ScheduledCollectionProjectionResultLegacyDto>.Failure("La fecha inicial no puede ser mayor a la fecha final.", "INVALID_DATE_RANGE");

        var interval = string.IsNullOrWhiteSpace(timeInterval) ? "MES" : timeInterval.Trim().ToUpperInvariant();
        var includes = ParseTokenList(includeCustomers);
        var excludes = ParseTokenList(excludeCustomers);

        var invoices = await _dbContext.AccountsReceivableInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && i.OutstandingBalance > 0m
                        && i.DueDateUtc >= start && i.DueDateUtc < end.AddDays(1))
            .ToListAsync(ct);

        if (includes.Count > 0)
            invoices = invoices.Where(i => includes.Any(tok => i.CustomerName.Contains(tok, StringComparison.OrdinalIgnoreCase)
                                                               || i.CustomerId.ToString(CultureInfo.InvariantCulture) == tok)).ToList();
        if (excludes.Count > 0)
            invoices = invoices.Where(i => !excludes.Any(tok => i.CustomerName.Contains(tok, StringComparison.OrdinalIgnoreCase)
                                                                || i.CustomerId.ToString(CultureInfo.InvariantCulture) == tok)).ToList();

        var customerTotals = invoices.GroupBy(i => i.CustomerId).ToDictionary(g => g.Key, g => g.Sum(x => x.OutstandingBalance));

        var rows = invoices
            .GroupBy(i => new { i.CustomerId, i.CustomerName, PeriodKey = FormatPeriodKey(i.DueDateUtc, interval) })
            .Select(g => new ScheduledCollectionCustomerPeriodRowLegacyDto(
                g.Key.CustomerId, g.Key.CustomerName, g.Key.PeriodKey,
                g.Sum(x => x.OutstandingBalance), customerTotals[g.Key.CustomerId]))
            .OrderBy(r => r.CustomerName).ThenBy(r => r.PeriodKey)
            .ToList();

        return Result<ScheduledCollectionProjectionResultLegacyDto>.Success(new ScheduledCollectionProjectionResultLegacyDto(
            start, end, interval, rows.Sum(r => r.PeriodAmount), rows));
    }

    private static List<string> ParseTokenList(string? csv) =>
        string.IsNullOrWhiteSpace(csv)
            ? new List<string>()
            : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private static string FormatPeriodKey(DateTime date, string interval) => interval switch
    {
        "DIA" => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        "SEMANA" => $"{date.Year}-W{ISOWeek.GetWeekOfYear(date):D2}",
        "QUINCENA" => $"{date:yyyy-MM}-{(date.Day <= 15 ? "Q1" : "Q2")}",
        _ => date.ToString("yyyy-MM", CultureInfo.InvariantCulture)
    };
}
