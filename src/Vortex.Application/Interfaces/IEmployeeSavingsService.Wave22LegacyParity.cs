using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSavingsService
{
    Task<Result<IReadOnlyList<SavingsWorkersRosterWave22ItemDto>>> GetSavingsWorkersRosterWave22Async(
        int companyId,
        CancellationToken cancellationToken = default);
}
