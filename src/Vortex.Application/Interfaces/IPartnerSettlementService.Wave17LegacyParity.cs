using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPartnerSettlementService
{
    Task<Result<decimal>> SettlePartnerOrAllyWave17Async(
        int companyId, PartnerOrAllySettleWave17Request request, string user = "system", CancellationToken ct = default);
}
