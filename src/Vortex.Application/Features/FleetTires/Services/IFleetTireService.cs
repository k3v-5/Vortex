using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FleetTires.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetTires.Services;

public interface IFleetTireService
{

    Task<IReadOnlyList<FleetTireMasterDto>> GetTiresAsync(string? status, string? search, CancellationToken ct = default);
    Task<Result<FleetTireMasterDto>> GetTireByIdAsync(int id, CancellationToken ct = default);
    Task<Result<FleetTireMasterDto>> CreateOrUpdateTireAsync(int? id, CreateOrUpdateTirePayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<FleetTireAssignmentDto>> GetAssignmentsAsync(int? tireId, int? unitId, bool? activeOnly, CancellationToken ct = default);
    Task<Result<FleetTireAssignmentDto>> MountTireAsync(AssignTirePayload payload, CancellationToken ct = default);
    Task<Result<FleetTireAssignmentDto>> DismountTireAsync(DismountTirePayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<FleetTireInspectionLogDto>> GetInspectionsAsync(int? tireId, int? unitId, string? semaphoreStatus, CancellationToken ct = default);
    Task<Result<FleetTireInspectionLogDto>> CreateInspectionAsync(RegisterInspectionPayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<FleetTireRetreadOrderDto>> GetRetreadOrdersAsync(string? status, CancellationToken ct = default);
    Task<Result<FleetTireRetreadOrderDto>> CreateRetreadOrderAsync(CreateRetreadOrderPayload payload, CancellationToken ct = default);
    Task<Result<FleetTireRetreadOrderDto>> ReceiveRetreadOrderAsync(int retreadOrderId, decimal newTreadDepthMm, bool passedInspection, string? remarks, CancellationToken ct = default);

    Task<IReadOnlyList<FleetTireScrapRecordDto>> GetScrapRecordsAsync(CancellationToken ct = default);
    Task<Result<FleetTireScrapRecordDto>> CreateScrapAsync(RegisterScrapPayload payload, CancellationToken ct = default);

    Task<FleetTireSummaryDto> GetSummaryAsync(CancellationToken ct = default);

    Task<Result<RotateUnitTiresResponseDto>> RotateUnitTiresAsync(RotateUnitTiresPayload payload, string user, CancellationToken ct = default);
    Task<Result<FleetTireAssignmentDto>> UpdateUnitTireDepthAsync(UpdateUnitTireDepthPayload payload, string user, CancellationToken ct = default);
    Task<Result<FleetTireAssignmentDto>> AssignSpareTireAsync(AssignSpareTirePayload payload, string user, CancellationToken ct = default);
}
