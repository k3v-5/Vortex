using Vortex.Application.Features.AreaTrabajo.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AreaTrabajo.Services;

public interface IAreaTrabajoService
{
    Task<Result<AreaTrabajoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<int>> CreateAsync(CreateAreaTrabajoRequest request, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateAsync(UpdateAreaTrabajoRequest request, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAsync(int id, string currentUser, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<AreaTrabajoDto>>> ListByCompanyAsync(int companyId, CancellationToken cancellationToken = default);
}
