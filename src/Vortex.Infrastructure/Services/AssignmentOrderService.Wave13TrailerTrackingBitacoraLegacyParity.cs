using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> AssignTrailerOrTeamWave13Async(
        int companyId, AssignTrailerOrTeamWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .FirstOrDefaultAsync(x => x.Id == request.AssignmentOrderId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Orden de asignacion no encontrada para la empresa.", "ASSIGNMENT_ORDER_NOT_FOUND");

        order.AssignResources(request.UnitId, request.PrimaryDriverId, request.Trailer1Number?.Trim(), request.Trailer2Number?.Trim());
        order.UpdateStatus(request.IsOwnerOperator ? "ASIGNADA_PROPIETARIO" : "ASIGNADA", user);
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success(
            request.IsOwnerOperator
                ? $"Equipo y remolques de propietario asignados a orden {order.Folio}."
                : $"Equipo y remolques asignados a orden {order.Folio}.");
    }

    public async Task<Result<IReadOnlyList<DepartureRevItemWave13Dto>>> GetDeparturesAndRevWave13Async(
        int companyId, string? statusFilter = null, string? folioFilter = null, CancellationToken ct = default)
    {
        var query = _context.AssignmentOrders.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var st = statusFilter.Trim();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(folioFilter))
        {
            var fl = folioFilter.Trim();
            query = query.Where(x => x.Folio.Contains(fl) || x.Serie.Contains(fl));
        }

        var list = await query
            .OrderByDescending(x => x.Id)
            .Take(200)
            .Select(x => new DepartureRevItemWave13Dto(
                x.Id,
                x.Folio,
                x.Status,
                x.Origin ?? string.Empty,
                x.Destination ?? string.Empty,
                x.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<DepartureRevItemWave13Dto>>.Success(list);
    }

    public async Task<Result<string>> ManageTripTrackingBitacoraWave13Async(
        int companyId, TripTrackingBitacoraWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .Include(x => x.Tracking)
            .FirstOrDefaultAsync(x => x.Id == request.AssignmentOrderId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Orden de asignacion no encontrada.", "ASSIGNMENT_ORDER_NOT_FOUND");

        var now = request.EventDateUtc ?? DateTime.UtcNow;
        if (request.CloseOperationally)
        {
            order.SetTracking(
                request.CartaPorteFolio?.Trim() ?? order.Tracking?.CartaPorteFolio ?? order.Folio,
                "CIERRE_OPERATIVO",
                request.LocationNotes?.Trim() ?? "COMPLETO");
            order.SetSchedule(now, now.AddHours(1), now, now);
            order.UpdateStatus("CERRADA", user);
        }
        else
        {
            var cpFolio = string.IsNullOrWhiteSpace(request.CartaPorteFolio)
                ? order.Tracking?.CartaPorteFolio ?? order.Folio
                : request.CartaPorteFolio.Trim();
            var statusLabel = request.ActionType.Trim().ToUpperInvariant();
            order.SetTracking(cpFolio, statusLabel, request.LocationNotes?.Trim() ?? "EN_RUTA");
            order.UpdateStatus(statusLabel == "DELETE" ? "EN_TRANSITO" : "EN_SEGUIMIENTO", user);
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Seguimiento bitacora '{request.ActionType}' aplicado a orden {order.Folio}.");
    }
}
