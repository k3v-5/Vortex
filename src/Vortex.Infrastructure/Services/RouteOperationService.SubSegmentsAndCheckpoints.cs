using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class RouteOperationService
{
    public async Task<Result<IReadOnlyList<RouteSubSegmentDto>>> GetSubSegmentsAsync(int routeId, CancellationToken cancellationToken = default)
    {
        try
        {
            var segments = await _context.RouteSubSegments
                .AsNoTracking()
                .Where(s => s.RouteId == routeId)
                .OrderBy(s => s.SequenceOrder)
                .Select(s => new RouteSubSegmentDto(
                    s.Id,
                    s.RouteId,
                    s.SequenceOrder,
                    s.SegmentCode,
                    s.OriginPointName,
                    s.DestinationPointName,
                    s.DistanceKm,
                    s.EstimatedDurationMinutes,
                    s.RoadType,
                    s.HasTollPlaza,
                    s.TollCost,
                    s.HighwayName,
                    s.ConcessionaireName,
                    s.MaxAllowedSpeedKmH
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<RouteSubSegmentDto>>.Success(segments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar sub-tramos de ruta ID {RouteId}", routeId);
            return Result<IReadOnlyList<RouteSubSegmentDto>>.Failure($"Error al listar sub-tramos: {ex.Message}");
        }
    }

    public async Task<Result<RouteSubSegmentDto>> CreateSubSegmentAsync(CreateRouteSubSegmentRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _createSubSegmentValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<RouteSubSegmentDto>.Failure($"Validación fallida: {errors}");
            }

            var routeExists = await _context.OperationalRoutes
                .AnyAsync(r => r.Id == request.RouteId, cancellationToken);

            if (!routeExists)
            {
                return Result<RouteSubSegmentDto>.Failure($"Ruta operativa con ID {request.RouteId} no encontrada.");
            }

            var entity = new RouteSubSegment
            {
                RouteId = request.RouteId,
                SequenceOrder = request.SequenceOrder,
                SegmentCode = request.SegmentCode,
                OriginPointName = request.OriginPointName,
                DestinationPointName = request.DestinationPointName,
                DistanceKm = request.DistanceKm,
                EstimatedDurationMinutes = request.EstimatedDurationMinutes,
                RoadType = request.RoadType,
                HasTollPlaza = request.HasTollPlaza,
                TollCost = request.TollCost,
                HighwayName = request.HighwayName,
                ConcessionaireName = request.ConcessionaireName,
                MaxAllowedSpeedKmH = request.MaxAllowedSpeedKmH,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "OPERATOR"
            };

            _context.RouteSubSegments.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new RouteSubSegmentDto(
                entity.Id,
                entity.RouteId,
                entity.SequenceOrder,
                entity.SegmentCode,
                entity.OriginPointName,
                entity.DestinationPointName,
                entity.DistanceKm,
                entity.EstimatedDurationMinutes,
                entity.RoadType,
                entity.HasTollPlaza,
                entity.TollCost,
                entity.HighwayName,
                entity.ConcessionaireName,
                entity.MaxAllowedSpeedKmH
            );

            return Result<RouteSubSegmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar sub-tramo a la ruta ID {RouteId}", request.RouteId);
            return Result<RouteSubSegmentDto>.Failure($"Error al agregar sub-tramo: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteSubSegmentAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var segment = await _context.RouteSubSegments.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
            if (segment == null)
            {
                return Result<bool>.Failure($"Sub-tramo con ID {id} no encontrado.");
            }

            segment.IsDeleted = true;
            segment.DeletedAtUtc = DateTime.UtcNow;
            segment.DeletedBy = "OPERATOR";

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar sub-tramo ID {Id}", id);
            return Result<bool>.Failure($"Error al eliminar sub-tramo: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<RouteCheckpointDto>>> GetCheckpointsAsync(int routeId, CancellationToken cancellationToken = default)
    {
        try
        {
            var checkpoints = await _context.RouteCheckpoints
                .AsNoTracking()
                .Where(c => c.RouteId == routeId)
                .OrderBy(c => c.SequenceOrder)
                .Select(c => new RouteCheckpointDto(
                    c.Id,
                    c.RouteId,
                    c.CheckpointCode,
                    c.Name,
                    c.CheckpointType,
                    c.Latitude,
                    c.Longitude,
                    c.SequenceOrder,
                    c.IsMandatoryStop,
                    c.MaxAllowedStayMinutes,
                    c.HasArmedSecurityGuard,
                    c.HasCctvSurveillance,
                    c.HasFuelStation,
                    c.HasSafeParking,
                    c.TagIaveIdentifier
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<RouteCheckpointDto>>.Success(checkpoints);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar checkpoints de ruta ID {RouteId}", routeId);
            return Result<IReadOnlyList<RouteCheckpointDto>>.Failure($"Error al consultar checkpoints: {ex.Message}");
        }
    }

    public async Task<Result<RouteCheckpointDto>> CreateCheckpointAsync(CreateRouteCheckpointRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _createCheckpointValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<RouteCheckpointDto>.Failure($"Validación fallida: {errors}");
            }

            var route = await _context.OperationalRoutes
                .FirstOrDefaultAsync(r => r.Id == request.RouteId, cancellationToken);

            if (route == null)
            {
                return Result<RouteCheckpointDto>.Failure($"Ruta operativa con ID {request.RouteId} no encontrada.");
            }

            var entity = new RouteCheckpoint
            {
                RouteId = request.RouteId,
                CheckpointCode = request.CheckpointCode.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                CheckpointType = request.CheckpointType,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                SequenceOrder = request.SequenceOrder,
                IsMandatoryStop = request.IsMandatoryStop,
                MaxAllowedStayMinutes = request.MaxAllowedStayMinutes,
                HasArmedSecurityGuard = request.HasArmedSecurityGuard,
                HasCctvSurveillance = request.HasCctvSurveillance,
                HasFuelStation = request.HasFuelStation,
                HasSafeParking = request.HasSafeParking,
                TagIaveIdentifier = request.TagIaveIdentifier.Trim(),
                CompanyId = route.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "OPERATOR"
            };

            var policy = _policyProvider.GetPolicy<IRouteOperationPolicy>(route.CompanyId);
            var restStopCheck = policy.IsRestStopAuthorized(entity);
            if (!restStopCheck.IsValid)
            {
                return Result<RouteCheckpointDto>.Failure($"Certificación de Paradero ({policy.PolicyName}): {restStopCheck.Message}");
            }

            _context.RouteCheckpoints.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new RouteCheckpointDto(
                entity.Id,
                entity.RouteId,
                entity.CheckpointCode,
                entity.Name,
                entity.CheckpointType,
                entity.Latitude,
                entity.Longitude,
                entity.SequenceOrder,
                entity.IsMandatoryStop,
                entity.MaxAllowedStayMinutes,
                entity.HasArmedSecurityGuard,
                entity.HasCctvSurveillance,
                entity.HasFuelStation,
                entity.HasSafeParking,
                entity.TagIaveIdentifier
            );

            return Result<RouteCheckpointDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar checkpoint");
            return Result<RouteCheckpointDto>.Failure($"Error al agregar checkpoint: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteCheckpointAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var cp = await _context.RouteCheckpoints.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (cp == null)
            {
                return Result<bool>.Failure($"Punto de control ID {id} no encontrado.");
            }

            cp.IsDeleted = true;
            cp.DeletedAtUtc = DateTime.UtcNow;
            cp.DeletedBy = "OPERATOR";

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar checkpoint ID {Id}", id);
            return Result<bool>.Failure($"Error al eliminar checkpoint: {ex.Message}");
        }
    }
}
