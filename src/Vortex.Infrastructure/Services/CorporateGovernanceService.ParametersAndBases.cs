using Vortex.Application.Features.Governance.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Governance;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    private GovernanceParametersService? _parametersService;

    private GovernanceParametersService ParametersOps =>
        _parametersService ??= new GovernanceParametersService(_dbContext, _tenantContext);

    public Task<Result<List<CompanyParameterSettingDto>>> GetCompanyParametersAsync(CancellationToken cancellationToken = default) =>
        ParametersOps.GetCompanyParametersAsync(cancellationToken);

    public Task<Result<CompanyParameterSettingDto>> UpdateCompanyParameterAsync(SaveCompanyParameterSettingRequest request, CancellationToken cancellationToken = default) =>
        ParametersOps.UpdateCompanyParameterAsync(request, cancellationToken);

    public Task<Result<List<OperatingBaseParameterDto>>> GetBaseParametersAsync(int? baseId = null, CancellationToken cancellationToken = default) =>
        ParametersOps.GetBaseParametersAsync(baseId, cancellationToken);

    public Task<Result<OperatingBaseParameterDto>> UpdateBaseParameterAsync(SaveOperatingBaseParameterRequest request, CancellationToken cancellationToken = default) =>
        ParametersOps.UpdateBaseParameterAsync(request, cancellationToken);
}
