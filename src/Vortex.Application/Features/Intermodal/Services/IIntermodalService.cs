using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Intermodal.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Intermodal.Services;

public interface IIntermodalService
{

    Task<IReadOnlyList<IntermodalContainerDto>> GetContainersAsync(string? status, CancellationToken ct = default);
    Task<Result<IntermodalContainerDto>> GetContainerByIdAsync(int id, CancellationToken ct = default);
    Task<Result<IntermodalContainerDto>> CreateOrUpdateContainerAsync(int? id, CreateOrUpdateContainerPayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<ForeignUnitInterchangeDto>> GetForeignUnitsAsync(string? status, CancellationToken ct = default);
    Task<Result<ForeignUnitInterchangeDto>> GetForeignUnitByIdAsync(int id, CancellationToken ct = default);
    Task<Result<ForeignUnitInterchangeDto>> CreateOrUpdateForeignUnitAsync(int? id, CreateOrUpdateForeignUnitPayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<ForeignBoxMovementDto>> GetMovementsAsync(string? movementType, CancellationToken ct = default);
    Task<Result<ForeignBoxMovementDto>> CreateMovementAsync(RegisterForeignBoxMovementPayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<TeamDriverCrewDto>> GetTeamCrewsAsync(bool? isActive, CancellationToken ct = default);
    Task<Result<TeamDriverCrewDto>> GetTeamCrewByIdAsync(int id, CancellationToken ct = default);
    Task<Result<TeamDriverCrewDto>> CreateOrUpdateTeamCrewAsync(int? id, CreateOrUpdateTeamCrewPayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<DollyTrailerLinkDto>> GetDollyLinksAsync(bool? isActive, CancellationToken ct = default);
    Task<Result<DollyTrailerLinkDto>> CreateOrUpdateDollyLinkAsync(int? id, CreateOrUpdateDollyLinkPayload payload, CancellationToken ct = default);

    Task<IntermodalDashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default);
}
