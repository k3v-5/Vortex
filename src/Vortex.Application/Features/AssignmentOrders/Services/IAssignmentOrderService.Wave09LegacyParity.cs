using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> BindAgreementToTripBitacoraWave09Async(int companyId, BindAgreementToTripBitacoraWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> LinkBankDepositToTripBitacoraWave09Async(int companyId, LinkDepositToTripBitacoraWave09Request request, string user = "system", CancellationToken ct = default);
}
