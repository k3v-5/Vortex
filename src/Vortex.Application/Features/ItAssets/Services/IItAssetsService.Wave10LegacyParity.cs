using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ItAssets.Services;

public partial interface IItAssetsService
{
    Task<Result<IReadOnlyList<ComputerAssignmentItemWave10Dto>>> GetComputerAssignmentsWave10Async(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<string>> SaveAssignedAccessoriesWave10Async(int companyId, AssignItAccessoriesWave10Request request, string user = "system", CancellationToken ct = default);
}
