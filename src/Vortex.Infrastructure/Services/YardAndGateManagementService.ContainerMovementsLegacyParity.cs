using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public Task<Result<AdvancedYardContainerMovementResponseDto>> SaveAdvancedYardContainerMovementLegacyAsync(
        SaveAdvancedYardContainerMovementDto dto,
        CancellationToken ct = default) =>
        YardContainerMovementLegacyHelper.SaveAsync(_context, dto, ct);

    public Task<Result<AdvancedYardContainerMovementResponseDto>> GetAdvancedYardContainerMovementByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default) =>
        YardContainerMovementLegacyHelper.GetByIdAsync(_context, companyId, id, ct);

    public Task<Result<string>> DeleteAdvancedYardContainerMovementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default) =>
        YardContainerMovementLegacyHelper.DeleteAsync(_context, companyId, id, user, ct);

    public Task<Result<IReadOnlyList<string>>> SearchAdvancedYardContainerMovementLegacyAsync(
        int companyId,
        string prefix,
        CancellationToken ct = default) =>
        YardContainerMovementLegacyHelper.SearchIdsAsync(_context, companyId, prefix, ct);
}
