using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Application.Features.RouteHighway.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class RouteHighwayService : IRouteHighwayService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateOrUpdateHighwaySegmentPayload> _segmentValidator;
    private readonly IValidator<CreateOrUpdateGeographicLocalityPayload> _localityValidator;
    private readonly IValidator<RegisterMovementClassificationPayload> _classificationValidator;
    private readonly IValidator<RegisterTrajectoryGeometryPayload> _trajectoryValidator;
    private readonly IValidator<CreateRouteCheckpointPayload> _checkpointValidator;
    private readonly ILogger<RouteHighwayService> _logger;

    public RouteHighwayService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateOrUpdateHighwaySegmentPayload> segmentValidator,
        IValidator<CreateOrUpdateGeographicLocalityPayload> localityValidator,
        IValidator<RegisterMovementClassificationPayload> classificationValidator,
        IValidator<RegisterTrajectoryGeometryPayload> trajectoryValidator,
        IValidator<CreateRouteCheckpointPayload> checkpointValidator,
        ILogger<RouteHighwayService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _segmentValidator = segmentValidator;
        _localityValidator = localityValidator;
        _classificationValidator = classificationValidator;
        _trajectoryValidator = trajectoryValidator;
        _checkpointValidator = checkpointValidator;
        _logger = logger;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
    private IHighwaySegmentPolicy Policy => _policyProvider.GetPolicy<IHighwaySegmentPolicy>(CurrentCompanyId);

    public async Task<IReadOnlyList<HighwaySegmentDto>> GetSegmentsAsync(bool? isCritical, CancellationToken ct = default)
    {
        var query = _dbContext.HighwaySegments
            .AsNoTracking()
            .Where(s => !s.IsDeleted);

        if (isCritical.HasValue)
        {
            query = query.Where(s => s.IsCriticalRoute == isCritical.Value);
        }

        var list = await query
            .OrderBy(s => s.SegmentCode)
            .ToListAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<Result<HighwaySegmentDto>> GetSegmentByIdAsync(int id, CancellationToken ct = default)
    {
        var segment = await _dbContext.HighwaySegments
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);

        if (segment == null)
            return Result<HighwaySegmentDto>.Failure($"El tramo carretero con ID {id} no fue encontrado.");

        return Result<HighwaySegmentDto>.Success(MapToDto(segment));
    }

    public async Task<Result<HighwaySegmentDto>> CreateOrUpdateSegmentAsync(int? id, CreateOrUpdateHighwaySegmentPayload payload, CancellationToken ct = default)
    {
        var validation = await _segmentValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
            return Result<HighwaySegmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var origin = await _dbContext.GeographicLocalities
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == payload.OriginLocalityId && !l.IsDeleted, ct);
        if (origin == null)
            return Result<HighwaySegmentDto>.Failure($"La localidad de origen con ID {payload.OriginLocalityId} no existe.");

        var dest = await _dbContext.GeographicLocalities
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == payload.DestinationLocalityId && !l.IsDeleted, ct);
        if (dest == null)
            return Result<HighwaySegmentDto>.Failure($"La localidad de destino con ID {payload.DestinationLocalityId} no existe.");

        HighwaySegment segment;
        if (id.HasValue && id.Value > 0)
        {
            segment = await _dbContext.HighwaySegments
                .FirstOrDefaultAsync(s => s.Id == id.Value && !s.IsDeleted, ct)
                ?? throw new InvalidOperationException($"Tramo {id.Value} no encontrado.");
        }
        else
        {
            var exists = await _dbContext.HighwaySegments
                .AnyAsync(s => s.SegmentCode == payload.SegmentCode && !s.IsDeleted, ct);
            if (exists)
                return Result<HighwaySegmentDto>.Failure($"Ya existe un tramo registrado con el código '{payload.SegmentCode}'.");

            segment = new HighwaySegment
            {
                CompanyId = CurrentCompanyId,
                SegmentCode = payload.SegmentCode,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _dbContext.HighwaySegments.Add(segment);
        }

        segment.SegmentName = payload.SegmentName;
        segment.OriginLocalityId = origin.Id;
        segment.OriginLocalityName = $"{origin.Name}, {origin.State}";
        segment.DestinationLocalityId = dest.Id;
        segment.DestinationLocalityName = $"{dest.Name}, {dest.State}";
        segment.DistanceKm = payload.DistanceKm;
        segment.DistanceMiles = payload.DistanceMiles ?? Math.Round(payload.DistanceKm * 0.621371m, 2);
        segment.StandardTransitHours = payload.StandardTransitHours;
        segment.FullTransitHours = payload.FullTransitHours ?? Math.Round(payload.StandardTransitHours * 1.25m, 2);
        segment.FuelEfficiencySingle = payload.FuelEfficiencySingle ?? 2.80m;
        segment.FuelEfficiencyFull = payload.FuelEfficiencyFull ?? 2.10m;
        segment.IsCriticalRoute = payload.IsCriticalRoute;
        segment.IsEmptyReturn = payload.IsEmptyReturn;
        segment.AvoidTollBooths = payload.AvoidTollBooths;
        segment.SctHighwayConfiguration = payload.SctHighwayConfiguration;
        segment.IsHazmatCertified = payload.IsHazmatCertified;
        segment.EncodedPolyline = payload.EncodedPolyline ?? string.Empty;
        segment.HighwayGroup = payload.HighwayGroup ?? "CORREDOR_GENERAL";
        segment.TollBoothSummary = payload.TollBoothSummary ?? string.Empty;
        segment.EstimatedTollCostMxn = payload.EstimatedTollCostMxn ?? 0m;
        segment.Notes = payload.Notes ?? string.Empty;
        segment.UpdatedAtUtc = DateTime.UtcNow;
        segment.UpdatedBy = "SYSTEM";

        var policyCheck = Policy.ValidateCriticalSegment(segment);
        if (!policyCheck.IsAllowed)
            return Result<HighwaySegmentDto>.Failure(policyCheck.Reason ?? "Tramo no autorizado por política corporativa.");

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Tramo carretero {Code} guardado exitosamente para empresa {CompanyId}", segment.SegmentCode, CurrentCompanyId);

        return Result<HighwaySegmentDto>.Success(MapToDto(segment));
    }

    public async Task<RoutePlanningSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var segmentsCount = await _dbContext.HighwaySegments.CountAsync(s => !s.IsDeleted, ct);
        var localitiesCount = await _dbContext.GeographicLocalities.CountAsync(l => !l.IsDeleted, ct);
        var criticalRoutesCount = await _dbContext.HighwaySegments.CountAsync(s => s.IsCriticalRoute && !s.IsDeleted, ct);
        var hazmatCount = await _dbContext.HighwaySegments.CountAsync(s => s.IsHazmatCertified && !s.IsDeleted, ct);
        var trajectoriesCount = await _dbContext.RouteTrajectoryGeometries.CountAsync(t => !t.IsDeleted, ct);
        var checkpointsCount = await _dbContext.RouteMapCheckpoints.CountAsync(c => !c.IsDeleted, ct);

        decimal avgDistance = 0m;
        if (segmentsCount > 0)
        {
            avgDistance = await _dbContext.HighwaySegments
                .Where(s => !s.IsDeleted)
                .AverageAsync(s => s.DistanceKm, ct);
        }

        return new RoutePlanningSummaryDto(
            segmentsCount,
            localitiesCount,
            criticalRoutesCount,
            Math.Round(avgDistance, 1),
            hazmatCount,
            trajectoriesCount,
            checkpointsCount,
            2.75m 
        );
    }

    private static HighwaySegmentDto MapToDto(HighwaySegment s) => new(
        s.Id,
        s.CompanyId,
        s.SegmentCode,
        s.SegmentName,
        s.OriginLocalityId,
        s.OriginLocalityName,
        s.DestinationLocalityId,
        s.DestinationLocalityName,
        s.DistanceKm,
        s.DistanceMiles,
        s.StandardTransitHours,
        s.FullTransitHours,
        s.FuelEfficiencySingle,
        s.FuelEfficiencyFull,
        s.IsCriticalRoute,
        s.IsEmptyReturn,
        s.AvoidTollBooths,
        s.SctHighwayConfiguration,
        s.IsHazmatCertified,
        s.EncodedPolyline,
        s.HighwayGroup,
        s.TollBoothSummary,
        s.EstimatedTollCostMxn,
        s.Status.ToString(),
        s.Notes,
        s.CreatedAtUtc
    );
}
