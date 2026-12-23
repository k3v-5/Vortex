using Vortex.Common.Results;
using Vortex.Application.Features.Telemetry.DTOs;

namespace Vortex.Application.Features.Telemetry.Services;

public interface ITelemetryService
{
    Task<Result<FleetLiveSummaryDto>> GetFleetLiveSummaryAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<VehiclePositionFixDto>>> GetUnitHistoryAsync(int companyId, int unitId, int limit = 50, CancellationToken cancellationToken = default);

    Task<Result<VehiclePositionFixDto>> CreatePositionFixAsync(int companyId, RecordPositionFixRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<GeofenceDto>>> GetGeofencesAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<GeofenceDto>> CreateGeofenceAsync(int companyId, CreateGeofenceRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TelemetryAlertEventDto>>> GetAlertsAsync(int companyId, bool unacknowledgedOnly = false, CancellationToken cancellationToken = default);

    Task<Result<bool>> AcknowledgeAlertAsync(int companyId, AcknowledgeAlertRequest request, CancellationToken cancellationToken = default);

    Task<Result<VehiclePositionFixDto>> CalculatePulseAsync(int companyId, int unitId, double deltaSpeed = 0.0, bool triggerPanic = false, CancellationToken cancellationToken = default);
}
