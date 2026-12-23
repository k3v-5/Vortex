using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetTeams.Services;

public interface IFleetTeamAndCrewService
{

    Task<Result<IReadOnlyList<FleetTeamCrewDto>>> GetTeamsAsync(int? companyId = null, string? status = null, CancellationToken ct = default);
    Task<Result<FleetTeamCrewDto>> GetTeamByIdAsync(int id, CancellationToken ct = default);
    Task<Result<FleetTeamCrewDto>> CreateOrUpdateTeamAsync(CreateOrUpdateFleetTeamCrewRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<bool>> DeactivateTeamAsync(int id, string? reason = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FleetUnitOperationalStatusDto>>> GetOperationalStatusesAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<FleetUnitOperationalStatusDto>> GetOperationalStatusByIdAsync(int id, int? companyId = null, CancellationToken ct = default);
    Task<Result<FleetUnitOperationalStatusDto>> CreateOrUpdateStatusAsync(CreateOrUpdateUnitStatusRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<bool>> DeleteOperationalStatusAsync(int id, int? companyId = null, string? user = null, CancellationToken ct = default);

    Task<Result<FleetUnitStatusTransitionDto>> CreateStatusTransitionAsync(RecordUnitStatusTransitionRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<FleetUnitStatusTransitionDto>>> GetStatusTransitionsAsync(int? unitId = null, int? companyId = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FleetUnitGroupDto>>> GetUnitGroupsAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<FleetUnitGroupDto>> CreateOrUpdateUnitGroupAsync(CreateOrUpdateUnitGroupRequest request, int? companyId = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FleetUnitCategoryDto>>> GetUnitCategoriesAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<FleetUnitCategoryDto>> CreateOrUpdateUnitCategoryAsync(CreateOrUpdateUnitCategoryRequest request, int? companyId = null, CancellationToken ct = default);
    Task<Result<(FleetUnitCategoryDto Category, string Message)>> SaveLegacyUnitCategoryAsync(string? categoryCode, string description, bool appliesToFleet, int? existingId = null, int? companyId = null, string? user = null, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyUnitCategoryAsync(int categoryId, int? companyId = null, string? user = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FleetForeignUnitTransferDto>>> GetForeignUnitsAsync(int? companyId = null, CancellationToken ct = default);
    Task<Result<FleetForeignUnitTransferDto>> CreateOrUpdateForeignUnitAsync(CreateOrUpdateForeignUnitRequest request, int? companyId = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<FleetTeamShiftLogDto>>> GetShiftLogsAsync(int? teamId = null, int? companyId = null, CancellationToken ct = default);
    Task<Result<FleetTeamShiftLogDto>> CreateShiftLogAsync(RegisterShiftLogRequest request, int? companyId = null, CancellationToken ct = default);

    Task<Result<bool>> ModifyAssignedUnitOrOperatorAsync(ModifyAssignedUnitOrOperatorRequest request, int? companyId = null, CancellationToken ct = default);

    Task<Result<FleetTeamSummaryDto>> GetSummaryAsync(int? companyId = null, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.LegacyUnitStatusDto>> SaveLegacyUnitStatusAsync(Vortex.Application.Dtos.LegacyUnitStatusSaveRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyUnitStatusAsync(int id, int? companyId = null, string? user = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyUnitStatusDto>> GetLegacyUnitStatusByIdAsync(int id, int? companyId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FleetUnitGroupLegacyDto>> GetUnitGroupLegacyByIdAsync(int id, int? companyId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FleetUnitGroupLegacyDto>> SaveUnitGroupLegacyAsync(Vortex.Application.Dtos.SaveFleetUnitGroupLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteUnitGroupLegacyAsync(int id, int? companyId = null, string? user = null, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.AbcTeamConfigOptionsLegacyDto>> GetAbcTeamConfigOptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AbcTeamLegacyDto>>> GetAbcTeamsLegacyAsync(int companyId, bool? onlyActive = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AbcTeamLegacyDto>> GetAbcTeamByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AbcTeamLegacyDto>> SaveAbcTeamLegacyAsync(Vortex.Application.Dtos.SaveAbcTeamLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAbcTeamLegacyAsync(int companyId, int id, string? user = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FleetUnitGroupItemDto>>> GetFleetUnitGroupsAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FleetUnitOptionDto>>> GetAvailableUnitsForGroupAsync(int companyId, int groupId, string? filter, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FleetUnitOptionDto>>> GetAssignedUnitsForGroupAsync(int companyId, int groupId, string? filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.UnitGroupAssignmentOperationResultDto>> AssignUnitToGroupAsync(Vortex.Application.Dtos.AssignUnitToGroupRequest request, string username, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.UnitGroupAssignmentOperationResultDto>>> BatchAssignUnitsToGroupAsync(Vortex.Application.Dtos.BatchAssignUnitsToGroupRequest request, string username, CancellationToken ct = default);
    Task<Result<bool>> RemoveUnitFromGroupAsync(int groupId, int unitId, string username, CancellationToken ct = default);
    Task<Result<int>> RemoveAllUnitsFromGroupAsync(int groupId, string username, CancellationToken ct = default);
}
