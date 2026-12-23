using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<IReadOnlyList<WorkerLookupItemWave14Dto>>> LookupWorkersByModeWave14Async(
        int companyId, string? workerMode = null, string? statusFilter = null, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.Employees.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        var mode = (workerMode ?? string.Empty).Trim().ToUpperInvariant();
        if (mode == "ACTIVOS")
            query = query.Where(x => x.Status == "ACTIVO");
        else if (mode == "MANTENIMIENTO")
            query = query.Where(x => x.JobTitle.Contains("MECAN") || x.JobTitle.Contains("TALLER") || x.JobTitle.Contains("MTTO"));
        else if (mode == "PATIOS")
            query = query.Where(x => x.JobTitle.Contains("PATIO") || x.JobTitle.Contains("AMARRADOR"));

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var st = statusFilter.Trim();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            query = query.Where(x => x.FullName.Contains(q) || x.EmployeeNumber.Contains(q) || x.Rfc.Contains(q));
        }

        var items = await query
            .OrderBy(x => x.FullName)
            .Take(200)
            .Select(x => new WorkerLookupItemWave14Dto(
                x.Id,
                x.EmployeeNumber,
                x.FullName,
                x.JobTitle,
                x.Status,
                x.Rfc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkerLookupItemWave14Dto>>.Success(items);
    }
}
