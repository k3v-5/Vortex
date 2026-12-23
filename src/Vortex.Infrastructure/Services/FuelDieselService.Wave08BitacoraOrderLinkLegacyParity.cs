using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<LinkFuelBitacoraOrOrderWave08Response>> LinkOrUnlinkFuelBitacoraOrderWave08Async(
        int companyId, LinkFuelBitacoraOrOrderWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var ev = await _context.FuelLoadingEvents
            .FirstOrDefaultAsync(f => f.Id == request.FuelLoadingEventId && f.CompanyId == companyId && !f.IsDeleted, ct);
        if (ev == null)
            return Result<LinkFuelBitacoraOrOrderWave08Response>.Failure("Carga de diesel no encontrada.", "FUEL_EVENT_NOT_FOUND");

        var order = await _context.AssignmentOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<LinkFuelBitacoraOrOrderWave08Response>.Failure("Bitacora de viaje no encontrada.", "ORDER_NOT_FOUND");

        var now = DateTime.UtcNow;
        var existing = await _context.FuelLoadTripBitacoraLinkRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.FuelLoadingEventId == ev.Id && r.TripAssignmentId == order.Id && !r.IsDeleted, ct);

        if (request.Unlink)
        {
            if (existing == null)
                return Result<LinkFuelBitacoraOrOrderWave08Response>.Failure("Relacion carga-bitacora no encontrada.", "LINK_NOT_FOUND");

            existing.IsDeleted = true;
            existing.Status = "DESLIGADO";
            existing.UpdatedAtUtc = now;
            await _context.SaveChangesAsync(ct);

            return Result<LinkFuelBitacoraOrOrderWave08Response>.Success(
                new LinkFuelBitacoraOrOrderWave08Response(existing.Id, order.Folio, existing.CalculatedYieldKmL, existing.Status));
        }

        var liters = request.LitersLoaded > 0m ? request.LitersLoaded : ev.LitersLoaded;
        var yield = liters > 0m ? decimal.Round(request.KilometersDelta / liters, 2) : 0m;

        var record = new FuelLoadTripBitacoraLinkRecord
        {
            CompanyId = companyId,
            FuelLoadingEventId = ev.Id,
            FuelLoadingFolio = ev.LoadingFolio,
            UnitId = order.Resources?.UnitId ?? 0,
            EconomicNumber = ev.VehicleCode,
            TripAssignmentId = order.Id,
            TripBitacoraFolio = order.Folio,
            OperatorName = ev.DriverFullName,
            FuelDateUtc = ev.FuelDateUtc,
            LitersLoaded = liters,
            KilometersDelta = request.KilometersDelta,
            CalculatedYieldKmL = yield,
            Status = "RELACIONADO",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.FuelLoadTripBitacoraLinkRecords.Add(record);
        ev.TripFolio = order.Folio;
        ev.UpdatedAtUtc = now;
        await _context.SaveChangesAsync(ct);

        return Result<LinkFuelBitacoraOrOrderWave08Response>.Success(
            new LinkFuelBitacoraOrOrderWave08Response(record.Id, order.Folio, record.CalculatedYieldKmL, record.Status));
    }
}
