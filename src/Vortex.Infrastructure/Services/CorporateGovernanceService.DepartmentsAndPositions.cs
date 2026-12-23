using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Governance;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService : ICorporateGovernanceService
{
    private GovernanceDepartmentsService? _departmentsService;
    private GovernanceDepartmentsService DepartmentsOps => _departmentsService ??= new GovernanceDepartmentsService(_dbContext);

    public Task<Result<List<CorporateDepartmentDto>>> GetDepartmentsAsync(CancellationToken cancellationToken = default) =>
        DepartmentsOps.GetDepartmentsAsync(CurrentCompanyId, cancellationToken);

    public Task<Result<CorporateDepartmentDto>> CreateDepartmentAsync(CreateCorporateDepartmentRequest request, CancellationToken cancellationToken = default) =>
        DepartmentsOps.CreateDepartmentAsync(CurrentCompanyId, request, cancellationToken);

    public Task<Result<List<CorporateJobPositionDto>>> GetJobPositionsAsync(int? departmentId = null, CancellationToken cancellationToken = default) =>
        DepartmentsOps.GetJobPositionsAsync(CurrentCompanyId, departmentId, cancellationToken);

    public Task<Result<CorporateJobPositionDto>> CreateJobPositionAsync(CreateCorporateJobPositionRequest request, CancellationToken cancellationToken = default) =>
        DepartmentsOps.CreateJobPositionAsync(CurrentCompanyId, request, cancellationToken);
}
