using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<string>> AssignOrRemoveTaskWorkerWave14Async(
        int companyId, AssignWorkshopTaskWorkerWave14Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.WorkOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.WorkOrderId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Orden de mantenimiento no encontrada.", "WORK_ORDER_NOT_FOUND");

        if (request.IsRemove)
        {
            var existing = await _dbContext.WorkOrderTasks
                .FirstOrDefaultAsync(x => x.WorkOrderId == order.Id && x.TaskId == request.TaskId && x.MechanicId == request.WorkerEmployeeId, ct);
            if (existing == null)
                return Result<string>.Failure("Asignacion de trabajador en tarea no encontrada.", "TASK_WORKER_NOT_FOUND");

            _dbContext.WorkOrderTasks.Remove(existing);
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("Trabajador eliminado de la tarea.");
        }

        _dbContext.WorkOrderTasks.Add(new WorkOrderTask(
            order.Id,
            request.TaskId,
            $"Tarea Taller #{request.TaskId}",
            request.WorkerEmployeeId,
            request.WorkerFullName.Trim(),
            1m));
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Trabajador {request.WorkerFullName.Trim()} asignado a tarea {request.TaskId}.");
    }

    public async Task<Result<string>> AssignOrClearRequisitionReceiverWave14Async(
        int companyId, AssignRequisitionReceiverWave14Request request, string user = "system", CancellationToken ct = default)
    {
        var req = await _dbContext.WorkOrderPartRequisitions
            .FirstOrDefaultAsync(x => x.Id == request.RequisitionId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (req == null)
            return Result<string>.Failure("Requisicion de taller no encontrada.", "REQUISITION_NOT_FOUND");

        req.DispatchedBy = request.ClearAssignment ? string.Empty : request.ReceiverName.Trim();
        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success(
            request.ClearAssignment
                ? $"Receptor removido de requisicion {req.Id}."
                : $"Receptor {req.DispatchedBy} asignado a requisicion {req.Id}.");
    }
}
