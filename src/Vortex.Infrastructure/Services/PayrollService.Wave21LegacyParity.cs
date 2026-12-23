using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<int>> RegisterBonusMooringOrUnionSupportWave21Async(
        PayrollBonusMooringUnionWave21Request request,
        CancellationToken cancellationToken = default)
    {
        var item = new PayrollScheduledDeduction
        {
            CompanyId = request.CompanyId,
            DeductionCode = request.ConceptCode.Trim(),
            EmployeeId = request.EmployeeId,
            EmployeeNumber = $"EMP-{request.EmployeeId}",
            EmployeeName = request.MovementKind.Trim(),
            DeductionType = ScheduledDeductionType.AnnualUnionDues,
            Description = request.MovementKind.Trim(),
            TotalDebtAmount = request.Amount,
            BalanceRemaining = request.SuspendSupport ? 0m : request.Amount,
            ScheduledPeriodAmount = request.Amount,
            Frequency = request.SuspendSupport ? "SUSPENDIDO" : "SEMANAL",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.PayrollScheduledDeductions.Add(item);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(item.Id);
    }
}
