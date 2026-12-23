using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class RoutePlanningService
{
    public async Task<Result<RouteOperationalParameterDto>> GetRouteParametersAsync(int masterRouteId, CancellationToken ct = default)
    {
        try
        {
            var param = await _context.RouteOperationalParameters
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.MasterRouteId == masterRouteId, ct);

            if (param == null)
            {
                return Result<RouteOperationalParameterDto>.Success(new RouteOperationalParameterDto(
                    0,
                    CurrentCompanyId,
                    masterRouteId,
                    "Seguridad",
                    "Tractocamión",
                    false,
                    5,
                    300,
                    true,
                    2
                ));
            }

            return Result<RouteOperationalParameterDto>.Success(new RouteOperationalParameterDto(
                param.Id,
                param.CompanyId,
                param.MasterRouteId,
                param.ParameterType,
                param.VehicleAssetType,
                param.IsHazardousMaterialAllowed,
                param.MaxAllowedStops,
                param.GpsGeofenceRadiusMeters,
                param.AllowNightDriving,
                param.MandatoryCheckpointsCount
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar parámetros de ruta {RouteId}.", masterRouteId);
            return Result<RouteOperationalParameterDto>.Failure("Error al consultar parámetros: " + ex.Message);
        }
    }

    public async Task<Result<RouteOperationalParameterDto>> UpdateRouteParametersAsync(SaveRouteOperationalParametersCommand command, CancellationToken ct = default)
    {
        try
        {
            var param = await _context.RouteOperationalParameters
                .FirstOrDefaultAsync(p => p.MasterRouteId == command.MasterRouteId, ct);

            if (param == null)
            {
                param = new RouteOperationalParameter
                {
                    CompanyId = CurrentCompanyId,
                    MasterRouteId = command.MasterRouteId,
                    ParameterType = command.ParameterType,
                    VehicleAssetType = command.VehicleAssetType,
                    IsHazardousMaterialAllowed = command.IsHazardousMaterialAllowed,
                    MaxAllowedStops = command.MaxAllowedStops,
                    GpsGeofenceRadiusMeters = command.GpsGeofenceRadiusMeters,
                    AllowNightDriving = command.AllowNightDriving,
                    MandatoryCheckpointsCount = command.MandatoryCheckpointsCount,
                    CreatedBy = "System",
                    CreatedAtUtc = DateTime.UtcNow
                };
                _context.RouteOperationalParameters.Add(param);
            }
            else
            {
                param.ParameterType = command.ParameterType;
                param.VehicleAssetType = command.VehicleAssetType;
                param.IsHazardousMaterialAllowed = command.IsHazardousMaterialAllowed;
                param.MaxAllowedStops = command.MaxAllowedStops;
                param.GpsGeofenceRadiusMeters = command.GpsGeofenceRadiusMeters;
                param.AllowNightDriving = command.AllowNightDriving;
                param.MandatoryCheckpointsCount = command.MandatoryCheckpointsCount;
                param.UpdatedAtUtc = DateTime.UtcNow;
                param.UpdatedBy = "System";
            }

            await _context.SaveChangesAsync(ct);

            return Result<RouteOperationalParameterDto>.Success(new RouteOperationalParameterDto(
                param.Id,
                param.CompanyId,
                param.MasterRouteId,
                param.ParameterType,
                param.VehicleAssetType,
                param.IsHazardousMaterialAllowed,
                param.MaxAllowedStops,
                param.GpsGeofenceRadiusMeters,
                param.AllowNightDriving,
                param.MandatoryCheckpointsCount
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar parámetros de ruta {RouteId}.", command.MasterRouteId);
            return Result<RouteOperationalParameterDto>.Failure("Error al guardar parámetros: " + ex.Message);
        }
    }

    public async Task<Result<List<RouteLegExecutionLogDto>>> GetLegExecutionLogsAsync(int? tripAssignmentId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.RouteLegExecutionLogs.AsNoTracking();
            if (tripAssignmentId.HasValue && tripAssignmentId.Value > 0)
            {
                query = query.Where(l => l.TripAssignmentId == tripAssignmentId.Value);
            }

            var logs = await query.OrderByDescending(l => l.ActualStartTimeUtc).ToListAsync(ct);
            var legIds = logs.Select(l => l.RouteLegId).Distinct().ToList();
            var legs = await _context.RouteLegs
                .AsNoTracking()
                .Where(l => legIds.Contains(l.Id))
                .ToDictionaryAsync(l => l.Id, ct);

            var dtos = logs.Select(l => new RouteLegExecutionLogDto(
                l.Id,
                l.CompanyId,
                l.TripAssignmentId,
                l.TripFolio,
                l.RouteLegId,
                legs.TryGetValue(l.RouteLegId, out var leg) ? leg.LegName : string.Empty,
                l.ActualStartTimeUtc,
                l.ActualEndTimeUtc,
                l.RecordedDistanceKm,
                l.FuelConsumedLiters,
                l.CalculatedEfficiencyKmpl,
                l.DriverId,
                l.DriverName,
                l.VehicleEconomicNumber,
                l.ExecutionStatus,
                l.DeviationReason,
                l.LogSignatureSha256
            )).ToList();

            return Result<List<RouteLegExecutionLogDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar bitácora de ejecución de tramos.");
            return Result<List<RouteLegExecutionLogDto>>.Failure("Error al consultar bitácora de tramos: " + ex.Message);
        }
    }

    public async Task<Result<RouteLegExecutionLogDto>> CreateLegExecutionAsync(RecordRouteLegExecutionCommand command, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IRoutePlanningPolicy>(CurrentCompanyId);

            var leg = await _context.RouteLegs
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == command.RouteLegId, ct);

            if (leg == null)
            {
                return Result<RouteLegExecutionLogDto>.Failure($"No se encontró el tramo con ID {command.RouteLegId}.");
            }

            if (!policy.CanExecuteRouteAtTime(leg.IsCriticalLeg, command.ActualStartTimeUtc))
            {
                return Result<RouteLegExecutionLogDto>.Failure("[POLÍTICA Seguridad] Conducción nocturna prohibida (22:00 a 05:00 UTC) en tramos clasificados como ruta crítica.");
            }

            var efficiency = command.FuelConsumedLiters > 0
                ? Math.Round(command.RecordedDistanceKm / command.FuelConsumedLiters, 2)
                : 0m;

            var executionStatus = command.ExecutionStatus;

            if (!policy.IsDistanceDeviationAcceptable(leg.DistanceKm, command.RecordedDistanceKm))
            {
                executionStatus = RouteExecutionStatus.CompletedWithDeviation;
            }

            var entity = new RouteLegExecutionLog
            {
                CompanyId = CurrentCompanyId,
                TripAssignmentId = command.TripAssignmentId,
                TripFolio = command.TripFolio.Trim(),
                RouteLegId = command.RouteLegId,
                ActualStartTimeUtc = command.ActualStartTimeUtc,
                ActualEndTimeUtc = command.ActualEndTimeUtc,
                RecordedDistanceKm = command.RecordedDistanceKm,
                FuelConsumedLiters = command.FuelConsumedLiters,
                CalculatedEfficiencyKmpl = efficiency,
                DriverId = command.DriverId,
                DriverName = command.DriverName.Trim(),
                VehicleEconomicNumber = command.VehicleEconomicNumber.Trim(),
                ExecutionStatus = executionStatus,
                DeviationReason = command.DeviationReason ?? string.Empty,
                CreatedBy = "System",
                CreatedAtUtc = DateTime.UtcNow
            };

            entity.LogSignatureSha256 = ComputeLogSignature(entity);

            _context.RouteLegExecutionLogs.Add(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Ejecución de tramo {LegId} registrada para viaje {TripFolio}.", leg.Id, entity.TripFolio);

            return Result<RouteLegExecutionLogDto>.Success(new RouteLegExecutionLogDto(
                entity.Id,
                entity.CompanyId,
                entity.TripAssignmentId,
                entity.TripFolio,
                entity.RouteLegId,
                leg.LegName,
                entity.ActualStartTimeUtc,
                entity.ActualEndTimeUtc,
                entity.RecordedDistanceKm,
                entity.FuelConsumedLiters,
                entity.CalculatedEfficiencyKmpl,
                entity.DriverId,
                entity.DriverName,
                entity.VehicleEconomicNumber,
                entity.ExecutionStatus,
                entity.DeviationReason,
                entity.LogSignatureSha256
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar ejecución de tramo.");
            return Result<RouteLegExecutionLogDto>.Failure("Error al registrar ejecución de tramo: " + ex.Message);
        }
    }

    public async Task<Result<RoutePlanningKpisDto>> GetKpisAsync(CancellationToken ct = default)
    {
        try
        {
            var totalRoutes = await _context.MasterRoutes.CountAsync(ct);
            var totalLegs = await _context.RouteLegs.CountAsync(ct);
            var activeAgreements = await _context.ClientCommercialRoutes.CountAsync(c => c.IsActive, ct);
            var criticalRoutes = await _context.MasterRoutes.CountAsync(r => r.IsCriticalRoute, ct);

            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var executedLegs = await _context.RouteLegExecutionLogs
                .Where(l => l.ActualStartTimeUtc >= startOfMonth)
                .ToListAsync(ct);

            var executedCount = executedLegs.Count;
            var avgEfficiency = executedLegs.Any(l => l.CalculatedEfficiencyKmpl > 0)
                ? Math.Round(executedLegs.Where(l => l.CalculatedEfficiencyKmpl > 0).Average(l => l.CalculatedEfficiencyKmpl), 2)
                : 2.85m;

            var kpis = new RoutePlanningKpisDto(
                totalRoutes,
                totalLegs,
                activeAgreements,
                criticalRoutes,
                executedCount,
                avgEfficiency
            );

            return Result<RoutePlanningKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de rutas.");
            return Result<RoutePlanningKpisDto>.Failure("Error al calcular KPIs: " + ex.Message);
        }
    }

    private static string ComputeLogSignature(RouteLegExecutionLog l)
    {
        var raw = $"{l.CompanyId}|{l.TripFolio}|{l.RouteLegId}|{l.RecordedDistanceKm}|{l.ActualStartTimeUtc:O}|{l.ExecutionStatus}";
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);
    }
}
