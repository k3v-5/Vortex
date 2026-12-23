using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Browsers.Services;

public interface IBrowserService
{
    Task<Result<PagedResult<IDictionary<string, object?>>>> QueryAsync(
        BrowserQueryRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<BrowserMetadataDto>> GetMetadataAsync(
        string browserKey,
        CancellationToken cancellationToken = default);

    IReadOnlyList<string> GetAvailableBrowserKeys();
}
