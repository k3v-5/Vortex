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
    public async Task<Result<IReadOnlyList<UnitTelemetryAvailabilityWave16Dto>>> GetUnitAvailabilityAndTelemetryWave16Async(
        int companyId, string? statusFilter = null, string? economicFilter = null, CancellationToken ct = default)
    {
        var query = _context.Units.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var st = statusFilter.Trim();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(economicFilter))
        {
            var q = economicFilter.Trim();
            query = query.Where(x => x.EconomicNumber.Contains(q));
        }

        var units = await query.OrderBy(x => x.EconomicNumber).Take(100)
            .Select(x => new { x.Id, x.EconomicNumber, x.Status })
            .ToListAsync(ct);

        var telemetry = await _context.AssetTelemetryPositions.AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderByDescending(t => t.Id)
            .Take(200)
            .Select(t => new { t.AssetId, t.Latitude, t.Longitude, t.SpeedKmh })
            .ToListAsync(ct);

        var latestByUnit = telemetry.GroupBy(t => t.AssetId).ToDictionary(g => g.Key, g => g.First());
        var result = units.Select(u =>
        {
            latestByUnit.TryGetValue(u.Id, out var pos);
            return new UnitTelemetryAvailabilityWave16Dto(
                u.Id, u.EconomicNumber, u.Status,
                pos?.Latitude ?? 0m, pos?.Longitude ?? 0m, pos?.SpeedKmh ?? 0m);
        }).ToList();

        return Result<IReadOnlyList<UnitTelemetryAvailabilityWave16Dto>>.Success(result);
    }
}
