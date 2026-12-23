using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<string>> AssignOrRemoveBaseStaffWave12Async(
        int companyId, AssignWorkshopBaseStaffWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.WorkOrders
            .FirstOrDefaultAsync(w => w.Id == request.WorkOrderId && w.CompanyId == companyId && !w.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Ocurrió un error, contacte a soporte", "WORK_ORDER_NOT_FOUND");

        if (request.IsRemove)
        {
            var existing = await _dbContext.WorkOrderTasks
                .FirstOrDefaultAsync(t => t.WorkOrderId == order.Id && t.TaskId == request.TaskId && t.MechanicId == request.MechanicEmployeeId, ct);
            if (existing == null)
                return Result<string>.Failure("Asignacion de personal no encontrada.", "STAFF_ASSIGNMENT_NOT_FOUND");

            _dbContext.WorkOrderTasks.Remove(existing);
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("Personal eliminado.");
        }

        _dbContext.WorkOrderTasks.Add(new Vortex.Domain.Entities.WorkOrderTask(
            order.Id,
            request.TaskId,
            $"Mantenimiento Base ({request.MechanicFullName.Trim()})",
            request.MechanicEmployeeId,
            request.MechanicFullName.Trim(),
            2m));
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Personal asigando.");
    }
}
