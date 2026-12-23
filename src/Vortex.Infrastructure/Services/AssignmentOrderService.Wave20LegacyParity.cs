using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> ManageLogisticsTrackingOrCutoverWave20Async(
        TrackingLogisticsCutoverTariffWave20Request request,
        CancellationToken cancellationToken = default)
    {
        var trip = await _context.TripLogs
            .FirstOrDefaultAsync(t => t.Id == request.TripLogId && t.CompanyId == request.CompanyId, cancellationToken);
        if (trip is null)
        {
            return Result<string>.Failure($"Viaje {request.TripLogId} no encontrado.");
        }

        var action = request.StageAction.Trim().ToUpperInvariant();
        if (action == "CANCEL_LOGISTICS")
        {
            trip.CurrentStatus = OperationalTripStatus.TRUNCADO;
        }
        else if (action == "REOPEN_LOGISTICS")
        {
            trip.CurrentStatus = OperationalTripStatus.PROGRAMADO;
        }
        else if (action == "THERMO_READING" && request.ThermometerTempCelsius.HasValue)
        {
            trip.CurrentLocationName = $"THERMO:{request.ThermometerTempCelsius.Value:0.0}C";
        }
        else
        {
            trip.CurrentStatus = OperationalTripStatus.EN_TRANSITO;
        }

        _context.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "LogisticsTrackingCutover",
            ReferenceId = trip.Id.ToString(),
            Folio = trip.AssignmentOrderFolio,
            OperationCategory = action,
            OperationSubType = action,
            OperationName = $"seg_{trip.Id}.json",
            FormatTag = ".json",
            ReferencePath = $"/assignment-orders/wave20/{trip.Id}",
            Status = "PROCESADO",
            Notes = request.Reason?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Bitacora {trip.AssignmentOrderFolio} procesada ({action}).");
    }
}
