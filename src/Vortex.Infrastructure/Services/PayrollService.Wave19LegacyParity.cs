using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<string>> AuthorizeVacationOrWorkerStampingWave19Async(
        VacationOrWorkerStampingWave19Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ActionKind, "VACATION_AUTH", StringComparison.OrdinalIgnoreCase))
        {
            var req = await _dbContext.EmployeeVacationRequests
                .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId
                    && v.Id == (request.VacationRequestId ?? 0)
                    && !v.IsDeleted, cancellationToken);
            if (req is null)
                return Result<string>.Failure($"Solicitud de vacaciones {request.VacationRequestId} no encontrada.");

            req.Status = VacationRequestStatus.AutorizadaRH;
            req.AuthorizedByHR = "system";
            req.AuthorizedByHRAtUtc = DateTime.UtcNow;
            req.UpdatedAtUtc = DateTime.UtcNow;
            req.UpdatedBy = "system";
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<string>.Success($"Vacaciones {req.RequestFolio} autorizadas por RH.");
        }

        _dbContext.WorkerStampingControlRecords.Add(new WorkerStampingControlRecord
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            Folio = $"TIM-TRAB-{request.EmployeeId}",
            ActionKind = request.ActionKind.Trim(),
            NewIntegratedDailySalary = request.NewIntegratedDailySalary ?? 0m,
            Status = "ACTUALIZADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Control de timbrado/SDI actualizado para trabajador {request.EmployeeId}.");
    }
}
