using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<int>> RegisterCafeteriaUniformOrSchoolConceptWave23Async(
        PayrollCafeteriaUniformSchoolWave23Request request,
        CancellationToken cancellationToken = default)
    {
        var ded = new PayrollScheduledDeduction
        {
            CompanyId = request.CompanyId,
            DeductionCode = request.ConceptKind.Trim(),
            EmployeeId = request.EmployeeId,
            EmployeeNumber = $"EMP-{request.EmployeeId}",
            EmployeeName = request.ConceptKind.Trim(),
            DeductionType = ScheduledDeductionType.UniformsSafetyGear,
            Description = request.ConceptKind.Trim(),
            TotalDebtAmount = request.Amount,
            BalanceRemaining = request.Amount,
            ScheduledPeriodAmount = request.Amount,
            Frequency = "SEMANAL",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.PayrollScheduledDeductions.Add(ded);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(ded.Id);
    }
}
