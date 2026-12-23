using Vortex.Application.Features.Governance.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Governance;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    private GovernanceOperatingBasesService? _operatingBasesService;

    private GovernanceOperatingBasesService OperatingBasesOps =>
        _operatingBasesService ??= new GovernanceOperatingBasesService(_dbContext, _tenantContext);

    public Task<Result<List<OperatingBaseDto>>> GetOperatingBasesAsync(CancellationToken cancellationToken = default) =>
        OperatingBasesOps.GetOperatingBasesAsync(cancellationToken);

    public Task<Result<OperatingBaseDto>> GetOperatingBaseByIdAsync(int id, CancellationToken cancellationToken = default) =>
        OperatingBasesOps.GetOperatingBaseByIdAsync(id, cancellationToken);

    public Task<Result<OperatingBaseDto>> CreateOperatingBaseAsync(CreateOperatingBaseRequest request, CancellationToken cancellationToken = default) =>
        OperatingBasesOps.CreateOperatingBaseAsync(request, cancellationToken);

    public Task<Result<OperatingBaseDto>> UpdateOperatingBaseAsync(int id, UpdateOperatingBaseRequest request, CancellationToken cancellationToken = default) =>
        OperatingBasesOps.UpdateOperatingBaseAsync(id, request, cancellationToken);

    public Task<Result<bool>> DeleteOperatingBaseAsync(int id, string user, CancellationToken cancellationToken = default) =>
        OperatingBasesOps.DeleteOperatingBaseAsync(id, user, cancellationToken);
}
