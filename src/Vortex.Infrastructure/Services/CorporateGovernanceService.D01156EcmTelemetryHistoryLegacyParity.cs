using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    private const double EarthRadiusKm = 6378.16;

    public async Task<Result<EcmHistoryReportLegacyDto>> QueryEcmPositionHistoryLegacyAsync(
        int companyId,
        string unitCode,
        DateTime startDateUtc,
        DateTime endDateUtc,
        string historyVersion = "V2",
        bool? ignitionOn = null,
        decimal? minSpeedKmh = null,
        bool onlyStopped = false,
        int? maxRows = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(unitCode))
            return Result<EcmHistoryReportLegacyDto>.Failure("Seleccionar un Activo antes de filtrar.", "VALIDATION_ERROR");

        if (startDateUtc >= endDateUtc)
            return Result<EcmHistoryReportLegacyDto>.Failure("Seleccionar un rango de fechas valido.", "VALIDATION_ERROR");

        var version = string.IsNullOrWhiteSpace(historyVersion) ? "V2" : historyVersion.Trim().ToUpperInvariant();
        var cleanUnit = unitCode.Trim().ToUpperInvariant();

        var query = _dbContext.EcmPositionHistoryLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.HistoryVersion == version
                && x.UnitCode == cleanUnit && x.RecordedAtUtc >= startDateUtc && x.RecordedAtUtc <= endDateUtc);

        if (ignitionOn.HasValue)
            query = query.Where(x => x.IgnitionOn == ignitionOn.Value);
        if (minSpeedKmh.HasValue && minSpeedKmh.Value > 0m)
            query = query.Where(x => x.SpeedKmh >= minSpeedKmh.Value);
        if (onlyStopped)
            query = query.Where(x => x.IsStopped);

        query = query.OrderBy(x => x.RecordedAtUtc).ThenBy(x => x.Id);
        if (maxRows.HasValue && maxRows.Value > 0)
            query = query.Take(maxRows.Value);

        var rows = await query.ToListAsync(ct);

        decimal dieselConsumed = 0m;
        decimal routeOdoKm = 0m;
        double haversineKm = 0.0;

        if (rows.Count > 1)
        {
            var first = rows[0];
            var last = rows[^1];
            dieselConsumed = Math.Abs(first.CumulativeDieselLiters - last.CumulativeDieselLiters);

            for (int i = 0; i < rows.Count; i++)
            {
                decimal diff = Math.Abs(first.OdometerKm - rows[i].OdometerKm);
                if (diff < 2000m)
                    routeOdoKm = diff;

                if (i > 0)
                    haversineKm += ComputeHaversineKm((double)rows[i - 1].Latitude, (double)rows[i - 1].Longitude, (double)rows[i].Latitude, (double)rows[i].Longitude);
            }
        }

        decimal calcKmpl = dieselConsumed > 0m ? Math.Round(routeOdoKm / dieselConsumed, 2) : 0m;
        decimal avgLoaded = rows.Count > 0 ? Math.Round(rows.Average(r => r.LoadedEfficiencyKmpl), 2) : 0m;
        decimal avgEmpty = rows.Count > 0 ? Math.Round(rows.Average(r => r.EmptyEfficiencyKmpl), 2) : 0m;

        return Result<EcmHistoryReportLegacyDto>.Success(new EcmHistoryReportLegacyDto(
            cleanUnit,
            version,
            rows.Count,
            Math.Round(routeOdoKm, 2),
            Math.Round((decimal)haversineKm, 2),
            Math.Round(dieselConsumed, 2),
            calcKmpl,
            avgLoaded,
            avgEmpty,
            rows.Select(MapEcmHistoryDto).ToList()));
    }

    public async Task<Result<EcmPositionHistoryRowLegacyDto>> RecordEcmHistoryPositionLegacyAsync(
        RecordEcmHistoryPositionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordEcmHistoryPositionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<EcmPositionHistoryRowLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = new EcmPositionHistoryLegacyRecord
        {
            CompanyId = request.CompanyId,
            HistoryVersion = request.HistoryVersion.Trim().ToUpperInvariant(),
            UnitCode = request.UnitCode.Trim().ToUpperInvariant(),
            RecordedAtUtc = request.RecordedAtUtc,
            IgnitionOn = request.IgnitionOn,
            SpeedKmh = request.SpeedKmh,
            IsStopped = request.IsStopped,
            OdometerKm = request.OdometerKm,
            CumulativeDieselLiters = request.CumulativeDieselLiters,
            LoadedEfficiencyKmpl = request.LoadedEfficiencyKmpl,
            EmptyEfficiencyKmpl = request.EmptyEfficiencyKmpl,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.EcmPositionHistoryLegacyRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<EcmPositionHistoryRowLegacyDto>.Success(MapEcmHistoryDto(entity));
    }

    private static double ComputeHaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        double rLat1 = lat1 * Math.PI / 180.0;
        double rLon1 = lon1 * Math.PI / 180.0;
        double rLat2 = lat2 * Math.PI / 180.0;
        double rLon2 = lon2 * Math.PI / 180.0;
        double dLat = rLat2 - rLat1;
        double dLon = rLon2 - rLon1;
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                 + Math.Cos(rLat1) * Math.Cos(rLat2) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a)) * EarthRadiusKm;
    }

    private static EcmPositionHistoryRowLegacyDto MapEcmHistoryDto(EcmPositionHistoryLegacyRecord x)
    {
        return new EcmPositionHistoryRowLegacyDto(
            x.Id, x.CompanyId, x.HistoryVersion, x.UnitCode, x.RecordedAtUtc, x.IgnitionOn,
            x.SpeedKmh, x.IsStopped, x.OdometerKm, x.CumulativeDieselLiters,
            x.LoadedEfficiencyKmpl, x.EmptyEfficiencyKmpl, x.Latitude, x.Longitude);
    }
}
