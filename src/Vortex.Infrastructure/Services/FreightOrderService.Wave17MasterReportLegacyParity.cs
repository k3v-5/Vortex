using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<IReadOnlyList<MasterFreightOrderReportItemWave17Dto>>> GetMasterFreightOrdersReportWave17Async(
        int companyId, string? statusFilter = null, string? folioFilter = null, CancellationToken ct = default)
    {
        var query = _dbContext.CustomerFreightOrders.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(folioFilter))
        {
            var fl = folioFilter.Trim();
            query = query.Where(x => x.Folio.Contains(fl) || x.CustomerName.Contains(fl));
        }

        var items = await query
            .OrderByDescending(x => x.Id)
            .Take(200)
            .Select(x => new MasterFreightOrderReportItemWave17Dto(
                x.Id, x.Folio, x.CustomerName, x.OriginLocationName, x.DestinationLocationName, x.Status.ToString()))
            .ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(statusFilter))
            items = items.Where(x => x.Status == statusFilter.Trim()).ToList();

        return Result<IReadOnlyList<MasterFreightOrderReportItemWave17Dto>>.Success(items);
    }
}
