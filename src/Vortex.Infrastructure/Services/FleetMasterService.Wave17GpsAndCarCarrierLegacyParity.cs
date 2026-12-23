using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<GpsCarCarrierItemWave17Dto>>> GetGpsAndCarCarrierInventoryWave17Async(
        int companyId, string? statusFilter = null, CancellationToken ct = default)
    {
        var uQuery = _context.Units.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var st = statusFilter.Trim();
            uQuery = uQuery.Where(x => x.Status == st);
        }

        var units = await uQuery.OrderBy(x => x.EconomicNumber).Take(100)
            .Select(x => new { x.Id, x.EconomicNumber, x.UnitType, x.Status })
            .ToListAsync(ct);

        var telemetry = await _context.AssetTelemetryPositions.AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderByDescending(t => t.Id)
            .Take(200)
            .Select(t => new { t.AssetId, t.Latitude, t.Longitude })
            .ToListAsync(ct);

        var latest = telemetry.GroupBy(t => t.AssetId).ToDictionary(g => g.Key, g => g.First());
        var rows = units.Select(u =>
        {
            latest.TryGetValue(u.Id, out var pos);
            return new GpsCarCarrierItemWave17Dto(
                u.Id, u.EconomicNumber, u.UnitType, u.Status,
                pos?.Latitude ?? 0m, pos?.Longitude ?? 0m);
        }).ToList();

        return Result<IReadOnlyList<GpsCarCarrierItemWave17Dto>>.Success(rows);
    }
}
