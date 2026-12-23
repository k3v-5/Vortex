using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<YardPortalSummaryWave15Dto>> GetYardPortalSummaryWave15Async(
        int companyId, CancellationToken ct = default)
    {
        var totalUnits = await _context.Units.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .CountAsync(ct);

        var inYard = await _context.YardVehicleMovementRecords.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .CountAsync(ct);

        return Result<YardPortalSummaryWave15Dto>.Success(
            new YardPortalSummaryWave15Dto(totalUnits, totalUnits, inYard));
    }
}
