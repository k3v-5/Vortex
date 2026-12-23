using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CommercialCrmService
{
    public async Task<Result<CrmFollowupReportWave02Dto>> QueryCrmFollowupReportWave02Async(
        int companyId,
        string? accountSearch = null,
        int? executiveId = null,
        string? activityStatus = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CrmFollowupReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var accounts = await _dbContext.CrmCompanyAccounts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId)
            .ToDictionaryAsync(a => a.Id, ct);

        var query = _dbContext.CrmActivitySchedules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(act => !act.IsDeleted && act.CompanyId == companyId);

        if (executiveId is > 0)
            query = query.Where(act => act.ExecutiveId == executiveId.Value);

        if (!string.IsNullOrWhiteSpace(activityStatus))
        {
            var st = activityStatus.Trim().ToUpperInvariant();
            query = query.Where(act => act.ActivityStatus.ToUpper() == st);
        }

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(act => act.ScheduledStartUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(act => act.ScheduledStartUtc <= e);
        }

        var rows = await query.OrderByDescending(a => a.ScheduledStartUtc).ToListAsync(ct);

        var items = rows.Select(act =>
        {
            accounts.TryGetValue(act.CrmCompanyAccountId, out var acc);
            return new CrmFollowupItemWave02Dto(
                act.Id,
                act.CrmCompanyAccountId,
                acc?.AccountCode ?? string.Empty,
                acc?.LegalName ?? string.Empty,
                acc?.TradeName ?? string.Empty,
                act.ActivityType,
                act.Subject,
                act.Description,
                act.ScheduledStartUtc,
                act.ScheduledEndUtc,
                act.ActivityStatus,
                act.ExecutiveId);
        }).Where(i => string.IsNullOrWhiteSpace(accountSearch)
            || i.AccountCode.Contains(accountSearch.Trim(), StringComparison.OrdinalIgnoreCase)
            || i.LegalName.Contains(accountSearch.Trim(), StringComparison.OrdinalIgnoreCase)
            || i.TradeName.Contains(accountSearch.Trim(), StringComparison.OrdinalIgnoreCase)
            || i.Subject.Contains(accountSearch.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Result<CrmFollowupReportWave02Dto>.Success(new CrmFollowupReportWave02Dto(companyId, items.Count, items));
    }
}
