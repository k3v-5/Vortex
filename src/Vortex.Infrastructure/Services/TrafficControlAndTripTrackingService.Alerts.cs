using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TrafficControlAndTripTracking.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TrafficControlAndTripTrackingService
{
    public async Task<Result<IReadOnlyList<TripOperationalAlertDto>>> GetOperationalAlertsAsync(OperationalAlertFilterDto filter, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.TripOperationalAlerts
                .Where(a => a.CompanyId == filter.CompanyId && !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.AlertCategory))
            {
                query = query.Where(a => a.AlertCategory == filter.AlertCategory.Trim());
            }

            if (!string.IsNullOrWhiteSpace(filter.AlertSeverity))
            {
                query = query.Where(a => a.AlertSeverity == filter.AlertSeverity.Trim());
            }

            if (filter.OnlyUnresolved == true)
            {
                query = query.Where(a => !a.IsResolved);
            }

            var alerts = await query
                .OrderByDescending(a => a.TriggeredAtUtc)
                .Select(a => new TripOperationalAlertDto(
                    a.Id,
                    a.CompanyId,
                    a.AlertCode,
                    a.TripFolio,
                    a.UnitCode,
                    a.AlertCategory,
                    a.AlertSeverity,
                    a.Description,
                    a.Location,
                    a.TriggeredAtUtc,
                    a.AcknowledgedAtUtc,
                    a.AcknowledgedBy,
                    a.ResolvedAtUtc,
                    a.ResolvedBy,
                    a.ResolutionNotes,
                    a.IsResolved
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TripOperationalAlertDto>>.Success(alerts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar alertas operativas para empresa {CompanyId}", filter.CompanyId);
            return Result<IReadOnlyList<TripOperationalAlertDto>>.Failure($"Error al consultar alertas: {ex.Message}");
        }
    }

    public async Task<Result<TripOperationalAlertDto>> TriggerTripAlertAsync(TriggerTripAlertRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var alert = new TripOperationalAlert
            {
                CompanyId = request.CompanyId,
                AlertCode = request.AlertCode.Trim(),
                TripFolio = request.TripFolio?.Trim() ?? string.Empty,
                UnitCode = request.UnitCode.Trim(),
                AlertCategory = request.AlertCategory.Trim().ToUpperInvariant(),
                AlertSeverity = request.AlertSeverity.Trim().ToUpperInvariant(),
                Description = request.Description?.Trim() ?? string.Empty,
                Location = request.Location?.Trim() ?? string.Empty,
                TriggeredAtUtc = DateTime.UtcNow,
                IsResolved = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "MonitorOperativo"
            };

            await _dbContext.TripOperationalAlerts.AddAsync(alert, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TripOperationalAlertDto(
                alert.Id,
                alert.CompanyId,
                alert.AlertCode,
                alert.TripFolio,
                alert.UnitCode,
                alert.AlertCategory,
                alert.AlertSeverity,
                alert.Description,
                alert.Location,
                alert.TriggeredAtUtc,
                alert.AcknowledgedAtUtc,
                alert.AcknowledgedBy,
                alert.ResolvedAtUtc,
                alert.ResolvedBy,
                alert.ResolutionNotes,
                alert.IsResolved
            );

            return Result<TripOperationalAlertDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar alerta operativa {AlertCode}", request.AlertCode);
            return Result<TripOperationalAlertDto>.Failure($"Error al generar alerta: {ex.Message}");
        }
    }

    public async Task<Result<TripOperationalAlertDto>> AcknowledgeAlertAsync(AcknowledgeTrafficAlertRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var alert = await _dbContext.TripOperationalAlerts
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == request.CompanyId && !a.IsDeleted, cancellationToken);

            if (alert == null)
            {
                return Result<TripOperationalAlertDto>.Failure($"No se encontró la alerta con ID {request.Id}.");
            }

            alert.AcknowledgedAtUtc = DateTime.UtcNow;
            alert.AcknowledgedBy = request.AcknowledgedBy.Trim();
            alert.UpdatedAtUtc = DateTime.UtcNow;
            alert.UpdatedBy = request.AcknowledgedBy.Trim();

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TripOperationalAlertDto(
                alert.Id,
                alert.CompanyId,
                alert.AlertCode,
                alert.TripFolio,
                alert.UnitCode,
                alert.AlertCategory,
                alert.AlertSeverity,
                alert.Description,
                alert.Location,
                alert.TriggeredAtUtc,
                alert.AcknowledgedAtUtc,
                alert.AcknowledgedBy,
                alert.ResolvedAtUtc,
                alert.ResolvedBy,
                alert.ResolutionNotes,
                alert.IsResolved
            );

            return Result<TripOperationalAlertDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al atender alerta con ID {Id}", request.Id);
            return Result<TripOperationalAlertDto>.Failure($"Error al atender alerta: {ex.Message}");
        }
    }

    public async Task<Result<TripOperationalAlertDto>> ResolveAlertAsync(ResolveTrafficAlertRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var alert = await _dbContext.TripOperationalAlerts
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == request.CompanyId && !a.IsDeleted, cancellationToken);

            if (alert == null)
            {
                return Result<TripOperationalAlertDto>.Failure($"No se encontró la alerta con ID {request.Id}.");
            }

            alert.IsResolved = true;
            alert.ResolvedAtUtc = DateTime.UtcNow;
            alert.ResolvedBy = request.ResolvedBy.Trim();
            alert.ResolutionNotes = request.ResolutionNotes.Trim();
            alert.UpdatedAtUtc = DateTime.UtcNow;
            alert.UpdatedBy = request.ResolvedBy.Trim();

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TripOperationalAlertDto(
                alert.Id,
                alert.CompanyId,
                alert.AlertCode,
                alert.TripFolio,
                alert.UnitCode,
                alert.AlertCategory,
                alert.AlertSeverity,
                alert.Description,
                alert.Location,
                alert.TriggeredAtUtc,
                alert.AcknowledgedAtUtc,
                alert.AcknowledgedBy,
                alert.ResolvedAtUtc,
                alert.ResolvedBy,
                alert.ResolutionNotes,
                alert.IsResolved
            );

            return Result<TripOperationalAlertDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al resolver alerta con ID {Id}", request.Id);
            return Result<TripOperationalAlertDto>.Failure($"Error al resolver alerta: {ex.Message}");
        }
    }
}
