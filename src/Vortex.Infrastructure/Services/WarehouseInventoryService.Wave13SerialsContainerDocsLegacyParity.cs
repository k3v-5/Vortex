using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<int>> RegisterTempSerialOutboundWave13Async(
        int companyId, SerialOutboundTempWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var stock = await _dbContext.WarehouseStockItems
            .FirstOrDefaultAsync(x =>
                x.CompanyId == companyId &&
                x.WarehouseStoreId == request.WarehouseStoreId &&
                x.ProductCode == request.ProductCode.Trim() &&
                !x.IsDeleted, ct);

        if (stock == null)
            return Result<int>.Failure("Producto no encontrado en inventario de almacen.", "STOCK_ITEM_NOT_FOUND");

        var qty = request.SerialNumbers.Count;
        if (stock.CurrentPhysicalStock < qty)
            return Result<int>.Failure("Existencia insuficiente en almacen para los numeros de serie solicitados.", "INSUFFICIENT_STOCK");

        var prev = stock.CurrentPhysicalStock;
        stock.CurrentPhysicalStock -= qty;
        stock.AvailableStock = System.Math.Max(0m, stock.CurrentPhysicalStock - stock.ReservedStock);
        stock.LastMovementAtUtc = DateTime.UtcNow;
        stock.UpdatedAtUtc = DateTime.UtcNow;
        stock.UpdatedBy = user;

        var dispatch = new WarehouseOutboundDispatch
        {
            CompanyId = companyId,
            WarehouseStoreId = request.WarehouseStoreId,
            DispatchFolio = $"SAL-SER-{DateTime.UtcNow:yyyyMMddHHmmss}",
            TransferTrackingToken = request.TrackingToken.Trim(),
            RequestedByEmployeeName = user,
            DispatchedByEmployeeName = user,
            DispatchDateUtc = DateTime.UtcNow,
            TotalCostValue = decimal.Round(qty * stock.AverageUnitCost, 2),
            Notes = string.Join(",", request.SerialNumbers),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        dispatch.Items.Add(new WarehouseOutboundItem
        {
            ProductCode = stock.ProductCode,
            Description = stock.Description,
            UnitOfMeasure = stock.UnitOfMeasure,
            QuantityDispatched = qty,
            UnitCost = stock.AverageUnitCost,
            TotalCost = decimal.Round(qty * stock.AverageUnitCost, 2),
            PreviousStock = prev,
            PostStock = stock.CurrentPhysicalStock,
            SourceShelfLocation = stock.BinLocation
        });
        _dbContext.WarehouseOutboundDispatches.Add(dispatch);
        await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success((int)dispatch.Id);
    }

    public async Task<Result<int>> AttachContainerDocumentWave13Async(
        int companyId, RegisterTypedAttachmentWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "CONTENEDOR",
            EntityId = request.EntityId.ToString(),
            Folio = request.Folio?.Trim() ?? $"CNT-{request.EntityId}",
            DocumentCategory = "InventarioContenedores",
            DocumentTypeName = request.DocumentTypeName.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = System.IO.Path.GetExtension(request.FileName.Trim()),
            FilePath = $"/attachments/containers/{request.EntityId}/{request.FileName.Trim()}",
            ExpirationDate = request.ExpirationDateUtc,
            Notes = request.Notes?.Trim() ?? string.Empty,
            ValidationStatus = "Validado",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.DigitalAttachmentRecords.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }
}
