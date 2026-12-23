using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<TripLogsPendingRealEventResultLegacyDto>> QueryTripLogsPendingRealEventLegacyAsync(
        int companyId,
        string missingEventType,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? tripId = null,
        string? bitacoraFolio = null,
        string? unitNumber = null,
        string? operatorName = null,
        string? corridorName = null,
        string? movementType = null,
        bool? carrierOwnedOnly = null,
        string? containerNumber = null,
        string? cartaPorteFolio = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripLogsPendingRealEventResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var mode = string.IsNullOrWhiteSpace(missingEventType) ? "LLEGADA" : missingEventType.Trim().ToUpperInvariant();
        if (mode is not ("LLEGADA" or "SALIDA"))
            return Result<TripLogsPendingRealEventResultLegacyDto>.Failure("missingEventType debe ser 'LLEGADA' o 'SALIDA'.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteBitacorasSinLlegadaReal/SinSalidaReal L32-33): Month-start .. Today+1
        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today.AddDays(1);
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _context.TripLogTrackingHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.CreatedAtUtc >= start
                && x.CreatedAtUtc <= end);

        query = mode == "SALIDA"
            ? query.Where(x => x.RealDepartureUtc == null)
            : query.Where(x => x.RealArrivalUtc == null);

        if (tripId is > 0)
            query = query.Where(x => x.AssignmentOrderId == tripId.Value || x.Id == tripId.Value);

        if (!string.IsNullOrWhiteSpace(bitacoraFolio))
        {
            var term = bitacoraFolio.Trim();
            query = query.Where(x => x.BitacoraFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(unitNumber))
        {
            var term = unitNumber.Trim();
            query = query.Where(x => x.UnitNumber.Contains(term) || x.TrailerNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            var term = operatorName.Trim();
            query = query.Where(x => x.OperatorName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(corridorName))
        {
            var term = corridorName.Trim();
            query = query.Where(x => x.CorridorName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(movementType) && !string.Equals(movementType, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var mv = movementType.Trim().ToUpperInvariant();
            query = query.Where(x => x.MovementType == mv);
        }

        if (carrierOwnedOnly == true)
            query = query.Where(x => x.IsCarrierOwned);

        if (!string.IsNullOrWhiteSpace(containerNumber))
        {
            var term = containerNumber.Trim();
            query = query.Where(x => x.ContainerNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(cartaPorteFolio))
        {
            var term = cartaPorteFolio.Trim();
            query = query.Where(x => x.CartaPorteFolio.Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        var items = rows.Select(MapTripTrackingDto).ToList();

        return Result<TripLogsPendingRealEventResultLegacyDto>.Success(
            new TripLogsPendingRealEventResultLegacyDto(
                companyId,
                mode,
                start,
                end,
                items.Count(i => i.IsLoading),
                items.Count(i => i.IsUnloading),
                items.Count,
                items));
    }

    public async Task<Result<TripLogTrackingHistoryLegacyDto>> RecordTripLogRealTimestampLegacyAsync(
        RecordTripLogRealTimestampLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordTripLogRealTimestampLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.TripLogTrackingHistoryRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == request.TrackingId && x.CompanyId == request.CompanyId, ct);

        if (entity == null)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure($"Bitácora #{request.TrackingId} no encontrada.", "NOT_FOUND");

        if (entity.IsSettled)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure(
                "La bitácora se encuentra en una liquidación. No es posible modificar.",
                "BITACORA_LIQUIDATED");

        var utcStamp = request.EventTimestampUtc.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(request.EventTimestampUtc, DateTimeKind.Utc)
            : request.EventTimestampUtc.ToUniversalTime();

        var mode = request.EventType.Trim().ToUpperInvariant();
        if (mode == "SALIDA")
        {
            entity.RealDepartureUtc = utcStamp;
            if (entity.RealArrivalUtc == null)
                entity.Status = "EN_RUTA";
        }
        else
        {
            entity.RealArrivalUtc = utcStamp;
            entity.Status = "COMPLETADA";
        }

        if (request.OdometerKm is > 0m)
            entity.OdometerKm = decimal.Round(request.OdometerKm.Value, 4);

        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<TripLogTrackingHistoryLegacyDto>.Success(MapTripTrackingDto(entity));
    }
}
