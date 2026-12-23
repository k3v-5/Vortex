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
    public async Task<Result<IReadOnlyList<SavingsWorkerLookupWave14Dto>>> LookupSavingsWorkersWave14Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _context.EmployeeSavingsAccounts.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            query = query.Where(x => x.EmployeeFullName.Contains(q) || x.AccountNumber.Contains(q) || x.EmployeeRfc.Contains(q));
        }

        var list = await query
            .OrderBy(x => x.EmployeeFullName)
            .Take(200)
            .Select(x => new SavingsWorkerLookupWave14Dto(
                x.Id,
                x.EmployeeId,
                x.AccountNumber,
                x.EmployeeFullName,
                x.TotalAccumulatedSavings,
                x.CurrentOutstandingLoanBalance,
                x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SavingsWorkerLookupWave14Dto>>.Success(list);
    }
}
