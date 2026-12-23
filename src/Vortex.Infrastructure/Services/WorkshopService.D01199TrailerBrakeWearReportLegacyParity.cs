using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<TrailerBrakeWearReportResultLegacyDto>> QueryTrailerBrakeWearReportLegacyAsync(
        int companyId,
        string? trailerNumber = null,
        string? verdict = null,
        bool onlyNonCompliant = false,
        decimal liningWearThresholdMm = 6.0m,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrailerBrakeWearReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var threshold = liningWearThresholdMm > 0m ? liningWearThresholdMm : 6.0m;

        var query = _dbContext.TrailerAirBrakeInspectionLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(trailerNumber))
        {
            var term = trailerNumber.Trim();
            query = query.Where(x => x.TrailerNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(verdict) && !string.Equals(verdict, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var v = verdict.Trim().ToUpperInvariant();
            query = query.Where(x => x.Verdict.ToUpper() == v);
        }

        if (onlyNonCompliant)
            query = query.Where(x => !x.Nom068Compliant);

        var rows = await query
            .OrderByDescending(x => x.InspectionDateUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var items = rows.Select(x => new TrailerBrakeWearItemLegacyDto(
            x.Id,
            x.Folio,
            x.TrailerNumber,
            x.InspectionDateUtc,
            x.InspectorName,
            x.StrokeMeasurementMmAxle1,
            x.StrokeMeasurementMmAxle2,
            x.LiningThicknessMmAxle1,
            x.LiningThicknessMmAxle2,
            x.AirPressureLeakPsiPerMin,
            x.Nom068Compliant,
            x.LiningThicknessMmAxle1 < threshold || x.LiningThicknessMmAxle2 < threshold || !x.Nom068Compliant,
            x.Verdict)).ToList();

        return Result<TrailerBrakeWearReportResultLegacyDto>.Success(
            new TrailerBrakeWearReportResultLegacyDto(
                companyId,
                items.Count,
                items.Count(i => i.IsCriticalWear),
                items.Count(i => !i.Nom068Compliant),
                threshold,
                items));
    }
}
