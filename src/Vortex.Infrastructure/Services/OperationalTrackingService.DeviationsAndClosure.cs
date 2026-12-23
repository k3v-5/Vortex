using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.OperationalTracking.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class OperationalTrackingService
{
    public async Task<Result<TripRouteDeviationDto>> CreateRouteDeviationAsync(RecordRouteDeviationRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _deviationValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripRouteDeviationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var tripLog = await _context.TripLogs.FirstOrDefaultAsync(t => t.Id == request.TripLogId && !t.IsDeleted, cancellationToken);
            if (tripLog == null)
            {
                return Result<TripRouteDeviationDto>.Failure("No se encontró la bitácora de viaje especificada.");
            }

            var deviation = new TripRouteDeviation
            {
                CompanyId = tripLog.CompanyId,
                TripLogId = tripLog.Id,
                OriginalRouteName = request.OriginalRouteName.Trim(),
                DeviatedRouteName = request.DeviatedRouteName.Trim(),
                Reason = request.Reason.Trim(),
                AdditionalDistanceKm = request.AdditionalDistanceKm,
                AdditionalTollCost = request.AdditionalTollCost,
                AuthorizedBy = request.AuthorizedBy?.Trim() ?? "TORRE_CONTROL",
                DeviatedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.AuthorizedBy?.Trim() ?? "TORRE_CONTROL"
            };

            tripLog.RouteName = request.DeviatedRouteName.Trim();
            tripLog.RouteDistanceKm += request.AdditionalDistanceKm;

            _context.TripRouteDeviations.Add(deviation);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new TripRouteDeviationDto(
                deviation.Id,
                deviation.TripLogId,
                deviation.OriginalRouteName,
                deviation.DeviatedRouteName,
                deviation.Reason,
                deviation.AdditionalDistanceKm,
                deviation.AdditionalTollCost,
                deviation.AuthorizedBy,
                deviation.DeviatedAtUtc
            );

            return Result<TripRouteDeviationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar desvío de ruta en bitácora {TripLogId}", request.TripLogId);
            return Result<TripRouteDeviationDto>.Failure($"Error al registrar desvío: {ex.Message}");
        }
    }

    public async Task<Result<bool>> TruncateRouteAsync(TruncateRouteRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _truncateValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<bool>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var tripLog = await _context.TripLogs.FirstOrDefaultAsync(t => t.Id == request.TripLogId && !t.IsDeleted, cancellationToken);
            if (tripLog == null)
            {
                return Result<bool>.Failure("No se encontró la bitácora de viaje.");
            }

            if (tripLog.IsRouteFinished)
            {
                return Result<bool>.Failure("No es posible truncar una ruta que ya ha finalizado.");
            }

            var reason = new TripTruncatedReason
            {
                CompanyId = tripLog.CompanyId,
                TripLogId = tripLog.Id,
                ReasonCategory = request.ReasonCategory.Trim(),
                Description = request.Description.Trim(),
                SalvageAction = request.SalvageAction?.Trim() ?? string.Empty,
                AuthorizedBy = request.AuthorizedBy?.Trim() ?? "OPERACIONES",
                TruncatedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.AuthorizedBy?.Trim() ?? "OPERACIONES"
            };

            tripLog.IsTruncated = true;
            tripLog.TruncatedReason = $"{request.ReasonCategory}: {request.Description}";
            tripLog.TruncatedAtUtc = DateTime.UtcNow;
            tripLog.CurrentStatus = OperationalTripStatus.TRUNCADO;
            tripLog.UpdatedAtUtc = DateTime.UtcNow;

            _context.TripTruncatedReasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al truncar ruta en bitácora {TripLogId}", request.TripLogId);
            return Result<bool>.Failure($"Error al truncar ruta: {ex.Message}");
        }
    }

    public async Task<Result<bool>> FinishRouteAsync(FinishRouteRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _finishValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<bool>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var tripLog = await _context.TripLogs
                .Include(t => t.Checkpoints)
                .FirstOrDefaultAsync(t => t.Id == request.TripLogId && !t.IsDeleted, cancellationToken);

            if (tripLog == null)
            {
                return Result<bool>.Failure("No se encontró la bitácora de viaje.");
            }

            var policy = _policyProvider.GetPolicy<IOperationalTripLogPolicy>(tripLog.CompanyId);
            var closureValidation = policy.ValidateRouteClosure(tripLog);
            if (!closureValidation.CanFinish)
            {
                return Result<bool>.Failure(closureValidation.Message);
            }

            var odoValidation = policy.ValidateOdometer(tripLog.CurrentOdometer, request.FinalOdometer);
            if (!odoValidation.IsValid)
            {
                return Result<bool>.Failure(odoValidation.Message);
            }

            tripLog.FinalOdometer = request.FinalOdometer;
            tripLog.CurrentOdometer = request.FinalOdometer;
            tripLog.ActualArrivalUtc = DateTime.UtcNow;
            tripLog.IsRouteFinished = true;
            tripLog.RouteFinishedAtUtc = DateTime.UtcNow;
            tripLog.RouteFinishedBy = request.FinishedBy.Trim();
            tripLog.CurrentStatus = OperationalTripStatus.FINALIZADO;
            tripLog.UpdatedAtUtc = DateTime.UtcNow;

            tripLog.Checkpoints.Add(new TripLogCheckpoint
            {
                CompanyId = tripLog.CompanyId,
                EventType = CheckpointEventType.FIN_RUTA,
                EventDescription = "Cierre formal de viaje y fin de ruta registrado",
                LocationName = tripLog.Destination,
                Odometer = request.FinalOdometer,
                EventTimestampUtc = DateTime.UtcNow,
                TemperatureCelsius = tripLog.CurrentTemperatureCelsius,
                StatusIndicator = "OK",
                Notes = request.ClosureNotes?.Trim() ?? "Ruta concluida exitosamente",
                ReportedBy = request.FinishedBy.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.FinishedBy.Trim()
            });

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al concluir ruta en bitácora {TripLogId}", request.TripLogId);
            return Result<bool>.Failure($"Error al finalizar ruta: {ex.Message}");
        }
    }

    public async Task<Result<bool>> UpdateLoadingStatusAsync(UpdateLoadingStatusRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var tripLog = await _context.TripLogs.FirstOrDefaultAsync(t => t.Id == request.TripLogId && !t.IsDeleted, cancellationToken);
            if (tripLog == null)
            {
                return Result<bool>.Failure("No se encontró la bitácora.");
            }

            tripLog.IsLoadingCompleted = request.IsLoadingCompleted;
            if (request.IsLoadingCompleted && tripLog.CurrentStatus == OperationalTripStatus.PROGRAMADO)
            {
                tripLog.CurrentStatus = OperationalTripStatus.CARGANDO;
            }
            tripLog.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estatus de carga en bitácora {TripLogId}", request.TripLogId);
            return Result<bool>.Failure($"Error al actualizar estatus de carga: {ex.Message}");
        }
    }

    public async Task<Result<bool>> UpdateUnloadingStatusAsync(UpdateUnloadingStatusRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var tripLog = await _context.TripLogs.FirstOrDefaultAsync(t => t.Id == request.TripLogId && !t.IsDeleted, cancellationToken);
            if (tripLog == null)
            {
                return Result<bool>.Failure("No se encontró la bitácora.");
            }

            tripLog.IsUnloadingCompleted = request.IsUnloadingCompleted;
            if (request.IsUnloadingCompleted)
            {
                tripLog.CurrentStatus = OperationalTripStatus.DESCARGANDO;
            }
            tripLog.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estatus de descarga en bitácora {TripLogId}", request.TripLogId);
            return Result<bool>.Failure($"Error al actualizar estatus de descarga: {ex.Message}");
        }
    }
}
