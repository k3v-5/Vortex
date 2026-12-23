using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeographicTerritory.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class GeographicTerritoryService
{
    public async Task<Result<IReadOnlyList<GeographicCoordinatesDto>>> GetCoordinatesAsync(int companyId, string? entityType = null, string? filter = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.GeographicCoordinates
            .AsNoTracking()
            .Where(g => g.CompanyId == companyId && !g.IsDeleted);

        if (!string.IsNullOrWhiteSpace(entityType))
            query = query.Where(g => g.EntityType == entityType.Trim().ToUpper());

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(g => g.EntityReference.ToLower().Contains(term) || (g.ReverseGeocodeAddress != null && g.ReverseGeocodeAddress.ToLower().Contains(term)));
        }

        var items = await query
            .OrderByDescending(g => g.CreatedAtUtc)
            .Select(g => new GeographicCoordinatesDto(
                g.Id,
                g.CompanyId,
                g.EntityType,
                g.EntityReference,
                g.Latitude,
                g.Longitude,
                g.AltitudeMeters,
                g.GeocodingSource,
                g.ReverseGeocodeAddress,
                g.AccuracyRadiusMeters,
                g.IsVerified,
                g.VerifiedAtUtc,
                g.VerifiedBy,
                g.IsActive,
                g.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<GeographicCoordinatesDto>>.Success(items);
    }

    public async Task<Result<GeographicCoordinatesDto>> CreateCoordinatesAsync(int companyId, RegisterCoordinatesRequest request, CancellationToken ct = default)
    {
        var coord = new GeographicCoordinatesRecord
        {
            CompanyId = companyId,
            EntityType = request.EntityType.Trim().ToUpper(),
            EntityReference = request.EntityReference.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            AltitudeMeters = request.AltitudeMeters,
            GeocodingSource = request.GeocodingSource.Trim().ToUpper(),
            ReverseGeocodeAddress = request.ReverseGeocodeAddress?.Trim(),
            AccuracyRadiusMeters = request.AccuracyRadiusMeters,
            IsVerified = true,
            VerifiedAtUtc = DateTime.UtcNow,
            VerifiedBy = "SYSTEM_VALIDATOR",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.GeographicCoordinates.Add(coord);
        await _dbContext.SaveChangesAsync(ct);

        return Result<GeographicCoordinatesDto>.Success(new GeographicCoordinatesDto(
            coord.Id,
            coord.CompanyId,
            coord.EntityType,
            coord.EntityReference,
            coord.Latitude,
            coord.Longitude,
            coord.AltitudeMeters,
            coord.GeocodingSource,
            coord.ReverseGeocodeAddress,
            coord.AccuracyRadiusMeters,
            coord.IsVerified,
            coord.VerifiedAtUtc,
            coord.VerifiedBy,
            coord.IsActive,
            coord.CreatedAtUtc));
    }

    public async Task<Result<IReadOnlyList<LogisticsCorridorDto>>> GetCorridorsAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.LogisticsCorridors
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(c => c.Code.ToLower().Contains(term) || c.Name.ToLower().Contains(term) || c.OriginHub.ToLower().Contains(term) || c.DestinationHub.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(c => c.Code)
            .Select(c => new LogisticsCorridorDto(
                c.Id,
                c.CompanyId,
                c.Code,
                c.Name,
                c.OriginHub,
                c.DestinationHub,
                c.HighwayClassification,
                c.DistanceKm,
                c.EstimatedTollCostMxn,
                c.MaxSpeedKmh,
                c.IsHazmatPermitted,
                c.AllowsDoubleArticulatedFull,
                c.RequiresExecutiveSwitchApproval,
                c.IsActive,
                c.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LogisticsCorridorDto>>.Success(items);
    }

    public async Task<Result<LogisticsCorridorDto>> CreateCorridorAsync(int companyId, CreateLogisticsCorridorRequest request, CancellationToken ct = default)
    {
        var codeUpper = request.Code.Trim().ToUpper();
        var exists = await _dbContext.LogisticsCorridors.AnyAsync(c => c.CompanyId == companyId && c.Code == codeUpper && !c.IsDeleted, ct);
        if (exists)
            return Result<LogisticsCorridorDto>.Failure($"Ya existe un corredor logístico con la clave '{codeUpper}'.", "DUPLICATE_CORRIDOR");

        var corridor = new LogisticsCorridorRecord
        {
            CompanyId = companyId,
            Code = codeUpper,
            Name = request.Name.Trim(),
            OriginHub = request.OriginHub.Trim(),
            DestinationHub = request.DestinationHub.Trim(),
            HighwayClassification = request.HighwayClassification.Trim().ToUpper(),
            DistanceKm = request.DistanceKm,
            EstimatedTollCostMxn = request.EstimatedTollCostMxn,
            MaxSpeedKmh = request.MaxSpeedKmh,
            IsHazmatPermitted = request.IsHazmatPermitted,
            AllowsDoubleArticulatedFull = request.AllowsDoubleArticulatedFull,
            RequiresExecutiveSwitchApproval = request.RequiresExecutiveSwitchApproval,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.LogisticsCorridors.Add(corridor);
        await _dbContext.SaveChangesAsync(ct);

        return Result<LogisticsCorridorDto>.Success(new LogisticsCorridorDto(
            corridor.Id,
            corridor.CompanyId,
            corridor.Code,
            corridor.Name,
            corridor.OriginHub,
            corridor.DestinationHub,
            corridor.HighwayClassification,
            corridor.DistanceKm,
            corridor.EstimatedTollCostMxn,
            corridor.MaxSpeedKmh,
            corridor.IsHazmatPermitted,
            corridor.AllowsDoubleArticulatedFull,
            corridor.RequiresExecutiveSwitchApproval,
            corridor.IsActive,
            corridor.CreatedAtUtc));
    }

    public async Task<Result<LogisticsCorridorDto>> SwitchCorridorAsync(int companyId, SwitchCorridorRequest request, CancellationToken ct = default)
    {
        var corridor = await _dbContext.LogisticsCorridors
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.CorridorId && !c.IsDeleted, ct);

        if (corridor == null)
            return Result<LogisticsCorridorDto>.Failure("Corredor logístico no encontrado.", "NOT_FOUND");

        var policy = _tenantPolicyProvider.GetPolicy<IGeographicTerritorialPolicy>(companyId);

        if (policy.RequireExecutiveApprovalForCorridorSwitch(companyId) && string.IsNullOrWhiteSpace(request.SupervisorAuthorizationNotes))
        {
            return Result<LogisticsCorridorDto>.Failure("La política especializada Seguridad exige notas y autorización ejecutiva para cambio de corredor.", "AUTHORIZATION_REQUIRED");
        }

        corridor.UpdatedAtUtc = DateTime.UtcNow;
        corridor.UpdatedBy = "API_USER_SWITCH";
        await _dbContext.SaveChangesAsync(ct);

        return Result<LogisticsCorridorDto>.Success(new LogisticsCorridorDto(
            corridor.Id,
            corridor.CompanyId,
            corridor.Code,
            corridor.Name,
            corridor.OriginHub,
            corridor.DestinationHub,
            corridor.HighwayClassification,
            corridor.DistanceKm,
            corridor.EstimatedTollCostMxn,
            corridor.MaxSpeedKmh,
            corridor.IsHazmatPermitted,
            corridor.AllowsDoubleArticulatedFull,
            corridor.RequiresExecutiveSwitchApproval,
            corridor.IsActive,
            corridor.CreatedAtUtc));
    }
}
