using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    Task<Result<string>> RequestPasswordRecoveryOrRegisterWave19Async(
        PasswordRecoveryOrRegisterWave19Request request,
        CancellationToken cancellationToken = default);

    Task<Result<int>> ManageDocumentScaleOrIsoReportWave19Async(
        DocumentScaleIsoWave19Request request,
        CancellationToken cancellationToken = default);
}
