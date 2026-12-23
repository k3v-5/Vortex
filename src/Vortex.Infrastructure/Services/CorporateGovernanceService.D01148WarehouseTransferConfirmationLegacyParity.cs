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

public partial class CorporateGovernanceService
{
    public async Task<Result<InterWarehouseTransferQueryResultLegacyDto>> QueryInterWarehouseTransfersLegacyAsync(
        int companyId,
        int? destinationWarehouseId = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.InterWarehouseTransferConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (destinationWarehouseId is > 0)
            query = query.Where(x => x.DestinationWarehouseId == destinationWarehouseId.Value);

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? "PENDIENTE" : status.Trim().ToUpperInvariant();
        query = query.Where(x => x.Status == normalizedStatus);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.TransferDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.TransferDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.TransferDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);

        // Legacy parity (brwConfirmarTraspasoAlmacen.aspx.cs L100-110): columns 6,7,9 hidden when CONFIRMADOS
        var showConfirmCols = !string.Equals(normalizedStatus, "CONFIRMADOS", StringComparison.OrdinalIgnoreCase);

        return Result<InterWarehouseTransferQueryResultLegacyDto>.Success(
            new InterWarehouseTransferQueryResultLegacyDto(rows.Select(MapInterWarehouseTransferDto).ToList(), showConfirmCols));
    }

    public async Task<Result<InterWarehouseTransferLegacyDto>> UpsertInterWarehouseTransferLegacyAsync(
        UpsertInterWarehouseTransferLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertInterWarehouseTransferLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<InterWarehouseTransferLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.TransferFolio.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.InterWarehouseTransferConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TransferFolio == folio, ct);

        if (entity == null)
        {
            entity = new InterWarehouseTransferConfirmationRecord
            {
                CompanyId = request.CompanyId,
                TransferFolio = folio,
                SourceWarehouseId = request.SourceWarehouseId,
                DestinationWarehouseId = request.DestinationWarehouseId,
                DestinationWarehouseName = request.DestinationWarehouseName.Trim(),
                ProductName = request.ProductName.Trim(),
                SentQuantity = request.SentQuantity,
                ConfirmedQuantity = 0m,
                TransferDateUtc = request.TransferDateUtc,
                Status = "PENDIENTE",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.InterWarehouseTransferConfirmationRecords.Add(entity);
        }
        else
        {
            entity.SourceWarehouseId = request.SourceWarehouseId;
            entity.DestinationWarehouseId = request.DestinationWarehouseId;
            entity.DestinationWarehouseName = request.DestinationWarehouseName.Trim();
            entity.ProductName = request.ProductName.Trim();
            entity.SentQuantity = request.SentQuantity;
            entity.TransferDateUtc = request.TransferDateUtc;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<InterWarehouseTransferLegacyDto>.Success(MapInterWarehouseTransferDto(entity));
    }

    public async Task<Result<InterWarehouseTransferLegacyDto>> ConfirmInterWarehouseTransferLegacyAsync(
        ConfirmInterWarehouseTransferLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ConfirmInterWarehouseTransferLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<InterWarehouseTransferLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.InterWarehouseTransferConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.TransferId, ct);

        if (entity == null)
            return Result<InterWarehouseTransferLegacyDto>.Failure("Traspaso no generado. contacte a soporte por favor.", "NOT_FOUND");

        entity.ConfirmedQuantity = request.ConfirmedQuantity;
        entity.ConfirmedDateUtc = request.ConfirmedDateUtc;
        entity.Status = "CONFIRMADOS";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<InterWarehouseTransferLegacyDto>.Success(MapInterWarehouseTransferDto(entity));
    }

    public async Task<Result<bool>> CancelInterWarehouseTransferLegacyAsync(
        int companyId,
        int transferId,
        string user,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var entity = await _dbContext.InterWarehouseTransferConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.Id == transferId, ct);

        if (entity == null)
            return Result<bool>.Failure("Cancelación no generada. contacte a soporte por favor.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.Status = "CANCELADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static InterWarehouseTransferLegacyDto MapInterWarehouseTransferDto(InterWarehouseTransferConfirmationRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.TransferFolio,
            x.SourceWarehouseId,
            x.DestinationWarehouseId,
            x.DestinationWarehouseName,
            x.ProductName,
            x.SentQuantity,
            x.ConfirmedQuantity,
            x.TransferDateUtc,
            x.ConfirmedDateUtc,
            x.Status);
}
