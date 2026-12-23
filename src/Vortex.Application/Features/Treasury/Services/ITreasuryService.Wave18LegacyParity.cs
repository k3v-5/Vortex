using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<string>> ManageUserBankAccountPermissionOrReconcileWave18Async(
        UserBankAccountPermissionWave18Request request,
        bool isReconciliationProcess,
        CancellationToken cancellationToken = default);
}
