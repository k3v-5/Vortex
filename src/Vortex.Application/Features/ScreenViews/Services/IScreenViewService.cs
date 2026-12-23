using Vortex.Application.Features.ScreenViews.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ScreenViews.Services;

public interface IScreenViewService
{
    Task<Result<ScreenViewDto>> GetViewConfigurationAsync(string screenKey, int companyId, CancellationToken cancellationToken = default);
    Task<Result<int>> UpdateViewConfigurationAsync(SaveScreenViewRequest request, string currentUser, CancellationToken cancellationToken = default);
}
