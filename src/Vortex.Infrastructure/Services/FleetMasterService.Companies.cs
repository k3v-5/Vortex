using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.FleetMaster;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    private FleetCompaniesService? _companiesService;
    private FleetCompaniesService CompaniesOps => _companiesService ??= new FleetCompaniesService(
        _context, _policyProvider, _tenantContext, _logger, _createCompanyValidator, _updateCompanyValidator);

    public Task<Result<IReadOnlyList<CompanySummaryDto>>> GetCompaniesAsync(CancellationToken cancellationToken = default) =>
        CompaniesOps.GetCompaniesAsync(cancellationToken);

    public Task<Result<CompanyDetailDto>> GetCompanyByIdAsync(int id, CancellationToken cancellationToken = default) =>
        CompaniesOps.GetCompanyByIdAsync(id, cancellationToken);

    public Task<Result<CompanyDetailDto>> CreateCompanyAsync(CreateCompanyRequest request, CancellationToken cancellationToken = default) =>
        CompaniesOps.CreateCompanyAsync(request, cancellationToken);

    public Task<Result<CompanyDetailDto>> UpdateCompanyAsync(int id, UpdateCompanyRequest request, CancellationToken cancellationToken = default) =>
        CompaniesOps.UpdateCompanyAsync(id, request, cancellationToken);

    public Task<Result<CompanyComplianceDto>> ValidateCompanyComplianceAsync(int companyId, CancellationToken cancellationToken = default) =>
        CompaniesOps.ValidateCompanyComplianceAsync(companyId, cancellationToken);

    internal static CompanyDetailDto MapToCompanyDetailDto(Company company) => FleetCompaniesService.MapToCompanyDetailDto(company);
    internal static string NormalizeEnvironmentType(string? environmentType, bool isDemo) => FleetCompaniesService.NormalizeEnvironmentType(environmentType, isDemo);
}
