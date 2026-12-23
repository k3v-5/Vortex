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
    public async Task<Result<IReadOnlyList<ClientDistributorLookupWave12Dto>>> GetClientDistributorRelationsWave12Async(
        int companyId, int? beneficiaryId = null, CancellationToken ct = default)
    {
        var q = _dbContext.BeneficiaryDistributorRelations
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (beneficiaryId.HasValue && beneficiaryId.Value > 0)
            q = q.Where(d => d.BeneficiaryId == beneficiaryId.Value);

        var list = await q
            .OrderBy(d => d.DistributorCode)
            .Take(100)
            .Select(d => new ClientDistributorLookupWave12Dto(
                d.Id, d.BeneficiaryId, d.DistributorCode, d.CommercialZone, d.CommissionRatePercent))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ClientDistributorLookupWave12Dto>>.Success(list);
    }
}
