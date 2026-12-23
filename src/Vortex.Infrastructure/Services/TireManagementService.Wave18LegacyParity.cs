using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Infrastructure.Services;

public partial class TireManagementService
{
    public async Task<Result<IReadOnlyList<TireConditionItemWave18Dto>>> GetTireConditionsCatalogWave18Async(
        int companyId,
        bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var query = _context.TireConditionCatalogRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (onlyActive)
        {
            query = query.Where(c => c.IsActive);
        }

        var items = await query
            .OrderBy(c => c.ConditionName)
            .Select(c => new TireConditionItemWave18Dto(c.Id, c.ConditionCode, c.ConditionName, c.IsActive))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TireConditionItemWave18Dto>>.Success(items);
    }
}
