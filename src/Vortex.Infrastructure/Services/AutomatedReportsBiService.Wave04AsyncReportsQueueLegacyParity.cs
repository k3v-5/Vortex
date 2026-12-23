using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<AsyncReportsQueueWave04ResponseDto>> GetAsyncReportsQueueWave04Async(
        int companyId, string? status = null, string? search = null,
        DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken ct = default)
    {
        var query = _dbContext.GenericReportExecutionLogs.AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(l => l.Status.ToUpper() == st);
        }
        if (fromUtc.HasValue)
            query = query.Where(l => l.ExecutedAtUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(l => l.ExecutedAtUtc <= toUtc.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(l => l.ReportKey.ToLower().Contains(term) || l.ReportName.ToLower().Contains(term) || l.ExecutedBy.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(l => l.ExecutedAtUtc).Take(300)
            .Select(l => new AsyncReportRequestRowWave04Dto(
                l.Id, l.ReportKey, l.ReportName, l.ExecutedBy, l.ExecutedAtUtc,
                l.OutputFormat, l.FileSizeBytes, l.ExecutionDurationMs, l.Status))
            .ToListAsync(ct);

        return Result<AsyncReportsQueueWave04ResponseDto>.Success(new AsyncReportsQueueWave04ResponseDto(rows.Count, rows));
    }
}
