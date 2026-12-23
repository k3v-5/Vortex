using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<List<TripLogTrackingHistoryLegacyDto>>> QueryTripLogTrackingHistoryLegacyAsync(
        int companyId,
        string? channelMode = null,
        string? bitacoraFolio = null,
        string? unitNumber = null,
        string? operatorName = null,
        string? corridorName = null,
        bool? emptyMovesOnly = null,
        bool? carrierOwnedOnly = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TripLogTrackingHistoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.TripLogTrackingHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(channelMode) && !string.Equals(channelMode, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.ChannelMode == channelMode.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(bitacoraFolio))
            query = query.Where(x => x.BitacoraFolio.Contains(bitacoraFolio.Trim()));

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.UnitNumber.Contains(unitNumber.Trim()) || x.TrailerNumber.Contains(unitNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.Contains(operatorName.Trim()));

        if (!string.IsNullOrWhiteSpace(corridorName))
            query = query.Where(x => x.CorridorName.Contains(corridorName.Trim()));

        if (emptyMovesOnly == true)
            query = query.Where(x => x.MovementType == "VACIO");

        if (carrierOwnedOnly == true)
            query = query.Where(x => x.IsCarrierOwned);

        var rows = await query
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<TripLogTrackingHistoryLegacyDto>>.Success(rows.Select(MapTripTrackingDto).ToList());
    }

    public async Task<Result<TripLogTrackingHistoryLegacyDto>> UpsertTripLogTrackingHistoryLegacyAsync(
        UpsertTripLogTrackingHistoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTripLogTrackingHistoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        TripLogTrackingHistoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.TripLogTrackingHistoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<TripLogTrackingHistoryLegacyDto>.Failure($"Seguimiento de bitácora #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new TripLogTrackingHistoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.TripLogTrackingHistoryRecords.Add(entity);
        }

        entity.ChannelMode = request.ChannelMode.Trim().ToUpperInvariant();
        entity.BitacoraFolio = request.BitacoraFolio.Trim();
        entity.AssignmentOrderId = request.AssignmentOrderId;
        entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        entity.TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant();
        entity.OperatorName = request.OperatorName.Trim();
        entity.CorridorName = request.CorridorName.Trim();
        entity.ContainerNumber = request.ContainerNumber.Trim();
        entity.CartaPorteFolio = request.CartaPorteFolio.Trim();
        entity.MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? "CARGADO" : request.MovementType.Trim().ToUpperInvariant();
        entity.IsCarrierOwned = request.IsCarrierOwned;
        entity.IsSettled = request.IsSettled;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "EN_RUTA" : request.Status.Trim().ToUpperInvariant();
        entity.OdometerKm = decimal.Round(request.OdometerKm, 4);
        entity.RealDepartureUtc = request.RealDepartureUtc;
        entity.RealArrivalUtc = request.RealArrivalUtc;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<TripLogTrackingHistoryLegacyDto>.Success(MapTripTrackingDto(entity));
    }

    public async Task<Result<TripLogTrackingHistoryLegacyDto>> UpdateTripLogStageFlagLegacyAsync(
        UpdateTripLogStageFlagLegacyRequest request,
        string stageType,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.TrackingId <= 0)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure("CompanyId y TrackingId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.TripLogTrackingHistoryRecords
            .FirstOrDefaultAsync(x => x.Id == request.TrackingId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure($"Bitácora #{request.TrackingId} no encontrada.", "NOT_FOUND");

        switch (stageType.Trim().ToUpperInvariant())
        {
            case "CARGANDO":
                entity.IsLoading = request.FlagValue;
                break;
            case "DESCARGANDO":
                entity.IsUnloading = request.FlagValue;
                break;
            case "EVIDENCIA":
                entity.HasOrderEvidence = request.FlagValue;
                break;
            default:
                return Result<TripLogTrackingHistoryLegacyDto>.Failure("Etapa de seguimiento no válida.", "VALIDATION_ERROR");
        }

        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _dbContextSaveAsync(ct);
        return Result<TripLogTrackingHistoryLegacyDto>.Success(MapTripTrackingDto(entity));
    }

    private Task<int> _dbContextSaveAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);

    public async Task<Result<TripLogTrackingHistoryLegacyDto>> RemoveTripLogRealArrivalLegacyAsync(
        int companyId,
        int trackingId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || trackingId <= 0)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure("CompanyId y TrackingId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.TripLogTrackingHistoryRecords
            .FirstOrDefaultAsync(x => x.Id == trackingId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure($"Bitácora #{trackingId} no encontrada.", "NOT_FOUND");

        if (entity.IsSettled)
            return Result<TripLogTrackingHistoryLegacyDto>.Failure(
                "La bitácora se encuentra en una liquidación. No es posible modificar.",
                "BITACORA_LIQUIDATED");

        entity.RealArrivalUtc = null;
        entity.Status = "EN_RUTA";
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<TripLogTrackingHistoryLegacyDto>.Success(MapTripTrackingDto(entity));
    }

    public async Task<Result<YardMovementHistorySummaryLegacyDto>> QueryYardMovementHistoryLegacyAsync(
        int companyId,
        string? movementFolio = null,
        string? operatorName = null,
        string? businessUnit = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<YardMovementHistorySummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.YardMovementHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(movementFolio))
            query = query.Where(x => x.MovementFolio.Contains(movementFolio.Trim()));

        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.Contains(operatorName.Trim()));

        if (!string.IsNullOrWhiteSpace(businessUnit) && !string.Equals(businessUnit, "TODAS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.BusinessUnit == businessUnit.Trim().ToUpperInvariant());

        if (startDateUtc.HasValue)
            query = query.Where(x => x.MovementDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.MovementDateUtc <= endDateUtc.Value);

        var rows = await query
            .OrderByDescending(x => x.MovementDateUtc)
            .ThenBy(x => x.MovementFolio)
            .ToListAsync(ct);

        var dtos = rows.Select(MapYardMovementDto).ToList();
        return Result<YardMovementHistorySummaryLegacyDto>.Success(new YardMovementHistorySummaryLegacyDto(
            dtos.Count,
            dtos.Sum(d => d.Amount),
            dtos));
    }

    public async Task<Result<YardMovementHistoryLegacyDto>> UpsertYardMovementHistoryLegacyAsync(
        UpsertYardMovementHistoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertYardMovementHistoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<YardMovementHistoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        YardMovementHistoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.YardMovementHistoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<YardMovementHistoryLegacyDto>.Failure($"Movimiento de patio #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new YardMovementHistoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.YardMovementHistoryRecords.Add(entity);
        }

        entity.MovementFolio = request.MovementFolio.Trim();
        entity.MovementDateUtc = request.MovementDateUtc;
        entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        entity.OperatorName = request.OperatorName.Trim();
        entity.OriginLocation = request.OriginLocation.Trim();
        entity.DestinationLocation = request.DestinationLocation.Trim();
        entity.ContainerNumber = request.ContainerNumber.Trim();
        entity.MovementType = request.MovementType.Trim().ToUpperInvariant();
        entity.Amount = decimal.Round(request.Amount, 4);
        entity.BusinessUnit = request.BusinessUnit.Trim().ToUpperInvariant();
        entity.Observations = request.Observations.Trim();
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<YardMovementHistoryLegacyDto>.Success(MapYardMovementDto(entity));
    }

    private static TripLogTrackingHistoryLegacyDto MapTripTrackingDto(TripLogTrackingHistoryRecord r) => new(
        r.Id, r.CompanyId, r.ChannelMode, r.BitacoraFolio, r.AssignmentOrderId, r.UnitNumber, r.TrailerNumber,
        r.OperatorName, r.CorridorName, r.ContainerNumber, r.CartaPorteFolio, r.MovementType,
        r.IsCarrierOwned, r.IsLoading, r.IsUnloading, r.HasOrderEvidence, r.IsSettled, r.Status,
        r.OdometerKm, r.RealDepartureUtc, r.RealArrivalUtc);

    private static YardMovementHistoryLegacyDto MapYardMovementDto(YardMovementHistoryRecord r) => new(
        r.Id, r.CompanyId, r.MovementFolio, r.MovementDateUtc, r.UnitNumber, r.OperatorName,
        r.OriginLocation, r.DestinationLocation, r.ContainerNumber, r.MovementType,
        r.Amount, r.BusinessUnit, r.Observations);
}
