using Vortex.Application.Features.Governance.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Governance;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    private GovernanceShareholdersService? _shareholdersService;

    private GovernanceShareholdersService ShareholdersOps =>
        _shareholdersService ??= new GovernanceShareholdersService(_dbContext, _tenantContext);

    public Task<Result<List<CorporateShareholderDto>>> GetShareholdersAsync(CancellationToken cancellationToken = default) =>
        ShareholdersOps.GetShareholdersAsync(cancellationToken);

    public Task<Result<CorporateShareholderDto>> CreateShareholderAsync(CreateCorporateShareholderRequest request, CancellationToken cancellationToken = default) =>
        ShareholdersOps.CreateShareholderAsync(request, cancellationToken);

    public Task<Result<List<CorporateCompanyGroupDto>>> GetCompanyGroupsAsync(CancellationToken cancellationToken = default) =>
        ShareholdersOps.GetCompanyGroupsAsync(cancellationToken);

    public Task<Result<CorporateCompanyGroupDto>> CreateCompanyGroupAsync(CreateCorporateCompanyGroupRequest request, CancellationToken cancellationToken = default) =>
        ShareholdersOps.CreateCompanyGroupAsync(request, cancellationToken);
}
