using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<string>> UpdateProductShelfLocationWave14Async(
        int companyId, UpdateProductLocationWave14Request request, string user = "system", CancellationToken ct = default)
    {
        var item = await _dbContext.WarehouseStockItems
            .FirstOrDefaultAsync(x => x.Id == request.StockItemId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (item == null)
            return Result<string>.Failure("Producto de almacen no encontrado.", "STOCK_ITEM_NOT_FOUND");

        item.Aisle = request.Aisle.Trim();
        item.Rack = request.Rack.Trim();
        item.Shelf = request.Shelf.Trim();
        item.BinLocation = request.BinLocation.Trim();
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Ubicacion {item.Aisle}-{item.Rack}-{item.Shelf} guardada para {item.ProductCode}.");
    }
}
