using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<IReadOnlyList<TripLookupItemWave14Dto>>> LookupTripsWave14Async(
        int companyId, string? statusFilter = null, string? folioFilter = null, CancellationToken ct = default)
    {
        var query = _context.AssignmentOrders.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var st = statusFilter.Trim();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(folioFilter))
        {
            var fl = folioFilter.Trim();
            query = query.Where(x => x.Folio.Contains(fl) || x.Serie.Contains(fl));
        }

        var rows = await query
            .OrderByDescending(x => x.Id)
            .Take(200)
            .Select(x => new TripLookupItemWave14Dto(
                x.Id,
                x.Folio,
                x.TripType,
                x.Origin ?? string.Empty,
                x.Destination ?? string.Empty,
                x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripLookupItemWave14Dto>>.Success(rows);
    }
}
