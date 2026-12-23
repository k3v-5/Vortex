using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<IReadOnlyList<PendingAgreementAuthRowWave07Dto>>> GetPendingAgreementsToAuthorizeWave07Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.CustomerCommercialAgreements.AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.AuthorizedBy == null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(a => a.AgreementFolio.ToLower().Contains(term) || a.CustomerName.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(a => a.Id).Take(300)
            .Select(a => new PendingAgreementAuthRowWave07Dto(
                a.Id, a.AgreementFolio, a.CustomerName, a.CustomerRfc, a.Currency, a.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PendingAgreementAuthRowWave07Dto>>.Success(rows);
    }
}
