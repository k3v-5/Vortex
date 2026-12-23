using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IMobileTelephonyService
{
    Task<Result<IReadOnlyList<TelephonyCatalogItemWave13Dto>>> LookupTelephonyCatalogWave13Async(
        int companyId, string catalogKind, string? filter = null, CancellationToken ct = default);

    Task<Result<int>> AssignAccessoriesToTelephonyWave13Async(
        int companyId, AssignTelephonyAccessoriesWave13Request request, string user = "system", CancellationToken ct = default);
}
