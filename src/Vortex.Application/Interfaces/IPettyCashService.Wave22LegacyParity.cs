using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<string>> ManagePettyCashOrLayoutPrintWave22Async(
        PettyCashLayoutPrintWave22Request request,
        CancellationToken cancellationToken = default);
}
