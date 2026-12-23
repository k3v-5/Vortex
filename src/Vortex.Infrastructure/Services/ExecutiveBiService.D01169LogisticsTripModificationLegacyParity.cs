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

public partial class ExecutiveBiService
{
    public async Task<Result<List<LogisticsTripModificationLegacyDto>>> QueryLogisticsTripModificationsLegacyAsync(
        int companyId,
        string? search = null,
        string? tripStatus = null,
        bool? onlyInvoiced = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<LogisticsTripModificationLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.LogisticsTripModificationLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(tripStatus))
        {
            var st = tripStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.TripStatus == st);
        }

        if (onlyInvoiced.HasValue)
            query = query.Where(x => x.IsInvoiced == onlyInvoiced.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.CartaPorteFolio.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.BitacoraNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.UnitEconomicNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.OperatorName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var items = await query.OrderByDescending(x => x.TripId).ToListAsync(ct);
        return Result<List<LogisticsTripModificationLegacyDto>>.Success(items.Select(MapTripModDto).ToList());
    }

    public async Task<Result<LogisticsTripModificationLegacyDto>> UpsertLogisticsTripTrackingLegacyAsync(
        UpsertLogisticsTripTrackingLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertLogisticsTripTrackingLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LogisticsTripModificationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.LogisticsTripModificationLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

        if (entity == null)
        {
            entity = new LogisticsTripModificationLegacyRecord
            {
                CompanyId = request.CompanyId,
                TripId = request.TripId,
                AssignmentId = request.AssignmentId,
                OrderId = request.OrderId,
                BitacoraNumber = request.BitacoraNumber.Trim(),
                CartaPorteFolio = request.CartaPorteFolio.Trim().ToUpperInvariant(),
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                OperatorName = request.OperatorName.Trim(),
                OriginName = request.OriginName.Trim(),
                DestinationName = request.DestinationName.Trim(),
                TripStatus = request.TripStatus.Trim().ToUpperInvariant(),
                IsInvoiced = request.IsInvoiced,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.LogisticsTripModificationLegacyRecords.Add(entity);
        }
        else
        {
            entity.AssignmentId = request.AssignmentId;
            entity.OrderId = request.OrderId;
            entity.BitacoraNumber = request.BitacoraNumber.Trim();
            entity.CartaPorteFolio = request.CartaPorteFolio.Trim().ToUpperInvariant();
            entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant();
            entity.OperatorName = request.OperatorName.Trim();
            entity.OriginName = request.OriginName.Trim();
            entity.DestinationName = request.DestinationName.Trim();
            entity.TripStatus = request.TripStatus.Trim().ToUpperInvariant();
            entity.IsInvoiced = request.IsInvoiced;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<LogisticsTripModificationLegacyDto>.Success(MapTripModDto(entity));
    }

    public async Task<Result<LogisticsTripModificationLegacyDto>> ReopenLogisticsTripLegacyAsync(
        ReopenLogisticsTripLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ReopenLogisticsTripLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LogisticsTripModificationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _dbContext.LogisticsTripModificationLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

        if (entity == null)
            return Result<LogisticsTripModificationLegacyDto>.Failure("No se encontró el viaje especificado para reapertura.", "NOT_FOUND");

        // Legacy stp_ModificaViaje_ReabrirViaje returns -2 when the trip is already invoiced.
        if (entity.IsInvoiced)
            return Result<LogisticsTripModificationLegacyDto>.Failure(
                "El viaje ha sido facturado, por lo que no es posible reabrirlo.",
                "TRIP_ALREADY_INVOICED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.TripStatus = "REABIERTO";
        entity.ReopenCount += 1;
        entity.LastActionComments = string.IsNullOrWhiteSpace(request.Comments) ? "Reapertura de viaje ejecutada." : request.Comments.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<LogisticsTripModificationLegacyDto>.Success(MapTripModDto(entity));
    }

    public async Task<Result<LogisticsTripModificationLegacyDto>> UpdatePermisionarioEquipmentLegacyAsync(
        UpdatePermisionarioEquipmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdatePermisionarioEquipmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LogisticsTripModificationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _dbContext.LogisticsTripModificationLegacyRecords
            .FirstOrDefaultAsync(
                x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AssignmentId == request.AssignmentId && x.OrderId == request.OrderId,
                ct);

        if (entity == null)
            return Result<LogisticsTripModificationLegacyDto>.Failure("No se encontró la asignación/pedido logística para relevar equipo.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.PermisionarioOperatorName = request.PermisionarioOperatorName.Trim();
        entity.PermisionarioUnitCode = request.PermisionarioUnitCode.Trim().ToUpperInvariant();
        entity.PermisionarioTrailer1Code = request.PermisionarioTrailer1Code.Trim().ToUpperInvariant();
        entity.PermisionarioTrailer2Code = request.PermisionarioTrailer2Code.Trim().ToUpperInvariant();
        entity.LastActionComments = request.Comments.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<LogisticsTripModificationLegacyDto>.Success(MapTripModDto(entity));
    }

    private static LogisticsTripModificationLegacyDto MapTripModDto(LogisticsTripModificationLegacyRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.TripId,
            e.AssignmentId,
            e.OrderId,
            e.BitacoraNumber,
            e.CartaPorteFolio,
            e.UnitEconomicNumber,
            e.OperatorName,
            e.OriginName,
            e.DestinationName,
            e.TripStatus,
            e.IsInvoiced,
            e.ReopenCount,
            e.PermisionarioOperatorName,
            e.PermisionarioUnitCode,
            e.PermisionarioTrailer1Code,
            e.PermisionarioTrailer2Code,
            e.LastActionComments);
}
