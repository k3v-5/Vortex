using Vortex.Common.Results;
using Vortex.Application.Features.SystemCutover.DTOs;

namespace Vortex.Application.Features.SystemCutover.Services;

public interface ICutoverService
{
    Task<Result<CutoverStatusDto>> GetCutoverStatusAsync(CancellationToken ct = default);
    Task<Result<CutoverStatusDto>> ProcessCutoverAsync(ExecuteCutoverRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<CutoverStatusDto>> RollbackCutoverAsync(RollbackCutoverRequest request, string currentUser, CancellationToken ct = default);
    Task<bool> ShouldInterceptLegacyRouteAsync(CancellationToken ct = default);
}
