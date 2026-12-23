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
    public async Task<Result<string>> DismountUnitTireWave09Async(
        int companyId, DismountUnitTireWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var unit = await _context.Units
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit == null)
            return Result<string>.Failure("Unidad no encontrada.", "UNIT_NOT_FOUND");

        var now = DateTime.UtcNow;
        var rec = new TireDismountAndScrapRecord
        {
            CompanyId = companyId,
            DismountFolio = $"DES-{unit.EconomicNumber}-{now:HHmmss}",
            TireCode = request.TireSerialOrPosition.Trim(),
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            PositionCode = request.TireSerialOrPosition.Trim(),
            DismountDateUtc = now,
            DismountReason = string.IsNullOrWhiteSpace(request.RemovalReason) ? "DESGASTE_LIMITE" : request.RemovalReason.Trim(),
            DismountedByTechnician = string.IsNullOrWhiteSpace(user) ? "system" : user,
            DispositionDestination = string.IsNullOrWhiteSpace(request.TargetWarehouseCode) ? "DESASIGNADA_ALMACEN" : request.TargetWarehouseCode.Trim(),
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.TireDismountAndScrapRecords.Add(rec);
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Llanta {rec.TireCode} desasignada de unidad {unit.EconomicNumber} (Folio {rec.DismountFolio}).");
    }
}
