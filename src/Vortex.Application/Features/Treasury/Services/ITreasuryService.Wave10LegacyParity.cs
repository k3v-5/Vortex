using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<string>> EditBankMovementWave10Async(int companyId, EditBankMovementWave10Request request, string user = "system", CancellationToken ct = default);
}
