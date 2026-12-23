using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<string>> RecordExternalMaintReceptionDateWave11Async(
        int companyId, int workOrderId, DateTime receptionDateUtc, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.WorkOrders
            .Include(w => w.Schedule)
            .FirstOrDefaultAsync(w => w.Id == workOrderId && w.CompanyId == companyId && !w.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Orden de mantenimiento no encontrada.", "WORK_ORDER_NOT_FOUND");

        var sched = order.Schedule?.ScheduledDate ?? receptionDateUtc;
        order.SetSchedule(sched, receptionDateUtc, receptionDateUtc);
        order.UpdateStatus("RECIBIDA_EXTERNO", string.IsNullOrWhiteSpace(user) ? "system" : user);
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Recepcion externa de {order.Folio} registrada el {receptionDateUtc:yyyy-MM-dd}.");
    }
}
