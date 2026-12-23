using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.OperationalTracking.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class OperationalTrackingService
{
    public async Task<Result<TripLogObservationDto>> CreateObservationAsync(AddTripObservationRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _observationValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripLogObservationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var tripLog = await _context.TripLogs.FirstOrDefaultAsync(t => t.Id == request.TripLogId && !t.IsDeleted, cancellationToken);
            if (tripLog == null)
            {
                return Result<TripLogObservationDto>.Failure("No se encontró la bitácora de viaje especificada.");
            }

            if (!Enum.TryParse<TrackingObservationSeverity>(request.Severity, true, out var severity))
            {
                severity = TrackingObservationSeverity.INFO;
            }

            var obs = new TripLogObservation
            {
                CompanyId = tripLog.CompanyId,
                TripLogId = tripLog.Id,
                Category = request.Category.Trim().ToUpperInvariant(),
                Severity = severity,
                Title = request.Title.Trim(),
                Comments = request.Comments.Trim(),
                RecordedAtUtc = DateTime.UtcNow,
                RecordedBy = request.RecordedBy.Trim(),
                IsResolved = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.RecordedBy.Trim()
            };

            _context.TripLogObservations.Add(obs);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new TripLogObservationDto(
                obs.Id,
                obs.TripLogId,
                obs.Category,
                obs.Severity.ToString(),
                obs.Title,
                obs.Comments,
                obs.RecordedAtUtc,
                obs.RecordedBy,
                obs.IsResolved,
                obs.ResolvedAtUtc,
                obs.ResolutionNotes
            );

            return Result<TripLogObservationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar observación en bitácora {TripLogId}", request.TripLogId);
            return Result<TripLogObservationDto>.Failure($"Error al registrar observación: {ex.Message}");
        }
    }

    public async Task<Result<bool>> ResolveObservationAsync(int observationId, string resolutionNotes, CancellationToken cancellationToken = default)
    {
        try
        {
            var obs = await _context.TripLogObservations.FirstOrDefaultAsync(o => o.Id == observationId, cancellationToken);
            if (obs == null)
            {
                return Result<bool>.Failure("No se encontró la observación especificada.");
            }

            obs.IsResolved = true;
            obs.ResolvedAtUtc = DateTime.UtcNow;
            obs.ResolutionNotes = resolutionNotes?.Trim() ?? "Atendido y resuelto en torre de control";
            obs.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al resolver observación {ObservationId}", observationId);
            return Result<bool>.Failure($"Error al resolver observación: {ex.Message}");
        }
    }
}
