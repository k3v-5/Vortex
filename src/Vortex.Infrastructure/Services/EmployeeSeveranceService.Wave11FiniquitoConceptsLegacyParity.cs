using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService
{
    public async Task<Result<IReadOnlyList<SeveranceSettlementItemWave11Dto>>> GetSeveranceSettlementsPickWave11Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var q = _context.EmployeeSeveranceSettlements
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(s => s.EmployeeFullName.Contains(search) || s.SettlementFolio.Contains(search));

        var list = await q
            .OrderByDescending(s => s.TerminationDateUtc)
            .Take(100)
            .Select(s => new SeveranceSettlementItemWave11Dto(
                s.Id, s.SettlementFolio, s.EmployeeId, s.EmployeeNumber, s.EmployeeFullName, s.Status.ToString()))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SeveranceSettlementItemWave11Dto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<SeveranceConceptItemWave11Dto>>> GetSeverancePerceptionConceptsWave11Async(
        int companyId, int? settlementId = null, CancellationToken ct = default)
    {
        var q = _context.EmployeeSeverancePerceptionItems
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (settlementId.HasValue && settlementId.Value > 0)
            q = q.Where(p => p.SeveranceSettlementId == settlementId.Value);

        var list = await q
            .OrderBy(p => p.PerceptionConceptCode)
            .Take(100)
            .Select(p => new SeveranceConceptItemWave11Dto(
                p.Id, p.SeveranceSettlementId, p.PerceptionConceptCode, p.ConceptDescription, p.GrossAmount, p.TaxableAmount))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SeveranceConceptItemWave11Dto>>.Success(list);
    }
}
