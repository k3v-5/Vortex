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

namespace Vortex.Infrastructure.Services;

public partial class RouteOperationService
{
    public async Task<Result<IReadOnlyList<RouteGeofenceDto>>> GetGeofencesAsync(int routeId, CancellationToken cancellationToken = default)
    {
        try
        {
            var geofences = await _context.RouteGeofences
                .AsNoTracking()
                .Where(g => g.RouteId == routeId)
                .OrderBy(g => g.GeofenceCode)
                .Select(g => new RouteGeofenceDto(
                    g.Id,
                    g.RouteId,
                    g.GeofenceCode,
                    g.Name,
                    g.GeofenceType,
                    g.CenterLatitude,
                    g.CenterLongitude,
                    g.RadiusMeters,
                    g.PolygonCoordinatesGeoJson,
                    g.MaxAllowedDeviationMeters,
                    g.ActionOnDeviation,
                    g.IsActive
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<RouteGeofenceDto>>.Success(geofences);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar geocercas de ruta ID {RouteId}", routeId);
            return Result<IReadOnlyList<RouteGeofenceDto>>.Failure($"Error al consultar geocercas: {ex.Message}");
        }
    }

    public async Task<Result<RouteGeofenceDto>> CreateGeofenceAsync(CreateRouteGeofenceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _createGeofenceValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<RouteGeofenceDto>.Failure($"Validación fallida: {errors}");
            }

            var routeExists = await _context.OperationalRoutes
                .AnyAsync(r => r.Id == request.RouteId, cancellationToken);

            if (!routeExists)
            {
                return Result<RouteGeofenceDto>.Failure($"Ruta operativa con ID {request.RouteId} no encontrada.");
            }

            var entity = new RouteGeofence
            {
                RouteId = request.RouteId,
                GeofenceCode = request.GeofenceCode,
                Name = request.Name,
                GeofenceType = request.GeofenceType,
                CenterLatitude = request.CenterLatitude,
                CenterLongitude = request.CenterLongitude,
                RadiusMeters = request.RadiusMeters,
                PolygonCoordinatesGeoJson = request.PolygonCoordinatesGeoJson,
                MaxAllowedDeviationMeters = request.MaxAllowedDeviationMeters,
                ActionOnDeviation = request.ActionOnDeviation,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "OPERATOR"
            };

            _context.RouteGeofences.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new RouteGeofenceDto(
                entity.Id,
                entity.RouteId,
                entity.GeofenceCode,
                entity.Name,
                entity.GeofenceType,
                entity.CenterLatitude,
                entity.CenterLongitude,
                entity.RadiusMeters,
                entity.PolygonCoordinatesGeoJson,
                entity.MaxAllowedDeviationMeters,
                entity.ActionOnDeviation,
                entity.IsActive
            );

            return Result<RouteGeofenceDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear geocerca");
            return Result<RouteGeofenceDto>.Failure($"Error al crear geocerca: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteGeofenceAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var gf = await _context.RouteGeofences.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
            if (gf == null)
            {
                return Result<bool>.Failure($"Geocerca ID {id} no encontrada.");
            }

            gf.IsDeleted = true;
            gf.DeletedAtUtc = DateTime.UtcNow;
            gf.DeletedBy = "OPERATOR";

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar geocerca ID {Id}", id);
            return Result<bool>.Failure($"Error al eliminar geocerca: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<RouteTransitTimeMatrixDto>>> GetTransitTimeMatricesAsync(int routeId, CancellationToken cancellationToken = default)
    {
        try
        {
            var matrices = await _context.RouteTransitTimeMatrices
                .AsNoTracking()
                .Where(m => m.RouteId == routeId)
                .OrderBy(m => m.VehicleConfigurationType)
                .Select(m => new RouteTransitTimeMatrixDto(
                    m.Id,
                    m.RouteId,
                    m.VehicleConfigurationType,
                    m.CargoType,
                    m.MinTransitHours,
                    m.MaxTransitHours,
                    m.MaxSpeedHighwayKmH,
                    m.MaxSpeedUrbanKmH,
                    m.MaxContinuousDrivingHours,
                    m.MandatoryRestMinutes,
                    m.NightDrivingAllowed,
                    m.RestrictedHoursStart,
                    m.RestrictedHoursEnd,
                    m.IsActive
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<RouteTransitTimeMatrixDto>>.Success(matrices);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar matrices de tiempo de ruta ID {RouteId}", routeId);
            return Result<IReadOnlyList<RouteTransitTimeMatrixDto>>.Failure($"Error al consultar tiempos de tránsito: {ex.Message}");
        }
    }

    public async Task<Result<RouteTransitTimeMatrixDto>> CreateTransitTimeMatrixAsync(CreateRouteTransitTimeMatrixRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _createTransitTimeValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<RouteTransitTimeMatrixDto>.Failure($"Validación fallida: {errors}");
            }

            var route = await _context.OperationalRoutes
                .FirstOrDefaultAsync(r => r.Id == request.RouteId, cancellationToken);

            if (route == null)
            {
                return Result<RouteTransitTimeMatrixDto>.Failure($"Ruta operativa con ID {request.RouteId} no encontrada.");
            }

            var entity = new RouteTransitTimeMatrix
            {
                RouteId = request.RouteId,
                VehicleConfigurationType = request.VehicleConfigurationType,
                CargoType = request.CargoType,
                MinTransitHours = request.MinTransitHours,
                MaxTransitHours = request.MaxTransitHours,
                MaxSpeedHighwayKmH = request.MaxSpeedHighwayKmH,
                MaxSpeedUrbanKmH = request.MaxSpeedUrbanKmH,
                MaxContinuousDrivingHours = request.MaxContinuousDrivingHours,
                MandatoryRestMinutes = request.MandatoryRestMinutes,
                NightDrivingAllowed = request.NightDrivingAllowed,
                RestrictedHoursStart = request.RestrictedHoursStart ?? "22:00",
                RestrictedHoursEnd = request.RestrictedHoursEnd ?? "05:00",
                IsActive = true,
                CompanyId = route.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "OPERATOR"
            };

            _context.RouteTransitTimeMatrices.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new RouteTransitTimeMatrixDto(
                entity.Id,
                entity.RouteId,
                entity.VehicleConfigurationType,
                entity.CargoType,
                entity.MinTransitHours,
                entity.MaxTransitHours,
                entity.MaxSpeedHighwayKmH,
                entity.MaxSpeedUrbanKmH,
                entity.MaxContinuousDrivingHours,
                entity.MandatoryRestMinutes,
                entity.NightDrivingAllowed,
                entity.RestrictedHoursStart,
                entity.RestrictedHoursEnd,
                entity.IsActive
            );

            return Result<RouteTransitTimeMatrixDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar matriz de tiempos");
            return Result<RouteTransitTimeMatrixDto>.Failure($"Error al registrar matriz de tiempos: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<RouteSafetyRestrictionDto>>> GetSafetyRestrictionsAsync(int routeId, CancellationToken cancellationToken = default)
    {
        try
        {
            var restrictions = await _context.RouteSafetyRestrictions
                .AsNoTracking()
                .Where(r => r.RouteId == routeId)
                .OrderBy(r => r.RestrictionType)
                .Select(r => new RouteSafetyRestrictionDto(
                    r.Id,
                    r.RouteId,
                    r.RestrictionCode,
                    r.RestrictionType,
                    r.SeverityLevel,
                    r.Description,
                    r.RequiresSecurityEscort,
                    r.RequiresArmedConvoy,
                    r.ValidFromUtc,
                    r.ValidToUtc,
                    r.IsActive
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<RouteSafetyRestrictionDto>>.Success(restrictions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar restricciones de ruta ID {RouteId}", routeId);
            return Result<IReadOnlyList<RouteSafetyRestrictionDto>>.Failure($"Error al consultar restricciones: {ex.Message}");
        }
    }

    public async Task<Result<RouteSafetyRestrictionDto>> CreateSafetyRestrictionAsync(CreateRouteSafetyRestrictionRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _createRestrictionValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<RouteSafetyRestrictionDto>.Failure($"Validación fallida: {errors}");
            }

            var routeExists = await _context.OperationalRoutes
                .AnyAsync(r => r.Id == request.RouteId, cancellationToken);

            if (!routeExists)
            {
                return Result<RouteSafetyRestrictionDto>.Failure($"Ruta operativa con ID {request.RouteId} no encontrada.");
            }

            var entity = new RouteSafetyRestriction
            {
                RouteId = request.RouteId,
                RestrictionCode = request.RestrictionCode,
                RestrictionType = request.RestrictionType,
                SeverityLevel = request.SeverityLevel,
                Description = request.Description,
                RequiresSecurityEscort = request.RequiresSecurityEscort,
                RequiresArmedConvoy = request.RequiresArmedConvoy,
                ValidFromUtc = request.ValidFromUtc ?? DateTime.UtcNow,
                ValidToUtc = request.ValidToUtc,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "OPERATOR"
            };

            _context.RouteSafetyRestrictions.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new RouteSafetyRestrictionDto(
                entity.Id,
                entity.RouteId,
                entity.RestrictionCode,
                entity.RestrictionType,
                entity.SeverityLevel,
                entity.Description,
                entity.RequiresSecurityEscort,
                entity.RequiresArmedConvoy,
                entity.ValidFromUtc,
                entity.ValidToUtc,
                entity.IsActive
            );

            return Result<RouteSafetyRestrictionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar restricción de seguridad");
            return Result<RouteSafetyRestrictionDto>.Failure($"Error al agregar restricción: {ex.Message}");
        }
    }
}
