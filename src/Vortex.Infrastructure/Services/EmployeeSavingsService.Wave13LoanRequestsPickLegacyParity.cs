using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<IReadOnlyList<SavingsLoanRequestPickWave13Dto>>> GetWorkerSavingsLoanRequestsWave13Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _context.SavingsLoans.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            query = query.Where(x => x.EmployeeFullName.Contains(q) || x.LoanFolio.Contains(q));
        }

        var rows = await query
            .OrderByDescending(x => x.Id)
            .Take(200)
            .Select(x => new SavingsLoanRequestPickWave13Dto(
                x.Id,
                x.LoanFolio,
                x.EmployeeId,
                x.EmployeeFullName,
                x.PrincipalAmount,
                x.TotalAmountPayable,
                x.LoanType))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SavingsLoanRequestPickWave13Dto>>.Success(rows);
    }
}
