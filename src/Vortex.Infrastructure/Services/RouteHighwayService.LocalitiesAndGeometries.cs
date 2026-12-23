using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RouteHighwayService
{
    public async Task<IReadOnlyList<GeographicLocalityDto>> GetLocalitiesAsync(string? state, CancellationToken ct = default)
    {
        var query = _dbContext.GeographicLocalities
            .AsNoTracking()
            .Where(l => !l.IsDeleted);

        if (!string.IsNullOrWhiteSpace(state))
        {
            query = query.Where(l => l.State.ToLower().Contains(state.ToLower()));
        }

        var list = await query
            .OrderBy(l => l.State)
            .ThenBy(l => l.Name)
            .ToListAsync(ct);

        return list.Select(MapLocalityToDto).ToList();
    }

    public async Task<Result<GeographicLocalityDto>> CreateOrUpdateLocalityAsync(int? id, CreateOrUpdateGeographicLocalityPayload payload, CancellationToken ct = default)
    {
        var validation = await _localityValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
            return Result<GeographicLocalityDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        GeographicLocality locality;
        if (id.HasValue && id.Value > 0)
        {
            locality = await _dbContext.GeographicLocalities
                .FirstOrDefaultAsync(l => l.Id == id.Value && !l.IsDeleted, ct)
                ?? throw new InvalidOperationException($"Localidad {id.Value} no encontrada.");
        }
        else
        {
            var exists = await _dbContext.GeographicLocalities
                .AnyAsync(l => l.LocalityCode == payload.LocalityCode && !l.IsDeleted, ct);
            if (exists)
                return Result<GeographicLocalityDto>.Failure($"Ya existe una localidad con el código '{payload.LocalityCode}'.");

            locality = new GeographicLocality
            {
                CompanyId = CurrentCompanyId,
                LocalityCode = payload.LocalityCode,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _dbContext.GeographicLocalities.Add(locality);
        }

        locality.Name = payload.Name;
        locality.State = payload.State;
        locality.Municipality = payload.Municipality;
        locality.PostalCode = payload.PostalCode;
        locality.Latitude = payload.Latitude;
        locality.Longitude = payload.Longitude;
        locality.ContactPhone = payload.ContactPhone ?? string.Empty;
        locality.HasOperatingGeofence = payload.HasOperatingGeofence;

        if (Enum.TryParse<GeographicHubType>(payload.HubType, true, out var hubType))
        {
            locality.HubType = hubType;
        }

        int maxRadius = Policy.GetMaxGeofenceRadiusMeters(locality.HubType);
        locality.GeofenceRadiusMeters = payload.GeofenceRadiusMeters.HasValue
            ? Math.Min(payload.GeofenceRadiusMeters.Value, maxRadius)
            : maxRadius;

        locality.UpdatedAtUtc = DateTime.UtcNow;
        locality.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<GeographicLocalityDto>.Success(MapLocalityToDto(locality));
    }

    public async Task<IReadOnlyList<SegmentMovementClassificationDto>> GetMovementClassificationsAsync(CancellationToken ct = default)
    {
        var list = await _dbContext.SegmentMovementClassifications
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.ClassificationCode)
            .ToListAsync(ct);

        return list.Select(c => new SegmentMovementClassificationDto(
            c.Id,
            c.CompanyId,
            c.ClassificationCode,
            c.Description,
            c.MovementType.ToString(),
            c.DriverPayRateMultiplier,
            c.FuelAllowanceFactor,
            c.RequiresAuthorizedSecurityEscort,
            c.IsActive,
            c.CreatedAtUtc
        )).ToList();
    }

    public async Task<Result<SegmentMovementClassificationDto>> CreateMovementClassificationAsync(RegisterMovementClassificationPayload payload, CancellationToken ct = default)
    {
        var validation = await _classificationValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
            return Result<SegmentMovementClassificationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var exists = await _dbContext.SegmentMovementClassifications
            .AnyAsync(c => c.ClassificationCode == payload.ClassificationCode && !c.IsDeleted, ct);
        if (exists)
            return Result<SegmentMovementClassificationDto>.Failure($"La clasificación '{payload.ClassificationCode}' ya existe.");

        Enum.TryParse<HighwayMovementType>(payload.MovementType, true, out var movType);

        var entity = new SegmentMovementClassification
        {
            CompanyId = CurrentCompanyId,
            ClassificationCode = payload.ClassificationCode,
            Description = payload.Description,
            MovementType = movType,
            DriverPayRateMultiplier = payload.DriverPayRateMultiplier,
            FuelAllowanceFactor = payload.FuelAllowanceFactor,
            RequiresAuthorizedSecurityEscort = payload.RequiresAuthorizedSecurityEscort,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.SegmentMovementClassifications.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<SegmentMovementClassificationDto>.Success(new SegmentMovementClassificationDto(
            entity.Id,
            entity.CompanyId,
            entity.ClassificationCode,
            entity.Description,
            entity.MovementType.ToString(),
            entity.DriverPayRateMultiplier,
            entity.FuelAllowanceFactor,
            entity.RequiresAuthorizedSecurityEscort,
            entity.IsActive,
            entity.CreatedAtUtc
        ));
    }

    public async Task<IReadOnlyList<RouteTrajectoryGeometryDto>> GetTrajectoriesAsync(int? segmentId, CancellationToken ct = default)
    {
        var query = _dbContext.RouteTrajectoryGeometries
            .AsNoTracking()
            .Where(t => !t.IsDeleted);

        if (segmentId.HasValue)
        {
            query = query.Where(t => t.SegmentId == segmentId.Value);
        }

        var list = await query
            .OrderBy(t => t.TrajectoryName)
            .ToListAsync(ct);

        return list.Select(t => new RouteTrajectoryGeometryDto(
            t.Id,
            t.CompanyId,
            t.SegmentId,
            t.TrajectoryName,
            t.RouteType,
            t.OriginLat,
            t.OriginLon,
            t.OriginName,
            t.DestLat,
            t.DestLon,
            t.DestName,
            t.DistanceKm,
            t.DurationFormatted,
            t.EncodedWaypointsJson,
            t.IsActive,
            t.CreatedAtUtc
        )).ToList();
    }

    public async Task<Result<RouteTrajectoryGeometryDto>> CreateTrajectoryAsync(RegisterTrajectoryGeometryPayload payload, CancellationToken ct = default)
    {
        var validation = await _trajectoryValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
            return Result<RouteTrajectoryGeometryDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var segment = await _dbContext.HighwaySegments
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == payload.SegmentId && !s.IsDeleted, ct);
        if (segment == null)
            return Result<RouteTrajectoryGeometryDto>.Failure($"El tramo {payload.SegmentId} no existe.");

        var trajectory = new RouteTrajectoryGeometry
        {
            CompanyId = CurrentCompanyId,
            SegmentId = segment.Id,
            TrajectoryName = payload.TrajectoryName,
            RouteType = payload.RouteType,
            OriginLat = payload.OriginLat,
            OriginLon = payload.OriginLon,
            OriginName = payload.OriginName,
            DestLat = payload.DestLat,
            DestLon = payload.DestLon,
            DestName = payload.DestName,
            DistanceKm = payload.DistanceKm,
            DurationFormatted = payload.DurationFormatted ?? "00:00",
            EncodedWaypointsJson = payload.EncodedWaypointsJson ?? "[]",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.RouteTrajectoryGeometries.Add(trajectory);
        await _dbContext.SaveChangesAsync(ct);

        return Result<RouteTrajectoryGeometryDto>.Success(new RouteTrajectoryGeometryDto(
            trajectory.Id,
            trajectory.CompanyId,
            trajectory.SegmentId,
            trajectory.TrajectoryName,
            trajectory.RouteType,
            trajectory.OriginLat,
            trajectory.OriginLon,
            trajectory.OriginName,
            trajectory.DestLat,
            trajectory.DestLon,
            trajectory.DestName,
            trajectory.DistanceKm,
            trajectory.DurationFormatted,
            trajectory.EncodedWaypointsJson,
            trajectory.IsActive,
            trajectory.CreatedAtUtc
        ));
    }

    public async Task<IReadOnlyList<RouteMapCheckpointDto>> GetCheckpointsAsync(int? segmentId, CancellationToken ct = default)
    {
        var query = _dbContext.RouteMapCheckpoints
            .AsNoTracking()
            .Where(c => !c.IsDeleted);

        if (segmentId.HasValue)
        {
            query = query.Where(c => c.SegmentId == segmentId.Value);
        }

        var list = await query
            .OrderBy(c => c.CheckpointName)
            .ToListAsync(ct);

        return list.Select(c => new RouteMapCheckpointDto(
            c.Id,
            c.CompanyId,
            c.SegmentId,
            c.CheckpointName,
            c.Latitude,
            c.Longitude,
            c.RadiusMeters,
            c.GeofenceCategory,
            c.IsMandatoryReport,
            c.MaxDwellTimeMinutes,
            c.IsActive,
            c.CreatedAtUtc
        )).ToList();
    }

    public async Task<Result<RouteMapCheckpointDto>> CreateCheckpointAsync(CreateRouteCheckpointPayload payload, CancellationToken ct = default)
    {
        var validation = await _checkpointValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
            return Result<RouteMapCheckpointDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var checkpoint = new RouteMapCheckpoint
        {
            CompanyId = CurrentCompanyId,
            SegmentId = payload.SegmentId,
            CheckpointName = payload.CheckpointName,
            Latitude = payload.Latitude,
            Longitude = payload.Longitude,
            RadiusMeters = payload.RadiusMeters,
            GeofenceCategory = payload.GeofenceCategory,
            IsMandatoryReport = payload.IsMandatoryReport,
            MaxDwellTimeMinutes = payload.MaxDwellTimeMinutes,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.RouteMapCheckpoints.Add(checkpoint);
        await _dbContext.SaveChangesAsync(ct);

        return Result<RouteMapCheckpointDto>.Success(new RouteMapCheckpointDto(
            checkpoint.Id,
            checkpoint.CompanyId,
            checkpoint.SegmentId,
            checkpoint.CheckpointName,
            checkpoint.Latitude,
            checkpoint.Longitude,
            checkpoint.RadiusMeters,
            checkpoint.GeofenceCategory,
            checkpoint.IsMandatoryReport,
            checkpoint.MaxDwellTimeMinutes,
            checkpoint.IsActive,
            checkpoint.CreatedAtUtc
        ));
    }

    private static GeographicLocalityDto MapLocalityToDto(GeographicLocality l) => new(
        l.Id,
        l.CompanyId,
        l.LocalityCode,
        l.Name,
        l.State,
        l.Municipality,
        l.PostalCode,
        l.Latitude,
        l.Longitude,
        l.HubType.ToString(),
        l.ContactPhone,
        l.HasOperatingGeofence,
        l.GeofenceRadiusMeters,
        l.IsActive,
        l.CreatedAtUtc
    );
}
