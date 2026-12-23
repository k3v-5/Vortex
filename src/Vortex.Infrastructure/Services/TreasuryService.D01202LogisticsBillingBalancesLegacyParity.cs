using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<LogisticsBillingBalancesReportResultLegacyDto>> QueryLogisticsBillingBalancesReportLegacyAsync(
        int companyId,
        int? clientId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int balanceFilterMode = 0,
        string? alias = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LogisticsBillingBalancesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default range (brwReporteFacturacionSaldoLogistica.aspx.cs L39-40): Today-30d .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.AddDays(-30)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _context.LogisticsAgingBalanceItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.InvoiceDateUtc >= start
                && x.InvoiceDateUtc <= end);

        if (clientId is > 0)
            query = query.Where(x => x.ClientId == clientId.Value);

        if (!string.IsNullOrWhiteSpace(alias))
        {
            var term = alias.Trim();
            query = query.Where(x =>
                x.ClientName.Contains(term) ||
                x.InvoiceFolio.Contains(term) ||
                x.AgingBucket.Contains(term) ||
                x.FiscalUuid.Contains(term));
        }

        query = balanceFilterMode switch
        {
            1 => query.Where(x => x.CurrentBalanceMxn > 0m),
            2 => query.Where(x => x.CurrentBalanceMxn <= 0m),
            _ => query
        };

        var items = await query
            .OrderByDescending(x => x.InvoiceDateUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new LogisticsBillingBalanceItemLegacyDto(
                x.Id,
                x.InvoiceId,
                x.InvoiceFolio,
                x.ClientId,
                x.ClientName,
                x.FiscalUuid,
                x.InvoiceDateUtc,
                x.DueDateUtc,
                x.TotalAmountMxn,
                x.TotalAmountMxn - x.CurrentBalanceMxn,
                x.CurrentBalanceMxn,
                x.DaysOverdue,
                x.AgingBucket,
                x.LastPaymentDateUtc))
            .ToListAsync(ct);

        return Result<LogisticsBillingBalancesReportResultLegacyDto>.Success(
            new LogisticsBillingBalancesReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.TotalAmountMxn),
                items.Sum(i => i.PaidAmountMxn),
                items.Sum(i => i.CurrentBalanceMxn),
                items));
    }
}
