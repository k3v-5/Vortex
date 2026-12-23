using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFleetUnitOperationsLegacyService
{
    Task<Result<IReadOnlyList<UnitAccessoryAssignmentHeaderDto>>> PickUnitAccessoryAssignmentsAsync(
        int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<UnitAccessoryAssignmentHeaderDto>> GetUnitAccessoryAssignmentByIdAsync(
        int companyId, int id, CancellationToken ct = default);

    Task<Result<UnitAccessoryAssignmentHeaderDto>> SaveUnitAccessoryAssignmentAsync(
        SaveUnitAccessoryAssignmentRequest request, string user, CancellationToken ct = default);

    Task<Result<UnitAccessoryAssignmentHeaderDto>> ProcessUnitAccessoryStageAsync(
        ProcessUnitAccessoryStageRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<UnitAccessoryHistoryLogDto>>> GetUnitAccessoryHistoryAsync(
        int companyId, int headerId, CancellationToken ct = default);

    Task<Result<string>> DeleteUnitAccessoryAssignmentAsync(
        int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<LegacyMeasurementUnitDto>>> ListLegacyMeasurementUnitsAsync(
        int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<LegacyMeasurementUnitDto>> GetLegacyMeasurementUnitByIdAsync(
        int companyId, int id, CancellationToken ct = default);

    Task<Result<LegacyMeasurementUnitDto>> SaveLegacyMeasurementUnitAsync(
        SaveLegacyMeasurementUnitRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> DeleteLegacyMeasurementUnitAsync(
        int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ForeignUnitLegacyDto>>> ListForeignUnitsLegacyAsync(
        int companyId, string? origin = null, string? filter = null, CancellationToken ct = default);

    Task<Result<ForeignUnitLegacyDto>> GetForeignUnitLegacyByIdAsync(
        int companyId, int id, CancellationToken ct = default);

    Task<Result<ForeignUnitLegacyDto>> SaveForeignUnitLegacyAsync(
        SaveForeignUnitLegacyRequest request, string user, CancellationToken ct = default);

    Task<Result<string>> DeleteForeignUnitLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<UnitExternalGpsLinkDto>> GetUnitExternalGpsLinkAsync(
        int companyId, int unitId, CancellationToken ct = default);

    Task<Result<UnitExternalGpsLinkDto>> SaveUnitExternalGpsLinkAsync(
        SaveUnitExternalGpsLinkRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<ExternalGpsSatelliteOptionDto>>> PickExternalGpsSatellitesAsync(
        int companyId, int? id = null, string? alias = null, string? name = null, string? provider = null, CancellationToken ct = default);
}
