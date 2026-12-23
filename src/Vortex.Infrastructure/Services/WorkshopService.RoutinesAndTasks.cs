using Vortex.Application.Features.Workshop;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Workshop;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    private WorkshopRoutinesService? _routinesService;

    private WorkshopRoutinesService RoutinesOps =>
        _routinesService ??= new WorkshopRoutinesService(
            _dbContext, _policyProvider, _tenantContext,
            _routineValidator, _taskValidator, _updateTaskValidator);

    public Task<Result<MaintenanceRoutinePlanDto>> CreateRoutinePlanAsync(
        CreateMaintenanceRoutinePlanRequest request, int? companyId = null, CancellationToken ct = default) =>
        RoutinesOps.CreateRoutinePlanAsync(request, companyId, ct);

    public Task<Result<IReadOnlyList<MaintenanceRoutinePlanDto>>> GetRoutinePlansAsync(
        int? companyId = null, CancellationToken ct = default) =>
        RoutinesOps.GetRoutinePlansAsync(companyId, ct);

    public Task<Result<MaintenanceRoutinePlanDto>> GetRoutinePlanByIdAsync(
        int id, int? companyId = null, CancellationToken ct = default) =>
        RoutinesOps.GetRoutinePlanByIdAsync(id, companyId, ct);

    public Task<Result<WorkshopStandardTaskDto>> CreateStandardTaskAsync(
        CreateWorkshopStandardTaskRequest request, int? companyId = null, CancellationToken ct = default) =>
        RoutinesOps.CreateStandardTaskAsync(request, companyId, ct);

    public Task<Result<IReadOnlyList<WorkshopStandardTaskDto>>> GetStandardTasksAsync(
        int? companyId = null, int? routinePlanId = null, CancellationToken ct = default) =>
        RoutinesOps.GetStandardTasksAsync(companyId, routinePlanId, ct);

    public Task<Result<WorkshopStandardTaskDto>> GetStandardTaskByIdAsync(
        int id, int? companyId = null, CancellationToken ct = default) =>
        RoutinesOps.GetStandardTaskByIdAsync(id, companyId, ct);

    public Task<Result<WorkshopStandardTaskDto>> UpdateStandardTaskAsync(
        int id, UpdateWorkshopStandardTaskRequest request, int? companyId = null, CancellationToken ct = default) =>
        RoutinesOps.UpdateStandardTaskAsync(id, request, companyId, ct);

    public Task<Result<bool>> DeleteStandardTaskAsync(
        int id, int? companyId = null, CancellationToken ct = default) =>
        RoutinesOps.DeleteStandardTaskAsync(id, companyId, ct);
}
