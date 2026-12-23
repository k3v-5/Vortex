using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AutomatedReportsBi.Services;

public partial interface IAutomatedReportsBiService
{
    Task<Result<IReadOnlyList<UserReportAssignmentWave13Dto>>> ManageUserReportAssignmentWave13Async(
        int companyId, ManageUserReportAssignmentWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<IReadOnlyList<ClientStampingRequirementWave13Dto>>> GetClientStampingRequirementsWave13Async(
        int companyId, string? search = null, CancellationToken ct = default);
}
