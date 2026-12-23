using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<ManualBankReconciliationWave09Response>> ManualBankReconcileMovementWave09Async(int companyId, ManualBankReconciliationWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<int>> AttachDirectDepositEvidenceWave09Async(int companyId, AttachDirectDepositEvidenceWave09Request request, string user = "system", CancellationToken ct = default);
}
