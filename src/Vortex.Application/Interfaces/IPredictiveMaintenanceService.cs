using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces
{
    public interface IPredictiveMaintenanceService
    {
        Task<Result<PredictiveMaintenanceSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<MaintenanceWorkshopDto>>> GetWorkshopsAsync(CancellationToken cancellationToken = default);
        Task<Result<MaintenanceWorkshopDto>> GetWorkshopByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<MaintenanceWorkshopDto>> CreateWorkshopAsync(CreateMaintenanceWorkshopRequest request, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<DiagnosticTroubleCodeDto>>> GetDiagnosticTroubleCodesAsync(string? systemCategory = null, CancellationToken cancellationToken = default);
        Task<Result<DiagnosticTroubleCodeDto>> CreateDiagnosticTroubleCodeAsync(CreateDiagnosticTroubleCodeRequest request, CancellationToken cancellationToken = default);

        Task<Result<EcmTelematicsIngestionDto>> CreateEcmTelematicsAsync(RecordEcmTelematicsRequest request, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<EcmTelematicsIngestionDto>>> GetLatestEcmTelematicsAsync(int? unitId = null, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<WorkshopMaintenanceIncidentDto>>> GetIncidentsAsync(string? status = null, bool? onlyBlocked = null, CancellationToken cancellationToken = default);
        Task<Result<WorkshopMaintenanceIncidentDto>> ReportIncidentAsync(ReportWorkshopIncidentRequest request, CancellationToken cancellationToken = default);
        Task<Result<WorkshopMaintenanceIncidentDto>> ResolveIncidentAsync(int incidentId, ResolveWorkshopIncidentRequest request, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<PredictiveMaintenancePlanDto>>> GetPlansAsync(CancellationToken cancellationToken = default);
        Task<Result<PredictiveMaintenancePlanDto>> CreatePlanAsync(CreatePredictiveMaintenancePlanRequest request, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<PredictiveUnitServiceProjectionDto>>> GetUnitServiceProjectionsAsync(CancellationToken cancellationToken = default);
    }
}
