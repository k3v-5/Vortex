using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<FinalizeTripRouteWave08Response>> FinalizeTripRouteWave08Async(
        int companyId, FinalizeTripRouteWave08Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.IsContainerReturn)
        {
            if (string.IsNullOrWhiteSpace(request.ContainerNumber))
                return Result<FinalizeTripRouteWave08Response>.Failure("¡No se guardo el cambio, Indique el contenedor!", "CONTAINER_REQUIRED");
            if (string.IsNullOrWhiteSpace(request.ContainerDestination))
                return Result<FinalizeTripRouteWave08Response>.Failure("¡No se guardo el cambio, Indique el Destino Contenedor!", "DEST_REQUIRED");
            if (string.IsNullOrWhiteSpace(request.ThirdPartyYard))
                return Result<FinalizeTripRouteWave08Response>.Failure("¡No se guardo el cambio, Indique Patio Tercero!", "YARD_REQUIRED");
        }

        var order = await _context.AssignmentOrders
            .Include(o => o.Schedule)
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<FinalizeTripRouteWave08Response>.Failure("Orden de asignacion no encontrada.", "ORDER_NOT_FOUND");

        var dep = order.Schedule?.ActualDeparture ?? order.Schedule?.ScheduledDeparture ?? request.ActualArrivalUtc.AddHours(-2);
        var arr = order.Schedule?.ScheduledArrival ?? request.ActualArrivalUtc;
        order.SetSchedule(dep, arr, dep, request.ActualArrivalUtc);
        order.UpdateStatus("FINALIZADA", user);

        var tripLog = await _context.TripLogs
            .FirstOrDefaultAsync(t => t.AssignmentOrderId == order.Id && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (tripLog != null)
        {
            tripLog.IsRouteFinished = true;
            tripLog.RouteFinishedAtUtc = request.ActualArrivalUtc;
            tripLog.RouteFinishedBy = user;
        }

        await _context.SaveChangesAsync(ct);

        return Result<FinalizeTripRouteWave08Response>.Success(new FinalizeTripRouteWave08Response(
            order.Id, order.Folio, true, request.ActualArrivalUtc, "¡Fecha Fin de Ruta registrada correctamente!"));
    }

    public async Task<Result<string>> ToggleBillingOnlyWave08Async(
        int companyId, ToggleTripBillingOnlyWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Bitacora no encontrada.", "ORDER_NOT_FOUND");

        order.UpdateStatus(request.BillingOnlyFlag ? "SOLO_FACTURAR" : "PROGRAMADO", user);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Bitacora {order.Folio} actualizada a {order.Status}.");
    }

    public async Task<Result<string>> UpdateTripCorridorOrReferenceWave08Async(
        int companyId, UpdateTripCorridorOrRefWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .Include(o => o.Tracking)
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Bitacora no encontrada.", "ORDER_NOT_FOUND");

        var cp = order.Tracking?.CartaPorteFolio ?? "";
        var ev = string.IsNullOrWhiteSpace(request.ClientReference) ? (order.Tracking?.EvidencesStatus ?? "PENDIENTE") : $"REF:{request.ClientReference.Trim()}";
        var cpStatus = string.IsNullOrWhiteSpace(request.CorridorCode) ? (order.Tracking?.CartaPorteStatus ?? "PENDIENTE") : $"CORREDOR:{request.CorridorCode.Trim()}";
        order.SetTracking(cp, cpStatus, ev);
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Bitacora {order.Folio} actualizada ({cpStatus}, {ev}).");
    }

    public async Task<Result<IReadOnlyList<TripTrackingObservationWave08Dto>>> GetTripTrackingObservationsWave08Async(
        int companyId, int tripLogId, bool yardOnly = false, CancellationToken ct = default)
    {
        var q = _context.TripLogObservations
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId && o.TripLogId == tripLogId && !o.IsDeleted);

        if (yardOnly)
            q = q.Where(o => o.Category == "PATIO");

        var list = await q
            .OrderByDescending(o => o.RecordedAtUtc)
            .Select(o => new TripTrackingObservationWave08Dto(
                o.Id, o.TripLogId, o.Category, o.Title, o.Comments, o.RecordedAtUtc, o.RecordedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripTrackingObservationWave08Dto>>.Success(list);
    }

    public async Task<Result<TripTrackingObservationWave08Dto>> ManageTripTrackingObservationWave08Async(
        int companyId, AddTripTrackingObservationWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var obs = await _context.TripLogObservations
                .FirstOrDefaultAsync(o => o.Id == request.ObservationId && o.CompanyId == companyId && !o.IsDeleted, ct);
            if (obs == null)
                return Result<TripTrackingObservationWave08Dto>.Failure("Observacion no encontrada.", "OBS_NOT_FOUND");

            obs.IsDeleted = true;
            obs.UpdatedAtUtc = now;
            obs.UpdatedBy = user;
            await _context.SaveChangesAsync(ct);
            return Result<TripTrackingObservationWave08Dto>.Success(new TripTrackingObservationWave08Dto(
                obs.Id, obs.TripLogId, obs.Category, obs.Title, obs.Comments, obs.RecordedAtUtc, obs.RecordedBy));
        }

        var entity = new TripLogObservation
        {
            CompanyId = companyId,
            TripLogId = request.TripLogId,
            Category = request.IsYardObservation ? "PATIO" : (string.IsNullOrWhiteSpace(request.Category) ? "TRAFICO" : request.Category),
            Title = request.Title,
            Comments = request.Comments,
            RecordedAtUtc = now,
            RecordedBy = string.IsNullOrWhiteSpace(user) ? "system" : user,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.TripLogObservations.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<TripTrackingObservationWave08Dto>.Success(new TripTrackingObservationWave08Dto(
            entity.Id, entity.TripLogId, entity.Category, entity.Title, entity.Comments, entity.RecordedAtUtc, entity.RecordedBy));
    }

    public async Task<Result<IReadOnlyList<ReconciledTollWave08Dto>>> GetReconciledTollsCatalogWave08Async(
        int companyId, string? query = null, CancellationToken ct = default)
    {
        var q = _context.HighwayTollBooths
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(t => t.BoothName.Contains(query) || t.BoothCode.Contains(query));

        var list = await q
            .OrderBy(t => t.BoothName)
            .Select(t => new ReconciledTollWave08Dto(t.Id, t.BoothCode, t.BoothName, t.RateC5, t.HighwaySection))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ReconciledTollWave08Dto>>.Success(list);
    }
}
