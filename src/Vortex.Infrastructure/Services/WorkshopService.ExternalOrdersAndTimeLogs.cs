using Vortex.Application.Features.Workshop;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Workshop;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    private WorkshopExternalOrdersService? _externalOrdersService;

    private WorkshopExternalOrdersService ExternalOrdersOps =>
        _externalOrdersService ??= new WorkshopExternalOrdersService(
            _dbContext, _policyProvider, _tenantContext,
            _externalOrderValidator, _authorizeExternalValidator, _timeLogValidator);

    public Task<Result<ExternalWorkshopOrderDto>> CreateExternalOrderAsync(
        CreateExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default) =>
        ExternalOrdersOps.CreateExternalOrderAsync(request, companyId, ct);

    public Task<Result<IReadOnlyList<ExternalWorkshopOrderDto>>> GetExternalOrdersAsync(
        int? companyId = null, CancellationToken ct = default) =>
        ExternalOrdersOps.GetExternalOrdersAsync(companyId, ct);

    public Task<Result<ExternalWorkshopOrderDto>> GetExternalOrderByIdAsync(
        int id, int? companyId = null, CancellationToken ct = default) =>
        ExternalOrdersOps.GetExternalOrderByIdAsync(id, companyId, ct);

    public Task<Result<ExternalWorkshopOrderDto>> AuthorizeExternalOrderAsync(
        int id, AuthorizeExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default) =>
        ExternalOrdersOps.AuthorizeExternalOrderAsync(id, request, companyId, ct);

    public Task<Result<ExternalWorkshopOrderDto>> ReceiveExternalOrderAsync(
        int id, ReceiveExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default) =>
        ExternalOrdersOps.ReceiveExternalOrderAsync(id, request, companyId, ct);

    public Task<Result<WorkshopMechanicTimeLogDto>> StartTaskTimeLogAsync(
        StartWorkshopTaskTimeLogRequest request, int? companyId = null, CancellationToken ct = default) =>
        ExternalOrdersOps.StartTaskTimeLogAsync(request, companyId, ct);

    public Task<Result<WorkshopMechanicTimeLogDto>> FinishTaskTimeLogAsync(
        int id, FinishWorkshopTaskTimeLogRequest request, int? companyId = null, CancellationToken ct = default) =>
        ExternalOrdersOps.FinishTaskTimeLogAsync(id, request, companyId, ct);

    public Task<Result<IReadOnlyList<WorkshopMechanicTimeLogDto>>> GetActiveTimeLogsAsync(
        int? companyId = null, CancellationToken ct = default) =>
        ExternalOrdersOps.GetActiveTimeLogsAsync(companyId, ct);
}
