using Vortex.Application.Features.Workshop.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop.Services;

public interface IWorkOrderService
{
    Task<Result<WorkOrderDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<WorkOrderSummaryDto>>> ListAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<int>> CreateAsync(CreateWorkOrderRequest request, string currentUser, CancellationToken cancellationToken = default);

    Task<Result<bool>> UpdateStatusAsync(int id, UpdateWorkOrderStatusRequest request, string currentUser, CancellationToken cancellationToken = default);

    Task<Result<bool>> CreateTaskAsync(int id, AddWorkOrderTaskRequest request, string currentUser, CancellationToken cancellationToken = default);

    Task<Result<bool>> CreatePartAsync(int id, AddWorkOrderPartRequest request, string currentUser, CancellationToken cancellationToken = default);

    Task<Result<bool>> AuthorizeAsync(int id, string approverUser, CancellationToken cancellationToken = default);

    Task<Result<bool>> StartExecutionAsync(int id, string currentUser, CancellationToken cancellationToken = default);

    // Sub-lot D-01.198: L1073 brwReporteCostoMttoSemana.aspx
    Task<Result<Vortex.Application.Dtos.WeeklyMaintenanceCostReportResultLegacyDto>> QueryWeeklyMaintenanceCostReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);

    // Wave 1 (L1116, L1117, L1118): Weekly, By-Day & By-Unit Maintenance Reports
    Task<Result<Vortex.Application.Dtos.WeeklyMaintenanceReportResultLegacyDto>> QueryWeeklyMaintenanceDetailReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? unitCode = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MaintenanceByDayReportResultLegacyDto>> QueryMaintenanceByDayReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MaintenanceByUnitReportResultLegacyDto>> QueryMaintenanceByUnitReportLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? unitCode = null, CancellationToken ct = default);

    // Wave 3 (L1188 brwSeguimientoIncidenciasMtto & L1191 brwSeguimientoMttoExterno)
    Task<Result<Vortex.Application.Dtos.MaintenanceIncidentsTrackingReportWave03Dto>> QueryMaintenanceIncidentsTrackingWave03Async(int companyId, string? unitCode = null, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExternalMaintenanceTrackingReportWave03Dto>> QueryExternalMaintenanceTrackingWave03Async(int companyId, string? workshopName = null, string? unitCode = null, string? status = null, CancellationToken ct = default);
}
