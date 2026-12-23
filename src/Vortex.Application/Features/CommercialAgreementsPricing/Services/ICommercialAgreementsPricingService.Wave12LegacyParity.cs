using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Services;

public partial interface ICommercialAgreementsPricingService
{
    Task<Result<IReadOnlyList<ClientDistributorLookupWave12Dto>>> GetClientDistributorRelationsWave12Async(int companyId, int? beneficiaryId = null, CancellationToken ct = default);
}
