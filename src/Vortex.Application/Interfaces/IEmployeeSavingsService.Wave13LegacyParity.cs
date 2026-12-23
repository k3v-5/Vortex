using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSavingsService
{
    Task<Result<IReadOnlyList<SavingsLoanRequestPickWave13Dto>>> GetWorkerSavingsLoanRequestsWave13Async(
        int companyId, string? search = null, CancellationToken ct = default);
}
