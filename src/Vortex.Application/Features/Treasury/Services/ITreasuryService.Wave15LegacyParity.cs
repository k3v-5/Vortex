using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<string>> ReconcileIaveTollTagWave15Async(
        int companyId, ReconcileIaveTollWave15Request request, string user = "system", CancellationToken ct = default);

    Task<Result<string>> AuthorizeOrCancelExpenseClearanceWave15Async(
        int companyId, AuthorizeExpenseClearanceWave15Request request, string user = "system", CancellationToken ct = default);
}
