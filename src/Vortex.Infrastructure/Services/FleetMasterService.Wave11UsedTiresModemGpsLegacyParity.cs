using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<int>> SelectUsedTireForRetreadWave11Async(
        int companyId, SelectUsedTireForRetreadWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var tire = await _context.TireAssets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TireAssetId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (tire == null)
            return Result<int>.Failure("Llanta usada no encontrada.", "TIRE_NOT_FOUND");

        var now = DateTime.UtcNow;
        var retread = new TireRetreadOrder
        {
            CompanyId = companyId,
            RetreadFolio = $"REN-{tire.TireCode}-{now:HHmmss}",
            TireAssetId = tire.Id,
            TireCode = tire.TireCode,
            DotSerialNumber = tire.SerialNumber,
            PreRetreadCycleCount = tire.RetreadCount,
            RetreadSupplierId = request.RetreadSupplierId,
            RetreadSupplierName = request.RetreadSupplierName.Trim(),
            TargetTreadDepthMm = request.TargetTreadDepthMm,
            ShippedDateUtc = now,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.TireRetreadOrders.Add(retread);
        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(retread.Id);
    }

    public async Task<Result<string>> UpdateUnitModemGpsWave11Async(
        int companyId, UpdateUnitModemGpsWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var unit = await _context.Units
            .Include(u => u.Telemetry)
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit == null)
            return Result<string>.Failure("Unidad no encontrada.", "UNIT_NOT_FOUND");

        var now = DateTime.UtcNow;
        if (unit.Telemetry == null)
        {
            unit.Telemetry = new UnitTelemetry
            {
                UnitId = unit.Id,
                GpsProvider = request.GpsProvider.Trim().ToUpperInvariant(),
                GpsDeviceId = request.GpsDeviceId.Trim(),
                LastLatitude = request.Latitude ?? 0m,
                LastLongitude = request.Longitude ?? 0m,
                LastPingAtUtc = now
            };
        }
        else
        {
            unit.Telemetry.GpsProvider = request.GpsProvider.Trim().ToUpperInvariant();
            unit.Telemetry.GpsDeviceId = request.GpsDeviceId.Trim();
            if (request.Latitude.HasValue) unit.Telemetry.LastLatitude = request.Latitude.Value;
            if (request.Longitude.HasValue) unit.Telemetry.LastLongitude = request.Longitude.Value;
            unit.Telemetry.LastPingAtUtc = now;
        }

        unit.UpdatedAtUtc = now;
        unit.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Modem GPS {unit.Telemetry.GpsDeviceId} actualizado en {unit.EconomicNumber}.");
    }
}
