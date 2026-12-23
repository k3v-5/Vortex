using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityAndComplianceService
{
    public async Task<Result<IReadOnlyList<IsoDispositionLocationWave09Dto>>> GetIsoEndRetentionDispositionLocationsWave09Async(
        int companyId, CancellationToken ct = default)
    {
        var list = await _context.IsoDocumentArchiveLocations
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted)
            .OrderBy(l => l.LocationName)
            .Select(l => new IsoDispositionLocationWave09Dto(
                l.Id, l.LocationCode, l.LocationName, l.PhysicalBuilding, l.IsCloudStorage, l.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IsoDispositionLocationWave09Dto>>.Success(list);
    }
}
