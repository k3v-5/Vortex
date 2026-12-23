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
    public async Task<Result<RouteTelemetryComplianceResultDto>> VerifyComplianceAsync(VerifyRouteComplianceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _verifyComplianceValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<RouteTelemetryComplianceResultDto>.Failure($"Validación fallida: {errors}");
            }

            var route = await _context.OperationalRoutes
                .FirstOrDefaultAsync(r => r.Id == request.RouteId, cancellationToken);

            if (route == null)
            {
                return Result<RouteTelemetryComplianceResultDto>.Failure($"Ruta operativa con ID {request.RouteId} no encontrada.");
            }

            var policy = _policyProvider.GetPolicy<IRouteOperationPolicy>(route.CompanyId);

            var geofenceCheck = policy.ValidateGeofenceDeviation(request.DeviationMeters, route.IsSecurityCorridor);

            var speedCheck = policy.ValidateSpeedCompliance(request.CurrentSpeedKmH, request.VehicleConfigurationType);

            var scheduleCheck = policy.ValidateTransitSchedule(request.CurrentTime, route.IsSecurityCorridor, request.HasArmedEscort);

            var isCompliant = geofenceCheck.IsValid && speedCheck.IsValid && scheduleCheck.IsValid;
            var actionRequired = "None";
            var messages = new List<string>();

            if (!geofenceCheck.IsValid)
            {
                messages.Add(geofenceCheck.Message);
                actionRequired = route.IsSecurityCorridor ? "SafeEngineImmobilization" : "AlertDispatcher";
            }

            if (!speedCheck.IsValid)
            {
                messages.Add(speedCheck.Message);
                if (actionRequired == "None") actionRequired = "AlertDispatcher";
            }

            if (!scheduleCheck.IsValid)
            {
                messages.Add(scheduleCheck.Message);
                if (actionRequired == "None") actionRequired = "CriticalClientNotice";
            }

            var combinedMessage = isCompliant
                ? "Telemetría en cumplimiento normativo y parámetros de ruta dentro de tolerancia."
                : string.Join(" | ", messages);

            var sctStatus = speedCheck.IsValid ? "Horas de Servicio-CUMPLIDO" : "Horas de Servicio-EXCESO-VELOCIDAD";

            var result = new RouteTelemetryComplianceResultDto(
                IsCompliant: isCompliant,
                DeviationMeters: request.DeviationMeters,
                IsSpeedCompliant: speedCheck.IsValid,
                IsScheduleCompliant: scheduleCheck.IsValid,
                IsGeofenceCompliant: geofenceCheck.IsValid,
                ActionRequired: actionRequired,
                Message: combinedMessage,
                SctComplianceStatus: sctStatus
            );

            return Result<RouteTelemetryComplianceResultDto>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al verificar telemetría de ruta");
            return Result<RouteTelemetryComplianceResultDto>.Failure($"Error al verificar cumplimiento: {ex.Message}");
        }
    }

    public async Task<Result<RouteAuditSummaryDto>> GetAuditSummaryAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var totalRoutes = await _context.OperationalRoutes
                .CountAsync(cancellationToken);

            var securityCorridors = await _context.OperationalRoutes
                .CountAsync(r => r.IsSecurityCorridor, cancellationToken);

            var activeGeofences = await _context.RouteGeofences
                .CountAsync(g => g.IsActive, cancellationToken);

            var totalCheckpoints = await _context.RouteCheckpoints
                .CountAsync(cancellationToken);

            var certifiedRestStops = await _context.RouteCheckpoints
                .CountAsync(c => c.CheckpointType == "AuthorizedRestStop" && c.HasArmedSecurityGuard && c.HasCctvSurveillance, cancellationToken);

            var summary = new RouteAuditSummaryDto(
                TotalRoutes: totalRoutes,
                SecurityCorridorsCount: securityCorridors,
                ActiveGeofencesCount: activeGeofences,
                TotalCheckpointsCount: totalCheckpoints,
                CertifiedRestStopsCount: certifiedRestStops
            );

            return Result<RouteAuditSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de auditoría de rutas");
            return Result<RouteAuditSummaryDto>.Failure($"Error al obtener métricas de auditoría: {ex.Message}");
        }
    }

    private static OperationalRouteDto MapToDto(OperationalRoute entity)
    {
        return new OperationalRouteDto(
            entity.Id,
            entity.RouteCode,
            entity.Name,
            entity.Description,
            entity.OriginLocationId,
            entity.OriginLocationName,
            entity.DestinationLocationId,
            entity.DestinationLocationName,
            entity.DistanceKm,
            entity.EstimatedTransitHours,
            entity.StandardTollCost,
            entity.FullTollCost,
            entity.RouteType,
            entity.SctAuthorizedRouteCode,
            entity.IsSecurityCorridor,
            entity.HasDangerousMaterialsRestriction,
            entity.Status,
            entity.ApprovedBy,
            entity.ApprovedAtUtc,
            entity.DigitalSealSha256,
            entity.CompanyId,
            entity.CreatedAtUtc,
            entity.SubSegments?.Count ?? 0,
            entity.Checkpoints?.Count ?? 0,
            entity.Geofences?.Count ?? 0
        );
    }
}
