using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> UpdateBitacoraLoadingOrUnloadingWave19Async(
        BitacoraTrackingStatusWave19Request request,
        CancellationToken cancellationToken = default)
    {
        var trip = await _context.TripLogs
            .FirstOrDefaultAsync(t => t.Id == request.TripLogId && t.CompanyId == request.CompanyId, cancellationToken);
        if (trip is null)
        {
            return Result<string>.Failure($"Bitacora {request.TripLogId} no encontrada.");
        }

        trip.CurrentStatus = request.StageAction.Trim().ToUpperInvariant() switch
        {
            "CARGANDO" => OperationalTripStatus.CARGANDO,
            "DESCARGANDO" => OperationalTripStatus.DESCARGANDO,
            "FINALIZADO" => OperationalTripStatus.FINALIZADO,
            _ => OperationalTripStatus.EN_TRANSITO
        };

        if (!string.IsNullOrWhiteSpace(request.LocationName))
        {
            trip.CurrentLocationName = request.LocationName.Trim();
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Bitacora {trip.AssignmentOrderFolio} actualizada a {trip.CurrentStatus}.");
    }
}
