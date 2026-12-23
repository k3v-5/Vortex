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

public partial class FuelDieselService
{
    public async Task<Result<List<SelfConsumptionFuelTransferLegacyDto>>> ListSelfConsumptionFuelTransfersLegacyAsync(
        int companyId,
        string? status = null,
        int? destinationWarehouseId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _context.SelfConsumptionFuelTransferRequestRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (destinationWarehouseId is > 0)
            query = query.Where(x => x.DestinationWarehouseId == destinationWarehouseId.Value);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.RequestDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.RequestDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.RequestDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<SelfConsumptionFuelTransferLegacyDto>>.Success(rows.Select(MapSelfConsumptionTransferDto).ToList());
    }

    public async Task<Result<SelfConsumptionFuelTransferLegacyDto>> UpsertSelfConsumptionFuelTransferLegacyAsync(
        UpsertSelfConsumptionFuelTransferLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSelfConsumptionFuelTransferLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SelfConsumptionFuelTransferLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.RequestFolio.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.SelfConsumptionFuelTransferRequestRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.RequestFolio == folio, ct);

        if (entity == null)
        {
            entity = new SelfConsumptionFuelTransferRequestRecord
            {
                CompanyId = request.CompanyId,
                RequestFolio = folio,
                SourceWarehouseId = request.SourceWarehouseId,
                DestinationWarehouseId = request.DestinationWarehouseId,
                DestinationWarehouseName = request.DestinationWarehouseName.Trim(),
                RequestedLiters = request.RequestedLiters,
                ConfirmedLiters = 0m,
                RequestDateUtc = request.RequestDateUtc,
                Status = "PENDIENTE",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.SelfConsumptionFuelTransferRequestRecords.Add(entity);
        }
        else
        {
            entity.SourceWarehouseId = request.SourceWarehouseId;
            entity.DestinationWarehouseId = request.DestinationWarehouseId;
            entity.DestinationWarehouseName = request.DestinationWarehouseName.Trim();
            entity.RequestedLiters = request.RequestedLiters;
            entity.RequestDateUtc = request.RequestDateUtc;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<SelfConsumptionFuelTransferLegacyDto>.Success(MapSelfConsumptionTransferDto(entity));
    }

    public async Task<Result<SelfConsumptionFuelTransferLegacyDto>> ConfirmSelfConsumptionFuelTransferLegacyAsync(
        ConfirmSelfConsumptionFuelTransferLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ConfirmSelfConsumptionFuelTransferLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SelfConsumptionFuelTransferLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.SelfConsumptionFuelTransferRequestRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RequestId, ct);

        if (entity == null)
            return Result<SelfConsumptionFuelTransferLegacyDto>.Failure(
                "Ocurrió un error al realizar la acción, por favor, contacte al soporte. [ERR_SET_CST]",
                "NOT_FOUND");

        if (entity.Status != "PENDIENTE")
            return Result<SelfConsumptionFuelTransferLegacyDto>.Failure(
                "La solicitud ya fue procesada previamente. [WARN_SET_CST]",
                "ALREADY_PROCESSED");

        var actor = request.User.Trim();
        entity.ConfirmedLiters = request.ConfirmedLiters;
        entity.ConfirmedDateUtc = request.ConfirmedDateUtc;
        entity.Status = "CONFIRMADO";
        entity.ProcessedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<SelfConsumptionFuelTransferLegacyDto>.Success(MapSelfConsumptionTransferDto(entity));
    }

    public async Task<Result<SelfConsumptionFuelTransferLegacyDto>> RejectSelfConsumptionFuelTransferLegacyAsync(
        RejectSelfConsumptionFuelTransferLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.RequestId <= 0)
            return Result<SelfConsumptionFuelTransferLegacyDto>.Failure("Parámetros inválidos.", "VALIDATION_ERROR");

        var entity = await _context.SelfConsumptionFuelTransferRequestRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RequestId, ct);

        if (entity == null)
            return Result<SelfConsumptionFuelTransferLegacyDto>.Failure(
                "Ocurrió un error al realizar la acción, por favor, contacte al soporte. [ERR_SET_RST]",
                "NOT_FOUND");

        if (entity.Status != "PENDIENTE")
            return Result<SelfConsumptionFuelTransferLegacyDto>.Failure(
                "La solicitud ya fue procesada previamente. [WARN_SET_RST]",
                "ALREADY_PROCESSED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.Status = "RECHAZADO";
        entity.ProcessedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<SelfConsumptionFuelTransferLegacyDto>.Success(MapSelfConsumptionTransferDto(entity));
    }

    private static SelfConsumptionFuelTransferLegacyDto MapSelfConsumptionTransferDto(SelfConsumptionFuelTransferRequestRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.RequestFolio,
            x.SourceWarehouseId,
            x.DestinationWarehouseId,
            x.DestinationWarehouseName,
            x.RequestedLiters,
            x.ConfirmedLiters,
            x.RequestDateUtc,
            x.ConfirmedDateUtc,
            x.Status,
            x.ProcessedBy);
}
