using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> ManageOdometerUnitStatusOrTeamWave21Async(
        FleetOdometerUnitStatusTeamWave21Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ActionType, "DELETE_STATUS", StringComparison.OrdinalIgnoreCase))
        {
            if (!request.SelectedRecordId.HasValue || request.SelectedRecordId.Value <= 0)
            {
                return Result<string>.Failure("Debe Seleccionar un registro a eliminar!.");
            }

            var rec = await _context.LegacyWaveOperationRecords
                .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId
                    && d.Id == request.SelectedRecordId.Value
                    && !d.IsDeleted, cancellationToken);
            if (rec is null)
            {
                return Result<string>.Failure($"Estatus de unidad {request.SelectedRecordId.Value} no encontrado.");
            }

            rec.IsDeleted = true;
            rec.DeletedAtUtc = DateTime.UtcNow;
            rec.DeletedBy = "system";
            await _context.SaveChangesAsync(cancellationToken);
            return Result<string>.Success("Estatus de disponibilidad eliminado.");
        }

        var trip = await _context.TripLogs
            .FirstOrDefaultAsync(t => t.Id == request.TripLogId && t.CompanyId == request.CompanyId, cancellationToken);
        if (trip is null)
        {
            return Result<string>.Failure($"Viaje {request.TripLogId} no encontrado.");
        }

        if (request.OdometerKm.HasValue && request.OdometerKm.Value > 0)
        {
            trip.CurrentOdometer = request.OdometerKm.Value;
        }
        if (!string.IsNullOrWhiteSpace(request.UnitCode))
        {
            trip.TractorEconomicNumber = request.UnitCode.Trim();
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Viaje {trip.AssignmentOrderFolio} actualizado ({request.ActionType}).");
    }
}
