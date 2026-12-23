using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RouteHighwayService
{
    public async Task<Result<SegmentTrajectoryFullInfoLegacyDto>> GetSegmentTrajectoryFullInfoLegacyAsync(
        int companyId,
        int segmentId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SegmentTrajectoryFullInfoLegacyDto>.Failure("Empresa requerida.");

        var segment = await _dbContext.HighwaySegments
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == segmentId && s.CompanyId == companyId && !s.IsDeleted, ct);

        if (segment == null)
            return Result<SegmentTrajectoryFullInfoLegacyDto>.Failure("Tramo carretero no encontrado.", "NOT_FOUND");

        var usaApiCasetas = await ResolveUsaApiCasetasAsync(companyId, ct);

        var trajectory = await _dbContext.RouteTrajectoryGeometries
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.SegmentId == segmentId && !t.IsDeleted && t.IsActive)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct);

        var wayPoints = string.IsNullOrWhiteSpace(trajectory?.EncodedWaypointsJson)
            ? "[]"
            : trajectory!.EncodedWaypointsJson.Trim();

        return Result<SegmentTrajectoryFullInfoLegacyDto>.Success(new SegmentTrajectoryFullInfoLegacyDto(
            segment.Id,
            companyId,
            segment.SegmentCode,
            segment.SegmentName,
            segment.DistanceKm,
            segment.EncodedPolyline ?? string.Empty,
            wayPoints,
            usaApiCasetas));
    }

    public async Task<Result<SegmentTrajectoryFullInfoLegacyDto>> SaveSegmentTrajectoryFullInfoLegacyAsync(
        int companyId,
        int segmentId,
        SaveSegmentTrajectoryLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SegmentTrajectoryFullInfoLegacyDto>.Failure("Empresa requerida.");

        var segment = await _dbContext.HighwaySegments
            .FirstOrDefaultAsync(s => s.Id == segmentId && s.CompanyId == companyId && !s.IsDeleted, ct);

        if (segment == null)
            return Result<SegmentTrajectoryFullInfoLegacyDto>.Failure("Tramo carretero no encontrado.", "NOT_FOUND");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        var normalizedWayPoints = string.IsNullOrWhiteSpace(request.WayPoints) ? "[]" : request.WayPoints.Trim();

        segment.EncodedPolyline = request.EncodedPolyline?.Trim() ?? string.Empty;
        segment.UpdatedAtUtc = DateTime.UtcNow;
        segment.UpdatedBy = actor;

        var trajectory = await _dbContext.RouteTrajectoryGeometries
            .Where(t => t.CompanyId == companyId && t.SegmentId == segmentId && !t.IsDeleted && t.IsActive)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct);

        if (trajectory == null)
        {
            trajectory = new RouteTrajectoryGeometry
            {
                CompanyId = companyId,
                SegmentId = segmentId,
                TrajectoryName = string.IsNullOrWhiteSpace(request.TrajectoryName) ? segment.SegmentName : request.TrajectoryName.Trim(),
                OriginName = segment.OriginLocalityName,
                DestName = segment.DestinationLocalityName,
                DistanceKm = segment.DistanceKm,
                OriginLat = request.OriginLat ?? 0d,
                OriginLon = request.OriginLon ?? 0d,
                DestLat = request.DestLat ?? 0d,
                DestLon = request.DestLon ?? 0d,
                EncodedWaypointsJson = normalizedWayPoints,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.RouteTrajectoryGeometries.Add(trajectory);
        }
        else
        {
            trajectory.EncodedWaypointsJson = normalizedWayPoints;
            if (!string.IsNullOrWhiteSpace(request.TrajectoryName))
                trajectory.TrajectoryName = request.TrajectoryName.Trim();
            if (request.OriginLat.HasValue) trajectory.OriginLat = request.OriginLat.Value;
            if (request.OriginLon.HasValue) trajectory.OriginLon = request.OriginLon.Value;
            if (request.DestLat.HasValue) trajectory.DestLat = request.DestLat.Value;
            if (request.DestLon.HasValue) trajectory.DestLon = request.DestLon.Value;
            trajectory.UpdatedAtUtc = DateTime.UtcNow;
            trajectory.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        var usaApiCasetas = await ResolveUsaApiCasetasAsync(companyId, ct);

        return Result<SegmentTrajectoryFullInfoLegacyDto>.Success(new SegmentTrajectoryFullInfoLegacyDto(
            segment.Id,
            companyId,
            segment.SegmentCode,
            segment.SegmentName,
            segment.DistanceKm,
            segment.EncodedPolyline,
            normalizedWayPoints,
            usaApiCasetas));
    }

    public async Task<Result<string>> DeleteSegmentTrajectoryLegacyAsync(
        int companyId,
        int segmentId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var segment = await _dbContext.HighwaySegments
            .FirstOrDefaultAsync(s => s.Id == segmentId && s.CompanyId == companyId && !s.IsDeleted, ct);

        if (segment == null)
            return Result<string>.Failure("Tramo carretero no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        segment.EncodedPolyline = string.Empty;
        segment.UpdatedAtUtc = DateTime.UtcNow;
        segment.UpdatedBy = actor;

        var activeTrajectories = await _dbContext.RouteTrajectoryGeometries
            .Where(t => t.CompanyId == companyId && t.SegmentId == segmentId && !t.IsDeleted)
            .ToListAsync(ct);

        foreach (var t in activeTrajectories)
        {
            t.IsDeleted = true;
            t.IsActive = false;
            t.UpdatedAtUtc = DateTime.UtcNow;
            t.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Trayectoria eliminada correctamente.");
    }

    private async Task<bool> ResolveUsaApiCasetasAsync(int companyId, CancellationToken ct)
    {
        var raw = await _dbContext.CompanyParameterSettings
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted &&
                        p.ParameterKey.ToUpper() == "USAAPIACTUALIZACIONCASETAS")
            .Select(p => p.ParameterValue)
            .FirstOrDefaultAsync(ct);

        return string.Equals(raw?.Trim(), "1", StringComparison.OrdinalIgnoreCase)
            || string.Equals(raw?.Trim(), "TRUE", StringComparison.OrdinalIgnoreCase)
            || string.Equals(raw?.Trim(), "SI", StringComparison.OrdinalIgnoreCase);
    }
}
