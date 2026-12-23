using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<int>> SaveOrDeleteWorkerDeductionWave20Async(
        WorkerDeductionSaveWave20Request request,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.PayrollScheduledDeductions
            .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId
                && d.EmployeeId == request.EmployeeId
                && d.DeductionCode == request.DeductionCode.Trim()
                && !d.IsDeleted, cancellationToken);

        if (request.DeleteExisting)
        {
            if (existing is null)
            {
                return Result<int>.Failure($"Deduccion {request.DeductionCode} no encontrada.");
            }

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = "system";
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<int>.Success(existing.Id);
        }

        if (existing is not null)
        {
            existing.ScheduledPeriodAmount = request.ScheduledPeriodAmount;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = "system";
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<int>.Success(existing.Id);
        }

        var created = new PayrollScheduledDeduction
        {
            CompanyId = request.CompanyId,
            DeductionCode = request.DeductionCode.Trim(),
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber.Trim(),
            EmployeeName = request.EmployeeName.Trim(),
            DeductionType = ScheduledDeductionType.CompanyLoan,
            Description = $"Deduccion {request.DeductionCode.Trim()}",
            TotalDebtAmount = request.ScheduledPeriodAmount * 4m,
            BalanceRemaining = request.ScheduledPeriodAmount * 4m,
            ScheduledPeriodAmount = request.ScheduledPeriodAmount,
            Frequency = "SEMANAL",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.PayrollScheduledDeductions.Add(created);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(created.Id);
    }
}
