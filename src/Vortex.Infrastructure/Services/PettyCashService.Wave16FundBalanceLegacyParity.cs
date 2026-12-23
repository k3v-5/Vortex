using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<IReadOnlyList<PettyCashFundBalanceWave16Dto>>> GetPettyCashFundBalancesWave16Async(
        int companyId, CancellationToken ct = default)
    {
        var funds = await _context.PettyCashFunds.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.FundCode)
            .Take(100)
            .Select(x => new PettyCashFundBalanceWave16Dto(
                x.Id, x.FundCode, x.FundName, x.AssignedLimitAmount, x.CurrentBalance, x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PettyCashFundBalanceWave16Dto>>.Success(funds);
    }
}
