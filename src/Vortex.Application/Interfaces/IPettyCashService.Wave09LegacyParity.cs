using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<string>> ConfirmPettyCashDeliveryWave09Async(int companyId, ConfirmPettyCashDeliveryWave09Request request, CancellationToken ct = default);
    Task<Result<string>> ConfirmPettyCashReplenishmentWave09Async(int companyId, ConfirmPettyCashReplenishmentWave09Request request, CancellationToken ct = default);
}
