using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<string>> DispatchOrAdjustWarehouseStockWave16Async(
        int companyId, WarehouseProductStockDispatchWave16Request request, string user = "system", CancellationToken ct = default)
    {
        if (!request.StockItemId.HasValue || request.StockItemId.Value <= 0)
            return Result<string>.Failure("Debe seleccionar un producto", "PRODUCT_REQUIRED");

        var item = await _dbContext.WarehouseStockItems
            .FirstOrDefaultAsync(x => x.Id == request.StockItemId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (item == null)
            return Result<string>.Failure("Producto no encontrado en almacen.", "STOCK_ITEM_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "REMOVE")
        {
            item.IsActive = false;
        }
        else if (request.Quantity > 0m)
        {
            if (item.CurrentPhysicalStock < request.Quantity)
                return Result<string>.Failure("Existencia insuficiente en almacen.", "INSUFFICIENT_STOCK");
            item.CurrentPhysicalStock -= request.Quantity;
            item.AvailableStock = Math.Max(0m, item.CurrentPhysicalStock - item.ReservedStock);
        }

        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Operacion '{action}' aplicada a {item.ProductCode} (existencia: {item.CurrentPhysicalStock:0.##}).");
    }
}
