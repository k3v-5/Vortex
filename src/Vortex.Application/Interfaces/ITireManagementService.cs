using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITireManagementService
{

    Task<Result<TireManagementSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TireAssetDto>>> GetTiresAsync(string? status = null, string? axleType = null, CancellationToken cancellationToken = default);
    Task<Result<TireAssetDto>> GetTireByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<TireAssetDto>> CreateTireAsync(CreateTireAssetRequest request, CancellationToken cancellationToken = default);

    Task<Result<TirePositionAssignmentDto>> MountTireAsync(MountTireRequest request, CancellationToken cancellationToken = default);
    Task<Result<TirePositionAssignmentDto>> DismountTireAsync(int tireId, DismountTireRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TirePositionAssignmentDto>>> GetActiveAssignmentsAsync(int? unitId = null, CancellationToken cancellationToken = default);

    Task<Result<TireInspectionLogDto>> CreateInspectionAsync(RecordTireInspectionRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TireInspectionLogDto>>> GetInspectionsAsync(int? tireId = null, int? unitId = null, CancellationToken cancellationToken = default);

    Task<Result<TireRetreadOrderDto>> CreateRetreadOrderAsync(CreateTireRetreadOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<TireRetreadOrderDto>> ReceiveRetreadOrderAsync(int retreadOrderId, ReceiveRetreadOrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TireRetreadOrderDto>>> GetRetreadOrdersAsync(string? status = null, CancellationToken cancellationToken = default);

    Task<Result<TireTpmsSensorTelemetryDto>> IngestTpmsTelemetryAsync(IngestTpmsTelemetryRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TireTpmsSensorTelemetryDto>>> GetLatestTpmsReadingsAsync(int? unitId = null, bool onlyAlerts = false, CancellationToken cancellationToken = default);
}
