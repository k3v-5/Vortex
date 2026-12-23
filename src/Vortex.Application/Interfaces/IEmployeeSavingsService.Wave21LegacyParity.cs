using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSavingsService
{
    Task<Result<int>> EnrollWorkerOrRecordContributionWave21Async(
        SavingsFundWorkerContributionWave21Request request,
        CancellationToken cancellationToken = default);
}
