using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<IReadOnlyList<FulfillmentWarehouseOptionDto>>> ListFulfillmentWarehousesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<FulfillmentWarehouseOptionDto>>.Failure("Empresa requerida.");

        var masters = await _dbContext.WarehouseMasters.IgnoreQueryFilters().AsNoTracking()
            .Where(w => !w.IsDeleted && w.CompanyId == companyId && w.IsActive)
            .OrderBy(w => w.Name)
            .Select(w => new FulfillmentWarehouseOptionDto(w.Id, w.WarehouseCode, w.Name))
            .ToListAsync(ct);

        if (masters.Count > 0)
            return Result<IReadOnlyList<FulfillmentWarehouseOptionDto>>.Success(masters);

        var locations = await _dbContext.WarehouseLocations.IgnoreQueryFilters().AsNoTracking()
            .Where(w => !w.IsDeleted && w.CompanyId == companyId)
            .OrderBy(w => w.WarehouseName)
            .Select(w => new FulfillmentWarehouseOptionDto(w.Id, w.WarehouseCode, w.WarehouseName))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FulfillmentWarehouseOptionDto>>.Success(locations);
    }

    public async Task<Result<RequisitionFulfillmentDetailDto>> GetRequisitionFulfillmentDetailLegacyAsync(
        int companyId,
        int requisitionId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RequisitionFulfillmentDetailDto>.Failure("Empresa requerida.");

        var req = await _dbContext.SupplyRequisitions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == requisitionId, ct);

        if (req is null)
            return Result<RequisitionFulfillmentDetailDto>.Failure("Requisición no encontrada.");

        return Result<RequisitionFulfillmentDetailDto>.Success(await BuildFulfillmentDetailAsync(companyId, req, ct));
    }

    public async Task<Result<RequisitionFulfillmentItemDto>> AuthorizeRequisitionItemFulfillmentLegacyAsync(
        int companyId,
        AuthorizeRequisitionItemFulfillmentRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RequisitionFulfillmentItemDto>.Failure("Empresa requerida.");

        var item = await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == request.RequisitionItemId, ct);
        if (item is null)
            return Result<RequisitionFulfillmentItemDto>.Failure("Partida de requisición no encontrada.");

        if (item.Status == "CANCELADO")
            return Result<RequisitionFulfillmentItemDto>.Failure("No se puede autorizar una partida cancelada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        item.Status = "AUTORIZADO";
        item.UpdatedBy = actor;
        item.UpdatedAtUtc = now;

        var ext = await _dbContext.SupplyRequisitionItemLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionItemId == item.Id, ct);
        if (ext is not null)
        {
            if (!string.IsNullOrWhiteSpace(request.Comments))
                ext.Observations = request.Comments.Trim().ToUpperInvariant();
            ext.Status = "AUTORIZADO";
            ext.UpdatedBy = actor;
            ext.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);

        var stockInfo = await ResolveFulfillmentStockInfoAsync(companyId, item, ext?.WarehouseId ?? 0, ct);
        return Result<RequisitionFulfillmentItemDto>.Success(MapFulfillmentItemDto(item, ext, stockInfo));
    }

    public async Task<Result<string>> CancelRequisitionItemFulfillmentLegacyAsync(
        int companyId,
        int requisitionItemId,
        string? comments,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var item = await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == requisitionItemId, ct);
        if (item is null)
            return Result<string>.Failure("Partida de requisición no encontrada.");

        if (item.QuantityDispensed > 0m || item.Status == "SURTIDO")
            return Result<string>.Failure("No se puede cancelar una partida que ya tiene surtido parcial o total.");

        var reqExt = await _dbContext.SupplyRequisitionLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionId == item.RequisitionId, ct);
        if (reqExt?.LinkedToQuote == true)
            return Result<string>.Failure("No se puede eliminar. El detalle se está usando en una requisición de cotización.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        item.IsDeleted = true;
        item.Status = "CANCELADO";
        item.DeletedAtUtc = now;
        item.DeletedBy = actor;
        item.UpdatedAtUtc = now;
        item.UpdatedBy = actor;
        if (!string.IsNullOrWhiteSpace(comments))
            item.Notes = comments.Trim().ToUpperInvariant();

        var ext = await _dbContext.SupplyRequisitionItemLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionItemId == item.Id, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.Status = "CANCELADO";
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
            if (!string.IsNullOrWhiteSpace(comments))
                ext.Observations = comments.Trim().ToUpperInvariant();
        }

        await _dbContext.SaveChangesAsync(ct);

        var req = await _dbContext.SupplyRequisitions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == item.RequisitionId, ct);
        if (req is not null)
        {
            await RecalculateRequisitionTotalAsync(req, ct);
            await SyncRequisitionFulfillmentHeaderStatusAsync(companyId, req, actor, ct);
        }

        return Result<string>.Success($"El registro {item.Id} fue Cancelado.");
    }

    public async Task<Result<DispatchRequisitionItemResultDto>> DispatchRequisitionItemLegacyAsync(
        int companyId,
        DispatchRequisitionItemRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DispatchRequisitionItemResultDto>.Failure("Empresa requerida.");
        if (request.QuantityToDispatch <= 0m)
            return Result<DispatchRequisitionItemResultDto>.Failure("La cantidad a surtir debe ser mayor a cero.");

        var req = await _dbContext.SupplyRequisitions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.RequisitionId, ct);
        if (req is null)
            return Result<DispatchRequisitionItemResultDto>.Failure("Requisición no encontrada.");
        if (req.Status == "CANCELADA")
            return Result<DispatchRequisitionItemResultDto>.Failure("No se puede surtir una requisición cancelada.");

        var item = await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == request.RequisitionItemId && i.RequisitionId == req.Id, ct);
        if (item is null)
            return Result<DispatchRequisitionItemResultDto>.Failure("Partida de requisición no encontrada.");
        if (item.Status == "CANCELADO")
            return Result<DispatchRequisitionItemResultDto>.Failure("No se puede surtir una partida cancelada.");

        var warehouseName = await ResolveWarehouseNameAsync(companyId, request.WarehouseId, ct);
        if (warehouseName is null)
            return Result<DispatchRequisitionItemResultDto>.Failure($"Almacén #{request.WarehouseId} no encontrado.");

        var pending = Math.Max(0m, item.QuantityRequested - item.QuantityDispensed);
        var stockInfo = await ResolveFulfillmentStockInfoAsync(companyId, item, request.WarehouseId, ct);

        if (request.QuantityToDispatch > pending || (stockInfo.HasInventoryRecord && request.QuantityToDispatch > stockInfo.AvailableStock))
            return Result<DispatchRequisitionItemResultDto>.Failure("La Cantidad a Surtir Excede la Cantidad Solicitada o en Existencia.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var serialCsv = request.SerialNumbersCsv?.Trim() ?? string.Empty;
        RequisitionFulfillmentStagingRecord? staging = null;
        if (stockInfo.RequiresSerialTracking)
        {
            if (!string.IsNullOrWhiteSpace(request.StagingToken))
            {
                staging = await _dbContext.RequisitionFulfillmentStagingRecords
                    .FirstOrDefaultAsync(s =>
                        s.CompanyId == companyId &&
                        s.RequisitionId == req.Id &&
                        s.RequisitionItemId == item.Id &&
                        s.StagingToken == request.StagingToken.Trim() &&
                        !s.IsDeleted && !s.IsConsumed, ct);
                if (string.IsNullOrWhiteSpace(serialCsv) && staging is not null)
                    serialCsv = staging.SerialNumbersCsv;
            }

            if (string.IsNullOrWhiteSpace(serialCsv))
            {
                var token = $"{now:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..32];
                _dbContext.RequisitionFulfillmentStagingRecords.Add(new RequisitionFulfillmentStagingRecord
                {
                    CompanyId = companyId,
                    RequisitionId = req.Id,
                    RequisitionItemId = item.Id,
                    WarehouseId = request.WarehouseId,
                    StagingToken = token,
                    QuantityToDispatch = request.QuantityToDispatch,
                    RequiresSerialCapture = true,
                    SerialNumbersCsv = string.Empty,
                    IsConsumed = false,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                });
                await _dbContext.SaveChangesAsync(ct);

                return Result<DispatchRequisitionItemResultDto>.Success(
                    new DispatchRequisitionItemResultDto(true, token, "Captura de números de serie requerida antes de surtir.", null, null));
            }
        }

        var unitPrice = item.EstimatedUnitPrice > 0m ? item.EstimatedUnitPrice : stockInfo.UnitCost;
        var dispatch = await ExecuteFulfillmentDispatchAsync(
            companyId, req, item, request, warehouseName, serialCsv, unitPrice, staging, actor, now, ct);

        var detail = await BuildFulfillmentDetailAsync(companyId, req, ct);
        return Result<DispatchRequisitionItemResultDto>.Success(
            new DispatchRequisitionItemResultDto(false, staging?.StagingToken, "Partida surtida correctamente.", dispatch, detail));
    }
}
