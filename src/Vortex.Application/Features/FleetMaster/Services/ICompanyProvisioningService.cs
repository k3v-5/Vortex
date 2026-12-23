using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public interface ICompanyProvisioningService
{
    Task<Result<ValidateCompanyCsdResultDto>> ValidateCsdAsync(
        ValidateCompanyCsdRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<CompanyProvisioningResultDto>> ProvisionCompanyAsync(
        ProvisionCompanyRequest request,
        CancellationToken cancellationToken = default);
}
