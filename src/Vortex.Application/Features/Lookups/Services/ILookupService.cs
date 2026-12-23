using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Lookups.Services;

public interface ILookupService
{
    Task<Result<IReadOnlyList<LookupItemDto>>> SearchAsync(LookupQueryRequest request, CancellationToken cancellationToken = default);
    Task<Result<LookupMetadataDto>> GetMetadataAsync(string lookupKey, CancellationToken cancellationToken = default);
    IReadOnlyList<string> GetAvailableLookupKeys();
}
