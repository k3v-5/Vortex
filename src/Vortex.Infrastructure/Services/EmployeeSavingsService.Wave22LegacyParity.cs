using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<IReadOnlyList<SavingsWorkersRosterWave22ItemDto>>> GetSavingsWorkersRosterWave22Async(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var items = await _context.SavingsLoans
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted)
            .OrderByDescending(l => l.Id)
            .Take(50)
            .Select(l => new SavingsWorkersRosterWave22ItemDto(l.Id, l.LoanFolio, l.EmployeeFullName, l.Status))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SavingsWorkersRosterWave22ItemDto>>.Success(items);
    }
}
