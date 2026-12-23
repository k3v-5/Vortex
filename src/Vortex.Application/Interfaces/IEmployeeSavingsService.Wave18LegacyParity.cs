using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSavingsService
{
    Task<Result<string>> AuthorizeOrRejectSavingsLoanWave18Async(
        AuthorizeSavingsLoanWave18Request request,
        CancellationToken cancellationToken = default);
}
