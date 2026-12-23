using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TireManagementService
{
    public async Task<Result<IReadOnlyList<TireInspectionItemWave14Dto>>> GetLatestTireInspectionsWave14Async(
        int companyId, int? tireAssetId = null, CancellationToken ct = default)
    {
        var query = _context.TireInspections.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (tireAssetId.HasValue && tireAssetId.Value > 0)
            query = query.Where(x => x.TireAssetId == tireAssetId.Value);

        var rows = await query
            .OrderByDescending(x => x.InspectionDateUtc)
            .Take(200)
            .Select(x => new TireInspectionItemWave14Dto(
                x.Id,
                x.TireAssetId,
                x.InspectionDateUtc,
                x.InspectorName,
                x.MeasuredTreadDepthMm,
                x.MeasuredPressurePsi,
                x.HasDamage))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireInspectionItemWave14Dto>>.Success(rows);
    }

    public async Task<Result<TireInspectionItemWave14Dto>> RecordTireInspectionWave14Async(
        int companyId, TireInspectionWave14Request request, string user = "system", CancellationToken ct = default)
    {
        var inspection = new TireInspection
        {
            CompanyId = companyId,
            TireAssetId = request.TireAssetId,
            InspectionDateUtc = DateTime.UtcNow,
            InspectorName = request.InspectorName.Trim(),
            MeasuredTreadDepthMm = request.MeasuredTreadDepthMm,
            MeasuredPressurePsi = request.MeasuredPressurePsi,
            HasDamage = request.HasDamage,
            DamageDescription = request.DamageDescription?.Trim() ?? string.Empty,
            ActionRecommended = request.HasDamage ? "REVISION_REPARACION" : "CONTINUAR_OPERACION",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _context.TireInspections.Add(inspection);
        await _context.SaveChangesAsync(ct);

        return Result<TireInspectionItemWave14Dto>.Success(new TireInspectionItemWave14Dto(
            inspection.Id,
            inspection.TireAssetId,
            inspection.InspectionDateUtc,
            inspection.InspectorName,
            inspection.MeasuredTreadDepthMm,
            inspection.MeasuredPressurePsi,
            inspection.HasDamage));
    }
}
