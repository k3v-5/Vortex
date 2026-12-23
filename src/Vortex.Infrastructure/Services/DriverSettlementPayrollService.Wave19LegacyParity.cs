using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementPayrollService
{
    public async Task<Result<IReadOnlyList<MassLiquidationReportItemWave19Dto>>> GetMassLiquidationReportWave19Async(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var items = await _context.DriverPayrollSettlements
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderByDescending(s => s.Id)
            .Take(50)
            .Select(s => new MassLiquidationReportItemWave19Dto(s.Id, s.SettlementFolio, s.DriverFullName, s.TotalDistanceKm))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MassLiquidationReportItemWave19Dto>>.Success(items);
    }
}
