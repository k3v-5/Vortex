using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<FleetKmYieldReportWave02Dto>> QueryKmYieldSummaryReportWave02Async(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? unitCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FleetKmYieldReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var fuelQuery = _context.FuelLoads
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(f => !f.IsDeleted && f.CompanyId == companyId);

        var tripQuery = _context.TripProfitabilities
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            fuelQuery = fuelQuery.Where(f => f.LoadDateUtc >= s);
            tripQuery = tripQuery.Where(t => t.CreatedAtUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            fuelQuery = fuelQuery.Where(f => f.LoadDateUtc <= e);
            tripQuery = tripQuery.Where(t => t.CreatedAtUtc <= e);
        }

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            fuelQuery = fuelQuery.Where(f => f.UnitEconomicNumber.Contains(term));
            tripQuery = tripQuery.Where(t => t.TractorUnitCode.Contains(term));
        }

        var loads = await fuelQuery.ToListAsync(ct);
        var trips = await tripQuery.ToListAsync(ct);

        var unitKeys = loads.Select(l => l.UnitEconomicNumber)
            .Concat(trips.Select(t => t.TractorUnitCode))
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(u => u)
            .ToList();

        var items = new List<FleetKmYieldItemWave02Dto>(unitKeys.Count);
        foreach (var unit in unitKeys)
        {
            var unitLoads = loads.Where(l => string.Equals(l.UnitEconomicNumber, unit, StringComparison.OrdinalIgnoreCase)).ToList();
            var unitTrips = trips.Where(t => string.Equals(t.TractorUnitCode, unit, StringComparison.OrdinalIgnoreCase)).ToList();

            var km = unitTrips.Sum(t => t.TotalDistanceKm);
            var liters = unitLoads.Sum(l => l.Liters);
            var spend = unitLoads.Sum(l => l.Liters * l.PricePerLiter);
            var yieldKmL = liters > 0m ? Math.Round(km / liters, 2) : 0m;

            items.Add(new FleetKmYieldItemWave02Dto(unit, unitLoads.Count, unitTrips.Count, km, liters, spend, yieldKmL));
        }

        var totalKm = items.Sum(i => i.TotalKm);
        var totalLiters = items.Sum(i => i.TotalLiters);
        var overall = totalLiters > 0m ? Math.Round(totalKm / totalLiters, 2) : 0m;

        return Result<FleetKmYieldReportWave02Dto>.Success(
            new FleetKmYieldReportWave02Dto(companyId, items.Count, totalKm, totalLiters, overall, items));
    }
}
