using System;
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
    public async Task<Result<AssetTrackingReportResultLegacyDto>> QueryAssetTrackingHistoryLegacyAsync(
        int companyId,
        int? unitId = null,
        string? assetName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? ignitionFilter = null,
        bool stoppedOnly = false,
        decimal? minSpeedKmH = null,
        decimal? maxSpeedKmH = null,
        int topRows = 500,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AssetTrackingReportResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if ((!unitId.HasValue || unitId.Value <= 0) && string.IsNullOrWhiteSpace(assetName))
            return Result<AssetTrackingReportResultLegacyDto>.Failure("Seleccionar un Activo antes de filtrar.", "MISSING_ASSET");

        if (!startDateUtc.HasValue || !endDateUtc.HasValue || startDateUtc.Value >= endDateUtc.Value)
            return Result<AssetTrackingReportResultLegacyDto>.Failure("Seleccionar un rango de fechas valido", "INVALID_DATE_RANGE");

        var query = _context.VehiclePositionFixes
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted
                        && p.FixTimestampUtc >= startDateUtc.Value && p.FixTimestampUtc <= endDateUtc.Value);

        if (unitId.HasValue && unitId.Value > 0)
            query = query.Where(p => p.UnitId == unitId.Value);
        if (!string.IsNullOrWhiteSpace(assetName))
        {
            var term = assetName.Trim().ToUpperInvariant();
            query = query.Where(p => p.UnitEconomicNumber.ToUpper().Contains(term));
        }
        if (ignitionFilter == 1)
            query = query.Where(p => p.IsIgnitionOn);
        else if (ignitionFilter == 0)
            query = query.Where(p => !p.IsIgnitionOn);
        if (stoppedOnly)
            query = query.Where(p => !p.IsMoving || p.SpeedKmH == 0d);
        if (minSpeedKmH.HasValue)
        {
            var minSpd = (double)minSpeedKmH.Value;
            query = query.Where(p => p.SpeedKmH >= minSpd);
        }
        if (maxSpeedKmH.HasValue)
        {
            var maxSpd = (double)maxSpeedKmH.Value;
            query = query.Where(p => p.SpeedKmH <= maxSpd);
        }

        var safeTop = Math.Clamp(topRows, 1, 5000);
        var fixes = await query
            .OrderBy(p => p.FixTimestampUtc)
            .ThenBy(p => p.Id)
            .Take(safeTop)
            .ToListAsync(ct);

        const double earthRadiusKm = 6378.16;
        var points = new List<AssetTrackingPositionPointLegacyDto>(fixes.Count);
        double cumulative = 0d;

        for (int i = 0; i < fixes.Count; i++)
        {
            var cur = fixes[i];
            double segmentKm = 0d;
            if (i > 0)
            {
                var prev = fixes[i - 1];
                segmentKm = Math.Round(ComputeHaversineKm(prev.Latitude, prev.Longitude, cur.Latitude, cur.Longitude, earthRadiusKm), 3);
                cumulative += segmentKm;
            }

            points.Add(new AssetTrackingPositionPointLegacyDto(
                cur.Id, cur.UnitId, cur.UnitEconomicNumber, cur.FixTimestampUtc,
                cur.Latitude, cur.Longitude, (decimal)cur.SpeedKmH, cur.IsIgnitionOn, cur.IsMoving,
                cur.PanicButtonPressed, cur.LocationDescription, segmentKm, Math.Round(cumulative, 3)));
        }

        var label = !string.IsNullOrWhiteSpace(assetName)
            ? assetName.Trim().ToUpperInvariant()
            : (fixes.FirstOrDefault()?.UnitEconomicNumber ?? unitId?.ToString() ?? string.Empty);

        return Result<AssetTrackingReportResultLegacyDto>.Success(new AssetTrackingReportResultLegacyDto(
            label, startDateUtc.Value, endDateUtc.Value,
            points.Count, Math.Round(cumulative, 3), points.Count(p => p.PanicButtonPressed), points));
    }

    private static double ComputeHaversineKm(double lat1Deg, double lon1Deg, double lat2Deg, double lon2Deg, double radiusKm)
    {
        const double degToRad = Math.PI / 180.0;
        var dLat = (lat2Deg - lat1Deg) * degToRad;
        var dLon = (lon2Deg - lon1Deg) * degToRad;
        var rLat1 = lat1Deg * degToRad;
        var rLat2 = lat2Deg * degToRad;
        var a = Math.Sin(dLat / 2.0) * Math.Sin(dLat / 2.0)
                + Math.Cos(rLat1) * Math.Cos(rLat2) * Math.Sin(dLon / 2.0) * Math.Sin(dLon / 2.0);
        return 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(Math.Max(0.0, 1.0 - a))) * radiusKm;
    }
}
