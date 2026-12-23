using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleService
{
    public async Task<Result<TiresTrafficLightReportWave03Dto>> QueryTiresTrafficLightWave03Async(
        int companyId,
        string? colorFilter = null,
        string? unitCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TiresTrafficLightReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.TireMasters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            query = query.Where(t => t.CurrentUnitEconomicNumber != null && t.CurrentUnitEconomicNumber.Contains(term));
        }

        var rows = await query.OrderBy(t => t.CurrentTreadDepthMm).ToListAsync(ct);

        var mapped = rows.Select(t =>
        {
            var color = t.CurrentTreadDepthMm <= 3m
                ? "ROJO"
                : t.CurrentTreadDepthMm <= 6m
                    ? "AMARILLO"
                    : "VERDE";

            return new TireTrafficLightItemWave03Dto(
                t.Id,
                t.Folio,
                t.EconomicNumber,
                t.SerialNumber,
                t.BrandName,
                t.CurrentTreadDepthMm,
                t.OriginalTreadDepthMm,
                color,
                t.CurrentUnitEconomicNumber,
                t.Status);
        }).ToList();

        var red = mapped.Count(i => i.TrafficLightColor == "ROJO");
        var yellow = mapped.Count(i => i.TrafficLightColor == "AMARILLO");
        var green = mapped.Count(i => i.TrafficLightColor == "VERDE");

        if (!string.IsNullOrWhiteSpace(colorFilter))
        {
            var cf = colorFilter.Trim().ToUpperInvariant();
            mapped = mapped.Where(i => i.TrafficLightColor == cf).ToList();
        }

        return Result<TiresTrafficLightReportWave03Dto>.Success(
            new TiresTrafficLightReportWave03Dto(companyId, mapped.Count, red, yellow, green, mapped));
    }
}
