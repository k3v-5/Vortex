using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<decimal>> RemoveProductStockQuantityWave09Async(
        long companyId, RemoveWarehouseProductStockWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var item = await _dbContext.WarehouseStockItems
            .FirstOrDefaultAsync(i => i.Id == request.StockItemId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (item == null)
            return Result<decimal>.Failure("Producto de almacen no encontrado.", "STOCK_NOT_FOUND");

        if (item.AvailableStock < request.QuantityToRemove)
            return Result<decimal>.Failure("Existencia disponible insuficiente para retirar del almacen.", "INSUFFICIENT_STOCK");

        item.CurrentPhysicalStock = Math.Max(0m, item.CurrentPhysicalStock - request.QuantityToRemove);
        item.AvailableStock = Math.Max(0m, item.AvailableStock - request.QuantityToRemove);
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<decimal>.Success(item.AvailableStock);
    }
}
