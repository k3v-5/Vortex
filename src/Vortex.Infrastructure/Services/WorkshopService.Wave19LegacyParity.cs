using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<WarehousePreventiveDieselReportWave19Dto>> GetWarehousePreventiveAndDieselReportWave19Async(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var stockCount = await _dbContext.WarehouseStockItems
            .AsNoTracking()
            .CountAsync(w => w.CompanyId == companyId && !w.IsDeleted, cancellationToken);

        var preventiveCount = await _dbContext.WorkOrders
            .AsNoTracking()
            .CountAsync(w => w.CompanyId == companyId && w.OrderType == "PREVENTIVO" && !w.IsDeleted, cancellationToken);

        var dieselCount = await _dbContext.DieselFuelVouchers
            .AsNoTracking()
            .CountAsync(d => d.CompanyId == companyId && !d.IsDeleted, cancellationToken);

        return Result<WarehousePreventiveDieselReportWave19Dto>.Success(
            new WarehousePreventiveDieselReportWave19Dto(stockCount, preventiveCount, dieselCount));
    }
}
