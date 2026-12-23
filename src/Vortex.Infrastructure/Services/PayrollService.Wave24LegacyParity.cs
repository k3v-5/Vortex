using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<int>> ManagePayrollTablesSeveranceOrTreasuryWave24Async(
        PayrollSeveranceTablesTreasuryWave24Request request,
        CancellationToken cancellationToken = default)
    {
        var ded = new PayrollScheduledDeduction
        {
            CompanyId = request.CompanyId,
            DeductionCode = request.ConceptCode.Trim(),
            EmployeeId = request.EmployeeId,
            EmployeeNumber = $"EMP-{request.EmployeeId}",
            EmployeeName = request.ModuleKind.Trim(),
            DeductionType = ScheduledDeductionType.AnnualOperationalRetention,
            Description = request.ModuleKind.Trim(),
            TotalDebtAmount = request.AmountOrRate,
            BalanceRemaining = request.AmountOrRate,
            ScheduledPeriodAmount = request.AmountOrRate,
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
