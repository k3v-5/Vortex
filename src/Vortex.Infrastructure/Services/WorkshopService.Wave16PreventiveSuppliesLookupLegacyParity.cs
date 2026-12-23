using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<IReadOnlyList<PreventiveSupplyItemWave16Dto>>> GetPreventiveSuppliesAndPartsWave16Async(
        int companyId, int? workOrderId = null, CancellationToken ct = default)
    {
        var query = _dbContext.WorkOrderPartRequisitions.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (workOrderId.HasValue && workOrderId.Value > 0)
            query = query.Where(x => x.WorkOrderId == workOrderId.Value);

        var items = await query
            .OrderByDescending(x => x.Id)
            .Take(200)
            .Select(x => new PreventiveSupplyItemWave16Dto(
                x.Id, x.WorkOrderId, x.ProductCode, x.PartDescription, x.QuantityRequested, x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PreventiveSupplyItemWave16Dto>>.Success(items);
    }
}
