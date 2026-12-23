using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<IReadOnlyList<WorkerSalaryLayoutItemWave09Dto>>> GetStagedWorkerSalaryLayoutsWave09Async(
        int companyId, CancellationToken ct = default)
    {
        var rows = await _dbContext.PayrollReceipts
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .OrderByDescending(r => r.ReceiptDate)
            .Take(100)
            .Select(r => new WorkerSalaryLayoutItemWave09Dto(
                r.EmployeeId, r.EmployeeNumber, r.EmployeeName, r.JobTitle, r.DailySalary, r.Folio))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkerSalaryLayoutItemWave09Dto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<string>>> GetIncidenceAuthorizerEmailsWave09Async(
        int companyId, CancellationToken ct = default)
    {
        var emails = await _dbContext.Employees
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && e.Status == "ACTIVO" && e.Email != "")
            .OrderBy(e => e.FullName)
            .Take(50)
            .Select(e => e.Email)
            .ToListAsync(ct);

        return Result<IReadOnlyList<string>>.Success(emails);
    }
}
