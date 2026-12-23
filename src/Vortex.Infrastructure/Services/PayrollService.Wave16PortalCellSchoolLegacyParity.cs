using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<string>> ManageWorkerPortalCellOrSchoolWave16Async(
        int companyId, WorkerPortalCellSchoolWave16Request request, string user = "system", CancellationToken ct = default)
    {
        var emp = await _dbContext.Employees
            .FirstOrDefaultAsync(x => x.Id == request.EmployeeId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (emp == null)
            return Result<string>.Failure("Trabajador no encontrado para la empresa.", "EMPLOYEE_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "CELL" && request.WorkCellId.HasValue)
        {
            var cell = await _dbContext.OperationalWorkCells
                .FirstOrDefaultAsync(x => x.Id == request.WorkCellId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (cell == null)
                return Result<string>.Failure("Celula operativa no encontrada.", "WORK_CELL_NOT_FOUND");
            cell.TargetDriversCapacity += 1;
            cell.UpdatedAtUtc = DateTime.UtcNow;
            cell.UpdatedBy = user;
        }
        else if (action == "SCHOOL")
        {
            emp.SetStatus("ESCUELITA", user);
        }
        else
        {
            emp.SetStatus("PORTAL_ACTIVO", user);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Registro '{action}' actualizado para trabajador {emp.EmployeeNumber}.");
    }
}
