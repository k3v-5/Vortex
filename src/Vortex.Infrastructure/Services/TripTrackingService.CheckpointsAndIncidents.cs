using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TripTrackingService
{
    public async Task<Result<TripTrackingRouteCheckpointDto>> CreateCheckpointArrivalAsync(RecordCheckpointArrivalRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _checkpointValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripTrackingRouteCheckpointDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var checkpoint = await _context.TripTrackingRouteCheckpoints
            .Include(c => c.TripTrackingControlMaster)
            .FirstOrDefaultAsync(c => c.Id == request.CheckpointId, cancellationToken);

        if (checkpoint == null)
            return Result<TripTrackingRouteCheckpointDto>.Failure($"No se encontró el punto de control con ID {request.CheckpointId}.");

        var hasIncompletePrior = await _context.TripTrackingRouteCheckpoints
            .AsNoTracking()
            .AnyAsync(c =>
                c.TripTrackingControlMasterId == checkpoint.TripTrackingControlMasterId &&
                c.SequenceOrder < checkpoint.SequenceOrder &&
                c.Status == CheckpointStatus.Pendiente, cancellationToken);
        if (hasIncompletePrior)
        {
            return Result<TripTrackingRouteCheckpointDto>.Failure(
                $"Debe registrar el arribo en los puntos de control anteriores antes del hito #{checkpoint.SequenceOrder} ({checkpoint.Name}).",
                "CHECKPOINT_OUT_OF_SEQUENCE");
        }

        checkpoint.ActualArrivalUtc = request.ActualArrivalUtc;
        if (request.ActualDepartureUtc.HasValue)
        {
            checkpoint.ActualDepartureUtc = request.ActualDepartureUtc.Value;
            checkpoint.Status = CheckpointStatus.Completado;
        }
        else
        {
            checkpoint.Status = CheckpointStatus.Arribado;
        }

        if (!string.IsNullOrWhiteSpace(request.Notes))
            checkpoint.Notes = request.Notes;

        checkpoint.UpdatedAtUtc = DateTime.UtcNow;

        var master = checkpoint.TripTrackingControlMaster;
        if (master != null)
        {
            master.CurrentCheckpointName = checkpoint.Name;
            master.CoveredDistanceKm = checkpoint.DistanceKmFromOrigin;
            master.RemainingDistanceKm = Math.Max(0m, master.TotalDistanceKm - checkpoint.DistanceKmFromOrigin);

            if (master.Status == TripTrackingStatus.Programado)
            {
                master.Status = TripTrackingStatus.EnTransito;
                if (!master.ActualDepartureUtc.HasValue)
                    master.ActualDepartureUtc = request.ActualArrivalUtc;
            }

            var policy = _policyProvider.GetPolicy<ITripTrackingPolicy>(checkpoint.CompanyId);
            var eval = policy.EvaluateCheckpointEta(checkpoint.PlannedArrivalUtc, request.ActualArrivalUtc);
            checkpoint.DwellTimeMinutes = eval.DelayMinutes;
            master.DelayMinutes = eval.DelayMinutes;

            if (eval.IsDelayed)
            {
                master.Incidents.Add(new TripTrackingIncidentLog
                {
                    CompanyId = checkpoint.CompanyId,
                    TripTrackingControlMasterId = master.Id,
                    IncidentType = TrackingIncidentType.RetrasoCargaDescarga,
                    Severity = policy.StrictCtpatSecurityProtocols ? TrackingIncidentSeverity.Alta : TrackingIncidentSeverity.Media,
                    Description = eval.AlertMessage ?? $"Retraso de {eval.DelayMinutes} minutos en {checkpoint.Name}.",
                    ReportedByUsername = "SISTEMA_TORRE_CONTROL",
                    ReportedAtUtc = DateTime.UtcNow,
                    Latitude = checkpoint.Latitude,
                    Longitude = checkpoint.Longitude,
                    LocationName = checkpoint.Name,
                    IsResolved = false,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SISTEMA"
                });
            }

            master.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<TripTrackingRouteCheckpointDto>.Success(MapToCheckpointDto(checkpoint));
    }

    public async Task<Result<TripTrackingIncidentLogDto>> ReportIncidentAsync(ReportTrackingIncidentRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _incidentValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripTrackingIncidentLogDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var master = await _context.TripTrackingControlMasters
            .Include(m => m.Incidents)
            .FirstOrDefaultAsync(m => m.Id == request.MasterTrackingId, cancellationToken);

        if (master == null)
            return Result<TripTrackingIncidentLogDto>.Failure($"No se encontró la bitácora con ID {request.MasterTrackingId}.");

        var incident = new TripTrackingIncidentLog
        {
            CompanyId = master.CompanyId,
            TripTrackingControlMasterId = master.Id,
            IncidentType = request.IncidentType,
            Severity = request.Severity,
            Description = request.Description,
            ReportedByUsername = request.ReportedByUsername,
            ReportedAtUtc = DateTime.UtcNow,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            LocationName = request.LocationName,
            IsResolved = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.ReportedByUsername
        };

        if (request.IncidentType == TrackingIncidentType.BotonPanicoActivado)
        {
            master.PanicAlertActive = true;
            master.Status = TripTrackingStatus.AlertaCritica;
            master.SecurityRiskLevel = 3;
        }
        else if (request.IncidentType == TrackingIncidentType.DesvioRutaNoAutorizado)
        {
            master.RouteDeviationDetected = true;
            master.SecurityRiskLevel = Math.Max(master.SecurityRiskLevel, 2);
        }
        else if (request.Severity == TrackingIncidentSeverity.Critica)
        {
            master.SecurityRiskLevel = 3;
            master.Status = TripTrackingStatus.AlertaCritica;
        }
        else if (request.Severity == TrackingIncidentSeverity.Alta)
        {
            master.SecurityRiskLevel = Math.Max(master.SecurityRiskLevel, 2);
        }

        master.Incidents.Add(incident);
        master.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<TripTrackingIncidentLogDto>.Success(MapToIncidentDto(incident));
    }

    public async Task<Result<TripTrackingIncidentLogDto>> ResolveIncidentAsync(ResolveTrackingIncidentRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _resolveIncidentValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripTrackingIncidentLogDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var incident = await _context.TripTrackingIncidentLogs
            .Include(i => i.TripTrackingControlMaster)
            .ThenInclude(m => m!.Incidents)
            .FirstOrDefaultAsync(i => i.Id == request.IncidentId, cancellationToken);

        if (incident == null)
            return Result<TripTrackingIncidentLogDto>.Failure($"No se encontró el incidente con ID {request.IncidentId}.");

        incident.IsResolved = true;
        incident.ResolutionNotes = request.ResolutionNotes;
        incident.ResolvedByUsername = request.ResolvedByUsername;
        incident.ResolvedAtUtc = DateTime.UtcNow;
        incident.UpdatedAtUtc = DateTime.UtcNow;

        var master = incident.TripTrackingControlMaster;
        if (master != null)
        {
            bool hasUnresolvedPanic = master.Incidents.Any(i => !i.IsResolved && i.Id != incident.Id && i.IncidentType == TrackingIncidentType.BotonPanicoActivado);
            bool hasUnresolvedCritical = master.Incidents.Any(i => !i.IsResolved && i.Id != incident.Id && i.Severity == TrackingIncidentSeverity.Critica);
            bool hasUnresolvedHigh = master.Incidents.Any(i => !i.IsResolved && i.Id != incident.Id && i.Severity == TrackingIncidentSeverity.Alta);
            bool hasUnresolvedDeviation = master.Incidents.Any(i => !i.IsResolved && i.Id != incident.Id && i.IncidentType == TrackingIncidentType.DesvioRutaNoAutorizado);

            master.PanicAlertActive = hasUnresolvedPanic;
            master.RouteDeviationDetected = hasUnresolvedDeviation;

            if (!hasUnresolvedPanic && !hasUnresolvedCritical)
            {
                if (master.Status == TripTrackingStatus.AlertaCritica)
                    master.Status = TripTrackingStatus.EnTransito;

                master.SecurityRiskLevel = hasUnresolvedHigh ? 2 : 1;
            }

            master.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<TripTrackingIncidentLogDto>.Success(MapToIncidentDto(incident));
    }

    public async Task<Result<TripTrackingRouteCheckpointDto>> UpdateCheckpointOperationStateAsync(
        UpdateCheckpointOperationStateRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalized = request.OperationState?.Trim().ToUpperInvariant() ?? string.Empty;
        if (normalized is not ("CARGANDO" or "DESCARGANDO" or "COMPLETADO"))
        {
            return Result<TripTrackingRouteCheckpointDto>.Failure(
                "Estado operativo inválido. Valores permitidos: CARGANDO, DESCARGANDO, COMPLETADO.");
        }

        var checkpoint = await _context.TripTrackingRouteCheckpoints
            .Include(c => c.TripTrackingControlMaster)
            .FirstOrDefaultAsync(c => c.Id == request.CheckpointId, cancellationToken);
        if (checkpoint == null)
            return Result<TripTrackingRouteCheckpointDto>.Failure($"No se encontró el punto de control con ID {request.CheckpointId}.");

        if (checkpoint.Status == CheckpointStatus.Pendiente)
            return Result<TripTrackingRouteCheckpointDto>.Failure("Primero registre el arribo al punto de control antes de iniciar maniobra.");

        if (normalized == "COMPLETADO")
        {
            checkpoint.Status = CheckpointStatus.Completado;
            checkpoint.ActualDepartureUtc ??= DateTime.UtcNow;
        }
        else
        {
            checkpoint.Status = CheckpointStatus.EnOperacion;
            if (checkpoint.TripTrackingControlMaster != null && normalized == "DESCARGANDO")
                checkpoint.TripTrackingControlMaster.Status = TripTrackingStatus.EnDestinoDescarga;
        }

        var tag = $"[{normalized}]";
        checkpoint.Notes = string.IsNullOrWhiteSpace(request.Notes)
            ? (checkpoint.Notes.Contains(tag) ? checkpoint.Notes : $"{checkpoint.Notes} {tag}".Trim())
            : $"{checkpoint.Notes} {tag} {request.Notes.Trim()}".Trim();
        checkpoint.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<TripTrackingRouteCheckpointDto>.Success(MapToCheckpointDto(checkpoint));
    }
}
